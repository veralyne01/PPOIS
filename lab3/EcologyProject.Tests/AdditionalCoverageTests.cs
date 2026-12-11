using EcologyProject;
using Xunit;

namespace EcologyProject.Tests;

public class AdditionalCoverageTestsExtra
{
    private static string CaptureOutput(Action action)
    {
        var oldOut = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);
            action();
            return writer.ToString();
        }
        finally
        {
            Console.SetOut(oldOut);
        }
    }

    [Fact]
    public void AreaClimate_ShowClimateInfo_PrintsAllRanges()
    {
        var climate = new AreaClimate(-10, 25, 20, 80, 5, 95);

        string output = CaptureOutput(climate.ShowClimateInfo);

        Assert.Contains("-10-25", output);
        Assert.Contains("20-80", output);
        Assert.Contains("5-95", output);
    }

    [Fact]
    public void TodayWeather_RejectsNullClimate()
    {
        Assert.Throws<ArgumentNullException>(() => new TodayWeather(null!));
    }

    [Fact]
    public void TodayWeather_GeneratesValuesInsideClimateBounds()
    {
        var climate = new AreaClimate(-8, 24, 10, 70, 15, 85);

        for (int i = 0; i < 30; i++)
        {
            var weather = new TodayWeather(climate);
            Assert.InRange(weather.Temperature, -8, 24);
            Assert.InRange(weather.Precipitation, 10, 70);
            Assert.InRange(weather.CloudCover, 15, 85);
        }
    }

    [Fact]
    public void TodayWeather_ShowCurrentWeather_PrintsAllMeasurements()
    {
        var weather = new TodayWeather(new AreaClimate(10, 10, 20, 20, 30, 30));

        string output = CaptureOutput(weather.ShowCurrentWeather);

        Assert.Contains("Temperature:", output);
        Assert.Contains("Precipitation:", output);
        Assert.Contains("Cloud cover:", output);
    }

    [Fact]
    public void Ecosystem_AddArea_RejectsNullAndDuplicate()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");

        Assert.Throws<ArgumentNullException>(() => ecosystem.AddArea(null!));
        ecosystem.AddArea(forest);
        Assert.Throws<InvalidOperationException>(() => ecosystem.AddArea(forest));
    }

    [Fact]
    public void Ecosystem_AddArea_RejectsOccupiedExplicitCoordinates()
    {
        var ecosystem = new Ecosystem();
        ecosystem.AddArea(new Forest(10, "First"), 2, 3);

        Assert.Throws<MapException>(() => ecosystem.AddArea(new Lake(10, "Second"), 2, 3));
    }

    [Fact]
    public void Ecosystem_AddArea_AssignsCoordinatesAndConnectsAdjacentAreas()
    {
        var ecosystem = new Ecosystem();
        var first = new Forest(10, "First");
        var second = new Lake(10, "Second");

        ecosystem.AddArea(first, 0, 0);
        ecosystem.AddArea(second, 1, 0);

        Assert.Equal(0, first.MapX);
        Assert.Equal(0, first.MapY);
        Assert.Equal(1, second.MapX);
        Assert.Equal(0, second.MapY);
        Assert.Contains(second, first.Neighbors);
        Assert.Contains(first, second.Neighbors);
        Assert.NotNull(first.Climate);
        Assert.NotNull(second.Climate);
    }

    [Fact]
    public void Ecosystem_ConnectAreas_RejectsAreasOutsideEcosystem()
    {
        var ecosystem = new Ecosystem();
        var first = new Forest(10, "First");
        var second = new Lake(10, "Second");
        ecosystem.AddArea(first);

        Assert.Throws<ObjectIsNotInTheEcosystemException>(() => ecosystem.ConnectAreas(first, second));
    }

    [Fact]
    public void Ecosystem_ConnectAreas_ConnectsRegisteredAreas()
    {
        var ecosystem = new Ecosystem();
        var first = new Forest(10, "First");
        var second = new Lake(10, "Second");
        ecosystem.AddArea(first, 0, 0);
        ecosystem.AddArea(second, 3, 3);

        ecosystem.ConnectAreas(first, second);

        Assert.Contains(second, first.Neighbors);
        Assert.Contains(first, second.Neighbors);
    }

    [Fact]
    public void Ecosystem_AddFactory_ValidatesLocationAndDuplicate()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");
        var outside = new Lake(10, "Outside");
        ecosystem.AddArea(forest);

        Assert.Throws<ArgumentNullException>(() => ecosystem.AddFactory(null!));
        Assert.Throws<FactoryLocationException>(() =>
            ecosystem.AddFactory(new Factory("Outside factory", FactoryType.TPP, outside)));

        var factory = new Factory("Factory", FactoryType.TPP, forest);
        ecosystem.AddFactory(factory);
        Assert.Throws<InvalidOperationException>(() => ecosystem.AddFactory(factory));
    }

    [Fact]
    public void Ecosystem_AddProtectedArea_RejectsNullEmptyDuplicateAndForeignAreas()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");
        var foreign = new Lake(10, "Foreign");
        ecosystem.AddArea(forest);
        var reserve = new NatureReserve("Reserve", new List<NaturalArea> { forest });

        Assert.Throws<ArgumentNullException>(() => ecosystem.AddProtectedArea(null!, new[] { forest }));
        Assert.Throws<ArgumentNullException>(() => ecosystem.AddProtectedArea(reserve, null!));
        Assert.Throws<InvalidProtectedAreaException>(() =>
            ecosystem.AddProtectedArea(new NatureReserve("Empty", new List<NaturalArea> { forest }), Array.Empty<NaturalArea>()));
        Assert.Throws<ObjectIsNotInTheEcosystemException>(() =>
            ecosystem.AddProtectedArea(new NatureReserve("Foreign reserve", new List<NaturalArea> { forest }), new[] { foreign }));

        ecosystem.AddProtectedArea(reserve, new[] { forest });
        Assert.Throws<InvalidProtectedAreaException>(() =>
            ecosystem.AddProtectedArea(new NatureReserve("reserve", new List<NaturalArea> { forest }), new[] { forest }));
    }

    [Fact]
    public void Ecosystem_CanHunt_RespectsReserveAndSanctuary()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");
        ecosystem.AddArea(forest);

        Assert.True(ecosystem.CanHunt("Deer", forest));

        ecosystem.AddProtectedArea(
            new WildlifeSanctuary("Sanctuary", new[] { "Deer" }, new List<NaturalArea> { forest }),
            new[] { forest });

        Assert.False(ecosystem.CanHunt("Deer", forest));
        Assert.True(ecosystem.CanHunt("Wolf", forest));
    }

    [Fact]
    public void Ecosystem_AdvanceTime_RejectsOutOfRangeSteps()
    {
        var ecosystem = new Ecosystem();

        Assert.Throws<InvalidSimulationStepException>(() => ecosystem.AdvanceTime(0));
        Assert.Throws<InvalidSimulationStepException>(() => ecosystem.AdvanceTime(-1));
        Assert.Throws<InvalidSimulationStepException>(() => ecosystem.AdvanceTime(36501));
        Assert.Equal(0, ecosystem.Day);
    }

    [Fact]
    public void Ecosystem_AdvanceTime_IncrementsDayAndCreatesWeather()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");
        ecosystem.AddArea(forest);

        ecosystem.AdvanceTime(2);

        Assert.Equal(2, ecosystem.Day);
        Assert.NotNull(forest.CurrentWeather);
    }

    [Fact]
    public void Ecosystem_ShowMap_HandlesEmptyEcosystem()
    {
        string output = CaptureOutput(() => new Ecosystem().ShowMap());

        Assert.Contains("no natural areas", output);
    }

    [Fact]
    public void Ecosystem_ShowMap_PrintsAreaSymbolsAndNeighborInformation()
    {
        var ecosystem = new Ecosystem();
        ecosystem.AddArea(new Forest(10, "ForestName"), 0, 0);
        ecosystem.AddArea(new Lake(10, "LakeName"), 1, 0);
        ecosystem.AddArea(new Mountain(10, "Mountain"), 3, 2);

        string output = CaptureOutput(ecosystem.ShowMap);

        Assert.Contains("MAP:", output);
        Assert.Contains("[F:Fores]", output);
        Assert.Contains("[L:LakeN]", output);
        Assert.Contains("[M:Mount]", output);
        Assert.Contains("ForestName: neighbors", output);
    }

    [Fact]
    public void Ecosystem_ShowStatus_PrintsSummaryAndOrganismDetails()
    {
        var ecosystem = new Ecosystem();
        var forest = new Forest(10, "Forest");
        ecosystem.AddArea(forest);
        forest.AddCreature(new Grass());
        forest.AddCreature(new Deer());

        ecosystem.AddFactory(new Factory("Power plant", FactoryType.TPP, forest));

        string output = CaptureOutput(ecosystem.ShowStatus);

        Assert.Contains("Day: 0", output);
        Assert.Contains("Natural areas: 1", output);
        Assert.Contains("Factory: Power plant", output);
        Assert.Contains("Grass [Plant]", output);
        Assert.Contains("Deer [Mammal]", output);
    }

    [Theory]
    [InlineData("Birch", typeof(Tree))]
    [InlineData("Chamomile", typeof(Flower))]
    [InlineData("Spirogyra", typeof(Algae))]
    [InlineData("Grass", typeof(Grass))]
    [InlineData("Shrub", typeof(Shrub))]
    [InlineData("AquaticPlant", typeof(AquaticPlant))]
    [InlineData("Fern", typeof(Plant))]
    [InlineData("Fly Agaric", typeof(Mushroom))]
    [InlineData("Chanterelle", typeof(EdibleMushroom))]
    [InlineData("Frog", typeof(Frog))]
    [InlineData("Common snake", typeof(Snake))]
    [InlineData("Crayfish", typeof(Crayfish))]
    [InlineData("Octopus", typeof(Octopus))]
    [InlineData("Mallard Duck", typeof(Duck))]
    [InlineData("Golden Eagle", typeof(Eagle))]
    [InlineData("Unknown mammal", typeof(Mammal))]
    public void OrganismCatalog_Create_SelectsExpectedOrganismType(string name, Type expectedType)
    {
        Organism organism = OrganismCatalog.Create(name, new[] { "Grass", "Mouse", "Algae", "Crayfish" });

        Assert.IsType(expectedType, organism);
        Assert.Equal(name, organism.Name);
    }

    [Theory]
    [InlineData("  GRASS  ", true)]
    [InlineData("Reed bed", true)]
    [InlineData("Mosses", true)]
    [InlineData("Algae bloom", true)]
    [InlineData("Unknown animal", false)]
    public void OrganismCatalog_IsPlant_RecognizesNames(string name, bool expected)
    {
        Assert.Equal(expected, OrganismCatalog.IsPlant(name));
    }

    [Theory]
    [InlineData("Fly Agaric", true)]
    [InlineData("Wild mushroom", true)]
    [InlineData("Chanterelle", true)]
    [InlineData("Birch", false)]
    public void OrganismCatalog_IsMushroom_RecognizesNames(string name, bool expected)
    {
        Assert.Equal(expected, OrganismCatalog.IsMushroom(name));
    }

    [Theory]
    [InlineData("Red deer", true)]
    [InlineData("Water vole", true)]
    [InlineData("Wolf", false)]
    [InlineData("Unknown species", false)]
    public void OrganismCatalog_IsHerbivore_RecognizesNames(string name, bool expected)
    {
        Assert.Equal(expected, OrganismCatalog.IsHerbivore(name));
    }

    [Theory]
    [InlineData("Grey wolf", true)]
    [InlineData("Dragonfly", true)]
    [InlineData("Beaver", false)]
    [InlineData("Unknown species", false)]
    public void OrganismCatalog_IsPredator_RecognizesNames(string name, bool expected)
    {
        Assert.Equal(expected, OrganismCatalog.IsPredator(name));
    }

    [Fact]
    public void OrganismCatalog_Create_ExcludesOrganismItselfFromFood()
    {
        var organism = OrganismCatalog.Create("Bear", new[] { "Bear", "Grass", "Deer" });

        Assert.DoesNotContain("Bear", organism.Food);
    }

    [Fact]
    public void Animal_IncreaseHunger_RejectsNegativeAndCapsAtOneHundred()
    {
        var deer = new Deer();

        Assert.Throws<ArgumentOutOfRangeException>(() => deer.IncreaseHunger(-1));
        deer.IncreaseHunger(150);

        Assert.Equal(100, deer.Hunger);
    }

    [Fact]
    public void Animal_MarkReproduced_RejectsAnimalThatIsNotReady()
    {
        var deer = new Deer();

        Assert.False(deer.CanReproduce);
        Assert.Throws<InvalidOperationException>(() => deer.MarkReproduced());
    }

    [Fact]
    public void Animal_LiveDay_DoesNothingForDeadAnimal()
    {
        var deer = new Deer();
        var forest = new Forest(10, "Forest");
        deer.MarkAsHunted();

        deer.LiveDay(forest);

        Assert.Equal(0, deer.AgeDays);
        Assert.Equal(0, deer.Hunger);
    }

    [Fact]
    public void Animal_Eat_RejectsSelfAndDeadPrey()
    {
        var deer = new Deer();
        deer.IncreaseHunger(60);

        Assert.Throws<WrongVictimException>(() => deer.Eat(deer));

        var prey = new Grass();
        prey.MarkAsHunted();
        Assert.Throws<WrongVictimException>(() => deer.Eat(prey));
    }

    [Fact]
    public void Animal_TryEat_ReturnsFalseWhenNotHungry()
    {
        var deer = new Deer();

        Assert.False(deer.TryEat(new Forest(10, "Forest")));
    }

    [Fact]
    public void Animal_TryEat_ThrowsWhenNoSuitableFoodExists()
    {
        var deer = new Deer();
        deer.IncreaseHunger(60);

        Assert.Throws<InsufficientFoodException>(() => deer.TryEat(new Forest(10, "Forest")));
    }

    [Fact]
    public void BirdFishAndMammal_DefaultConstructorsSetDefaultCategories()
    {
        Assert.Equal(BirdTypes.passeriformes, new Bird("Bird").Category);
        Assert.Equal(FishTypes.freshwater, new Fish("Fish").Category);
        Assert.Equal(MammalTypes.predator, new Mammal("Mammal").Category);
    }

    [Fact]
    public void Amphibian_UsesAnimalBaseAndAcceptsCustomDiet()
    {
        var amphibian = new Amphibian("Newt", new[] { "Insect" });

        Assert.Equal("Amphibian", amphibian.Type);
        Assert.Contains("Insect", amphibian.Food);
    }
}

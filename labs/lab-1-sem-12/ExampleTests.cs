using System.IO;
using NUnit.Framework;

public class WorldTests
{
    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject()
    {
        World world = LoadWorld();
        GameObject monster = world.FindAt(5, 1)!;
        GameObject campfire = world.FindAt(5, 4)!;

        monster.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(20));

        campfire.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults()
    {
        World world = LoadWorld();
        GameObject chest = world.FindAt(7, 3)!;

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }

    private static World LoadWorld()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
        return World.Load(path);
    }
}

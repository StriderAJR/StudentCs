namespace TempProject;

abstract class Character
{
    public string Name { get; }
    public int Health { get; protected set; } = 100;
    public int X { get; private set; } = 0;
    public int Y { get; private set; } = 0;

    protected readonly IPrintable printer;

    public Character(string name, IPrintable printer)
    {
        Name = name;
        this.printer = printer;
    }

    public void MoveTo(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Print()
    {
        printer.Print(Name);
        printer.Print(Health.ToString());
        printer.Print("some other info");
    }

    public override string ToString()
    {
        return $"{Name} ({Health}) [{X},{Y}]";
    }

    public virtual void Attack()
    {
        Console.WriteLine("Basic attack!");
    }
}

class Monster : Character
{
    public bool IsAggressive { get;}

    public Monster(string name, IPrintable printer) : base(name, printer)
    {
    }

    public new string ToString()
    {
        return $"Rrrr!";
    }

    public override void Attack()
    {
        Console.WriteLine("Monster attack!");
    }
}

class Player : Character
{
    public List<string> Inventory { get; set; }

    public Player(string name, IPrintable printer) : base(name, printer)
    {
    }

    public override void Attack()
    {
        Console.WriteLine("Player attack!");
    }
}

class NPC : Character
{
    public NPC(string name, IPrintable printer) : base(name, printer)
    {
    }
}

public interface IPrintable
{
    void Print(string text);
}

public class ConsolePrinter : IPrintable
{
    public void Print(string text)
    {
        Console.WriteLine(text);
    }
}

public class WebPrinter : IPrintable
{
    public void Print(string text)
    {
        // что-то делает чтобы нарисовать в веб страничке текст
    }
}

internal class Program
{
    // компоновщик

    public static void Print()
    {

    }

    public static void Main()
    {
        IPrintable consolePrinter = new ConsolePrinter();

        Player player = new Player("Me", consolePrinter);
        Monster monster = new Monster("monster", consolePrinter);
        NPC npc = new NPC("dummy",consolePrinter);

        player.MoveTo(10, 5);
        monster.MoveTo(1, 2);

        player.Attack();
        monster.Attack();
        npc.Attack();

        List<Character> aliveObjects = new List<Character>();
        aliveObjects.Add(player);
        aliveObjects.Add(monster);
        aliveObjects.Add(npc);

        Random rnd = new Random();
        foreach(var character in aliveObjects)
        {
            character.Attack();
        }
    }
}
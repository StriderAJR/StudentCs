using System;
using GameReplay;

internal static class Program
{
    private static void Main()
    {
        ReplayScreen.Run(new DemoSession());
    }
}

// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
sealed class DemoSession : IReplaySession
{
    private static readonly ReplayFrame[] Frames =
    {
        new ReplayFrame(new[] { "#####", "#PCM#", "#####" }, 30, 0, 2, null, ""),
        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 30, 1, 2,
            new ReplayCell(2, 1), "Ход 1 | (2, 1) | Сундук открыт."),
        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 20, 2, 2,
            new ReplayCell(3, 1),
            "Ход 1 | (2, 1) | Сундук открыт." + Environment.NewLine
            + "Ход 2 | (3, 1) | Монстр нанёс 10 урона. Здоровье: 20." + Environment.NewLine
            + "Итоговое здоровье: 20.")
    };

    private int _step;

    public ReplayFrame GetFrame() => Frames[_step];

    public void Step()
    {
        if (_step < Frames.Length - 1)
        {
            _step++;
        }
    }
}

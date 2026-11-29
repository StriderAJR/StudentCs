using System.Collections.Generic;

namespace GameReplay;

public interface IReplaySession
{
    ReplayFrame GetFrame();

    void Step();
}

public readonly record struct ReplayCell(int X, int Y);

public sealed record ReplayFrame(
    IReadOnlyList<string> MapRows,
    int Health,
    int CompletedSteps,
    int TotalSteps,
    ReplayCell? LastTarget,
    string LogText);

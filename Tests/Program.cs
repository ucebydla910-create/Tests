using System;
using System.Collections.Generic;

#nullable enable

// 2.1. Структура координат (readonly struct с перегрузкой операторов)
public readonly struct Coord : IEquatable<Coord>
{
    public int X { get; }
    public int Y { get; }

    public Coord(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static Coord operator +(Coord a, Coord b) => new Coord(a.X + b.X, a.Y + b.Y);
    public static Coord operator -(Coord a, Coord b) => new Coord(a.X - b.X, a.Y - b.Y);
    public static Coord operator *(Coord a, int scalar) => new Coord(a.X * scalar, a.Y * scalar);

    public static bool operator ==(Coord left, Coord right) => left.Equals(right);
    public static bool operator !=(Coord left, Coord right) => !left.Equals(right);
    public override bool Equals(object? obj) => obj is Coord other && Equals(other);
    public bool Equals(Coord other) => X == other.X && Y == other.Y;

    public override int GetHashCode() => HashCode.Combine(X, Y);
}

// 2.2. Базовый класс модуля
public abstract class AbstractModule
{
    protected Coord Position;
    protected int Fuel;

    protected AbstractModule(Coord startPos, int initialFuel)
    {
        Position = startPos;
        Fuel = initialFuel;
    }
    public void ApplyOffset(Coord offset)
    {
        Position = new Coord(Position.X + offset.X, Position.Y + offset.Y);
    }

    public abstract void Act();

    public virtual void ConsumeFuel(int amount)
    {
        Fuel = Math.Max(0, Fuel - amount);
    }
}

public sealed class ScoutModule : AbstractModule
{
    public ScoutModule(Coord startPos, int initialFuel) : base(startPos, initialFuel) { }

    public override void Act()
    {
        Position = new Coord(Position.X + 1, Position.Y);
        ConsumeFuel(1);
    }
}

public sealed class CargoModule : AbstractModule
{
    public CargoModule(Coord startPos, int initialFuel) : base(startPos, initialFuel) { }

    public override void Act()
    {
        Position = new Coord(Position.X, Position.Y - 1);
        ConsumeFuel(2);
    }
}

// 2.4. Движок симуляции
public class SimulationEngine
{
    public bool TryStep(AbstractModule[][] map, in int turnNumber, out int processedCount, ref int totalFuelConsumed)
    {
        processedCount = 0;
        if (map == null) return false;

        bool anyModule = false;

        for (int i = 0; i < map.Length; i++)
        {
            var row = map[i];
            if (row == null) continue;

            for (int j = 0; j < row.Length; j++)
            {
                var module = row[j];
                if (module != null)
                {
                    anyModule = true;
                    processedCount++;
                    module.Act();
                    if (module is ScoutModule)
                        totalFuelConsumed += 1;
                    else if (module is CargoModule)
                        totalFuelConsumed += 2;
                }
            }
        }

        return anyModule;
    }

    public static void ShiftMapCoords(AbstractModule[][] map, in Coord offset)
    {
        if (map == null) return;

        for (int i = 0; i < map.Length; i++)
        {
            var row = map[i];
            if (row == null) continue;

            for (int j = 0; j < row.Length; j++)
            {
                var module = row[j];
                module?.ApplyOffset(offset);
            }
        }
    }
}
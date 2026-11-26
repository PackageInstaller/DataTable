using System;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public struct Interval(int s, int count, bool used)
{
	public int Start = s;

	public int Count = count;

	public bool Used = used;

	public Interval Sub(int count)
	{
		Interval result = new Interval(Start, count, used: true);
		Start += count;
		Count -= count;
		return result;
	}

	public void Append(Interval other)
	{
		if (Start < 0)
		{
			Start = other.Start;
			Count = other.Count;
		}
		else
		{
			Count = Math.Max(Count, other.Start + other.Count - Start);
		}
	}
}

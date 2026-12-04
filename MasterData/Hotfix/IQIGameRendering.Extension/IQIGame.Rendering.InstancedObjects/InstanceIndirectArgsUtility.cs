using System;

namespace IQIGame.Rendering.InstancedObjects;

internal static class InstanceIndirectArgsUtility
{
	public const int ArgumentCount = 5;

	public static void Fill(uint[] args, uint indexCountPerInstance, uint indexStart, uint baseVertex, uint visibleCount)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.Length != 5)
		{
			throw new ArgumentException($"Indirect args must contain exactly {5} uint values.", "args");
		}
		args[0] = indexCountPerInstance;
		args[1] = visibleCount;
		args[2] = indexStart;
		args[3] = baseVertex;
		args[4] = 0u;
	}
}

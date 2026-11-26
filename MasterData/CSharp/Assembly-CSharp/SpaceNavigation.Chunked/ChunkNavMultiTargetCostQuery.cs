using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceNavigation.Chunked;

public static class ChunkNavMultiTargetCostQuery
{
	public static ChunkNavMultiTargetScheduledQuery Schedule(ChunkNavResidentWorld world, Vector3 source, IReadOnlyList<Vector3> targets, int maxIterations = 100000, float requiredRadius = 0f)
	{
		if (world == null || !world.IsCreated)
		{
			throw new ArgumentException("Resident world is not created");
		}
		if (targets == null)
		{
			throw new ArgumentNullException("targets");
		}
		if (maxIterations <= 0)
		{
			throw new ArgumentOutOfRangeException("maxIterations");
		}
		return new ChunkNavMultiTargetScheduledQuery(world, source, targets, maxIterations, requiredRadius);
	}

	public static ChunkMultiTargetCostOutput Search(ChunkNavResidentWorld world, Vector3 source, IReadOnlyList<Vector3> targets, int maxIterations = 100000, float requiredRadius = 0f)
	{
		using ChunkNavMultiTargetScheduledQuery chunkNavMultiTargetScheduledQuery = Schedule(world, source, targets, maxIterations, requiredRadius);
		return chunkNavMultiTargetScheduledQuery.Complete();
	}
}

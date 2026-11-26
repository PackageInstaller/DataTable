using System;
using UnityEngine;

namespace SpaceNavigation.Chunked;

public static class ChunkNavPathQuery
{
	public static ChunkNavScheduledQuery Schedule(ChunkNavResidentWorld world, Vector3 start, Vector3 goal, int maxIterations = 100000, float requiredRadius = 0f, float fineCellWeight = 2f)
	{
		if (world == null || !world.IsCreated)
		{
			throw new ArgumentException("Resident world is not created");
		}
		if (maxIterations <= 0)
		{
			throw new ArgumentOutOfRangeException("maxIterations");
		}
		return new ChunkNavScheduledQuery(world, start, goal, maxIterations, requiredRadius, fineCellWeight);
	}

	public static ChunkPathOutput Search(ChunkNavResidentWorld world, Vector3 start, Vector3 goal, int maxIterations = 100000, float requiredRadius = 0f, float fineCellWeight = 2f)
	{
		using ChunkNavScheduledQuery chunkNavScheduledQuery = Schedule(world, start, goal, maxIterations, requiredRadius, fineCellWeight);
		return chunkNavScheduledQuery.Complete();
	}
}

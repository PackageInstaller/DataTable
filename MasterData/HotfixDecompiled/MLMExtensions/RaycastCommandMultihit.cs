public static class RaycastCommandMultihit
{
	private struct GatherHitsAndCreateNewCommands : IJobParallelFor
	{
		private struct RaycastHitPublic
		{
			public Vector3 m_Point;

			public Vector3 m_Normal;

			public int m_FaceID;

			public float m_Distance;

			public Vector2 m_UV;

			public int m_ColliderID;
		}

		public NativeArray<RaycastCommand> commands;

		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit> results;

		[Unity.Collections.ReadOnly]
		public float minStep;

		[Unity.Collections.ReadOnly]
		public int maxHits;

		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<RaycastHit> finalResults;

		public NativeArray<float> distanceSum;

		public NativeArray<int> nHits;

		public void Execute(int index)
		{
			RaycastCommand value = commands[index];
			RaycastHit raycastHit = results[index];
			if (GetColliderID(raycastHit) == 0)
			{
				value.distance = 0f;
				value.maxHits = 0;
				value.from -= value.direction * distanceSum[index];
				commands[index] = value;
				finalResults[index * maxHits + nHits[index]] = default;
				return;
			}
			if (nHits[index] == 0)
			{
				raycastHit.distance -= minStep;
				value.from += value.direction * minStep;
				value.distance -= minStep;
			}
			value.from += value.direction * (raycastHit.distance + minStep);
			value.distance = value.distance - raycastHit.distance - minStep;
			commands[index] = value;
			raycastHit.distance += distanceSum[index] + minStep;
			finalResults[index * maxHits + nHits[index]] = raycastHit;
			nHits[index] += 1;
			distanceSum[index] += raycastHit.distance + minStep;
		}

		[MethodImpl((MethodImplOptions)256)]
		private unsafe static int GetColliderID(RaycastHit hit)
		{
			return ((RaycastHitPublic*)(&hit))->m_ColliderID;
		}
	}

	public static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, int maxHits, JobHandle dependsOn = default(JobHandle), float minStep = 0.0001f)
	{
		if (maxHits <= 0)
		{
			throw new ArgumentException("maxHits should be greater than zero");
		}
		if (results.Length < commands.Length * maxHits)
		{
			throw new ArgumentException("Results array length does not match maxHits count");
		}
		if (minStep < 0f)
		{
			throw new ArgumentException("minStep should be more or equal to zero");
		}
		if (maxHits == 1)
		{
			return RaycastCommand.ScheduleBatch(commands, results, minCommandsPerJob, dependsOn);
		}
		NativeArray<RaycastHit> results2 = new NativeArray<RaycastHit>(commands.Length, Allocator.TempJob);
		NativeArray<int> nHits = new NativeArray<int>(commands.Length, Allocator.TempJob);
		NativeArray<float> distanceSum = new NativeArray<float>(commands.Length, Allocator.TempJob);
		for (int i = 0; i < maxHits; i++)
		{
			dependsOn = RaycastCommand.ScheduleBatch(commands, results2, minCommandsPerJob, dependsOn);
			dependsOn = IJobParallelForExtensions.Schedule(new GatherHitsAndCreateNewCommands
			{
				commands = commands,
				results = results2,
				finalResults = results,
				distanceSum = distanceSum,
				nHits = nHits,
				minStep = minStep,
				maxHits = maxHits
			}, commands.Length, minCommandsPerJob, dependsOn);
		}
		dependsOn.Complete();
		results2.Dispose();
		distanceSum.Dispose();
		nHits.Dispose();
		return dependsOn;
	}
}

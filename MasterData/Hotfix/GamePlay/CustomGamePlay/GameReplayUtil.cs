using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class GameReplayUtil
{
	public const uint WorldRandomSeedId = 0u;

	public const uint ZombieRandomSeedId = 1u;

	private static Dictionary<uint, uint> _PawnRandomSeedDict = new Dictionary<uint, uint>();

	private static Queue<uint> _ZombieRandomSeedQueue = new Queue<uint>();

	public static void ReplayRandomSeed(World world, RandomSeedRecord randomSeedRecord)
	{
		if (randomSeedRecord.ID != 0)
		{
			if (randomSeedRecord.ID == 1)
			{
				_ZombieRandomSeedQueue.Enqueue(randomSeedRecord.Seed);
			}
			else
			{
				_PawnRandomSeedDict.Add(randomSeedRecord.ID, randomSeedRecord.Seed);
			}
		}
	}

	public static uint GetRandomSeed(uint id)
	{
		uint value = 0u;
		if (id == 1)
		{
			if (_ZombieRandomSeedQueue.Count > 0)
			{
				value = _ZombieRandomSeedQueue.Dequeue();
			}
		}
		else if (_PawnRandomSeedDict.TryGetValue(id, out value))
		{
			_PawnRandomSeedDict.Remove(id);
		}
		return value;
	}
}

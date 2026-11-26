using System.Collections.Generic;
using Azur.Gameplay.World.Proxy;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeHelper
{
	public static ChallengeMutexKey GetSourceKey(PlayableUnit playable, int graphId = 0)
	{
		if (playable != null)
		{
			return new ChallengeMutexKey(EChallengeMutexKey.Playable, playable.id);
		}
		return AzurWorld.proxyCenter?.curProxy?.proxyType switch
		{
			EWorldType.Dungeon => new ChallengeMutexKey(EChallengeMutexKey.Dungeon), 
			EWorldType.MultiDungeon => new ChallengeMutexKey(EChallengeMutexKey.MultiDungeon), 
			EWorldType.Abyss => new ChallengeMutexKey(EChallengeMutexKey.Abyss), 
			EWorldType.CulTrial => new ChallengeMutexKey(EChallengeMutexKey.CulTrial), 
			EWorldType.Rogue => new ChallengeMutexKey(EChallengeMutexKey.Rogue), 
			_ => new ChallengeMutexKey((graphId != 0) ? EChallengeMutexKey.Graph : EChallengeMutexKey.None, graphId), 
		};
	}

	public static List<int> CreateChallengeItems(string conditionStr, List<string> descList)
	{
		return null;
	}
}

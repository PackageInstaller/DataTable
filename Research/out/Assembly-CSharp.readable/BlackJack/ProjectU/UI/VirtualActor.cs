using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class VirtualActor : StaticActor
{
	public VirtualActor(CharacterInfo p1, IGamePlayerActorEnv p2, IStaticActorCharacterDCProvider p3, StaticActorSourceFromType p4 = StaticActorSourceFromType.Character)
		: base(p1, p2, p3, null, p4)
	{
	}

	public static int GetMaxLevel()
	{
		Dictionary<int, ConfigDataCharacterLevelInfo> allConfigDataCharacterLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo();
		int num = int.MinValue;
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in allConfigDataCharacterLevelInfo)
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static int GetMaxStar(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1)?.UpStarCounts.Count ?? 1;
	}

	public static VirtualActor Create(int p1)
	{
		StaticActor.Builder._0024wOB(p1);
		CharacterInfo characterInfo = new CharacterInfo(p1);
		characterInfo._0024PGb();
		characterInfo.Level = GetMaxLevel();
		characterInfo.Star = GetMaxStar(p1);
		StaticActorCharacterDCProvider p2 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>()));
		return new VirtualActor(characterInfo, null, p2);
	}
}

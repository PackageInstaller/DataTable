using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class VirtualActor : StaticActor
{
	public VirtualActor(CharacterInfo _1, IGamePlayerActorEnv _1, IStaticActorCharacterDCProvider _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		: base(_1, _1, _1, null, _1)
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

	public static int GetMaxStar(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1)?.UpStarCounts.Count ?? 1;
	}

	public static VirtualActor Create(int _1)
	{
		StaticActor.Builder._0024SnB(_1);
		CharacterInfo characterInfo = new CharacterInfo(_1);
		characterInfo._0024hgb();
		characterInfo.Level = GetMaxLevel();
		characterInfo.Star = GetMaxStar(_1);
		StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>()));
		return new VirtualActor(characterInfo, null, staticActorCharacterDCProvider);
	}
}

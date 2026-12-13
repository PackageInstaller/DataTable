using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterHelper
{
	public static IStaticActor _0024MIB(int _1, int _1, int _1 = 0, List<int> _1 = null, List<int> _1 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = TopLevelCharacterHelper._0024sIA(_1, _1, _1, _1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = CharacterInfo._0024Kgb(charInstanceInfo);
		ConfigDataCharacterTopLvFixInfo configDataCharacterTopLvFixInfo = ConfigDataLoader.Instance.GetConfigDataCharacterTopLvFixInfo(_1);
		if (configDataCharacterTopLvFixInfo != null)
		{
			characterInfo.TopLevelFixPropGroupIdRT = configDataCharacterTopLvFixInfo.FixPropertyGroupId;
			characterInfo.SouShenCostPropsFixRT = _1 / 100;
		}
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(charInstanceInfo.m_charId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo != null)
		{
			foreach (int achievement in divineWeaponInfo.Achievements)
			{
				CharacterAchievementInfo characterAchievementInfo = new CharacterAchievementInfo();
				characterAchievementInfo.AchievementId = achievement;
				characterAchievementInfo.IsCompleted = true;
				characterAchievementInfo.IsGetReward = true;
				characterInfo.m_listStarInfo.AchievementInfos.Add(characterAchievementInfo);
			}
		}
		return StaticActor.Builder._0024vnB(new SoulItemInfo[0], new Dictionary<CharacterEquipType, InstanceBagItem>(), characterInfo, null, StaticActorSourceFromType.SouShenCharacterCard);
	}
}

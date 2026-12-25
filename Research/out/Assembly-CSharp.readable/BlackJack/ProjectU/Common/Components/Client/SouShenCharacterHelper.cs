using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterHelper
{
	public static IStaticActor _0024hkB(int p1, int p2, int p3 = 0, List<int> p4 = null, List<int> p5 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1) == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = TopLevelCharacterHelper._0024MjA(p1, p2, p4, p5);
		if (charInstanceInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = CharacterInfo._0024tGb(charInstanceInfo);
		ConfigDataCharacterTopLvFixInfo configDataCharacterTopLvFixInfo = ConfigDataLoader.Instance.GetConfigDataCharacterTopLvFixInfo(p1);
		if (configDataCharacterTopLvFixInfo != null)
		{
			characterInfo.TopLevelFixPropGroupIdRT = configDataCharacterTopLvFixInfo.FixPropertyGroupId;
			characterInfo.SouShenCostPropsFixRT = p3 / 100;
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
		return StaticActor.Builder._0024YOB(new SoulItemInfo[0], new Dictionary<CharacterEquipType, InstanceBagItem>(), characterInfo, null, StaticActorSourceFromType.SouShenCharacterCard);
	}
}

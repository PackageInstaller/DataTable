using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsHomeBuildingLevelGreaterThan)]
public class GuideConditionIsHomeBuildingLevelGreaterThan : GuideCondition
{
	private static Dictionary<string, HomeBuildingType> m_typeMap;

	static GuideConditionIsHomeBuildingLevelGreaterThan()
	{
		m_typeMap = new Dictionary<string, HomeBuildingType>();
		foreach (HomeBuildingType value in Enum.GetValues(typeof(HomeBuildingType)))
		{
			string key = value.ToString().Substring(typeof(HomeBuildingType).Name.Length + 1);
			m_typeMap.Add(key, value);
		}
	}

	protected override bool OnCheck()
	{
		string param = GetParam<string>(0);
		if (!m_typeMap.TryGetValue(param, out var value))
		{
			return false;
		}
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(value);
		if (homeBuilding == null)
		{
			return false;
		}
		int param2 = GetParam<int>(1);
		return homeBuilding.GetLevel() > param2;
	}
}

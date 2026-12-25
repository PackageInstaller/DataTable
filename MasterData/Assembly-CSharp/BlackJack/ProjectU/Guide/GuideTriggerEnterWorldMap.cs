using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_EnterWorldMap)]
public class GuideTriggerEnterWorldMap : GuideTrigger
{
	private static Dictionary<string, WorldMapType> m_typeMap;

	static GuideTriggerEnterWorldMap()
	{
		m_typeMap = new Dictionary<string, WorldMapType>();
		foreach (WorldMapType value in Enum.GetValues(typeof(WorldMapType)))
		{
			string key = value.ToString().Substring(typeof(WorldMapType).Name.Length + 1);
			m_typeMap.Add(key, value);
		}
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnEnterCompleted, TryTrigger);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnEnterMapEnd, TryTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnEnterCompleted, TryTrigger);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnEnterMapEnd, TryTrigger);
	}

	protected override bool CheckTrigger()
	{
		if (WorldMapUtil.CurrentStateIsCamp || WorldMapUtil.CurrentStateIsActivityCamp)
		{
			return false;
		}
		if (m_prmList.Count > 0)
		{
			ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
			if (curMapInfo == null)
			{
				return false;
			}
			WorldMapType worldMapType = curMapInfo.Type;
			for (int i = 0; i < m_prmList.Count; i++)
			{
				if (m_typeMap.TryGetValue(m_prmList.get_Item(i), out var value) && worldMapType == value)
				{
					return true;
				}
			}
			return false;
		}
		return WorldMapUtil.IsCurMapWorldMap();
	}

	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		LogCondition();
	}
}

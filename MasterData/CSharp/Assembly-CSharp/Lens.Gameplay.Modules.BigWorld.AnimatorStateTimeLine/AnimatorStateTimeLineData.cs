using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorStateTimeLineData : ScriptableObject
{
	public string stateName;

	public int layer;

	public RuntimeAnimatorTimelineData timeData;

	public List<RuntimeAnimatorTimelineData> overrideTimeData = new List<RuntimeAnimatorTimelineData>();

	public RuntimeAnimatorTimelineData GetTimelineDataByOvId(int ovid)
	{
		if (ovid == 0)
		{
			return timeData;
		}
		for (int i = 0; i < overrideTimeData.Count; i++)
		{
			if (overrideTimeData.get_Item(i).overrideId == ovid)
			{
				return overrideTimeData.get_Item(i);
			}
		}
		return null;
	}
}

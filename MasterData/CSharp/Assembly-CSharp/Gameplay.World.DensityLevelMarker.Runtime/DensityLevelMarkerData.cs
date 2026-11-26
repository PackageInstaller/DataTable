using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.World.DensityLevelMarker.Runtime;

public class DensityLevelMarkerData : ScriptableObject
{
	public enum EDensityLevel
	{
		XHighPriority = 0,
		HighPriority = 1,
		MediumPriority = 2,
		LowPriority = 3,
		TaskOnly = 4,
		Invalid = 9999
	}

	public enum EDensitySettingLevel
	{
		Low,
		Medium,
		High,
		XHigh
	}

	public enum EDensityOverrideSource
	{
		Invalid = -1,
		Task
	}

	[Serializable]
	public class SingleDensityLevelMarkerData
	{
		public int worldMapId;

		public int level;

		public EDensityLevel NpcDensityLevel => (EDensityLevel)level;
	}

	[Serializable]
	public class MapDensityLevelMarkerData
	{
		public int mapId;

		public List<SingleDensityLevelMarkerData> unitDatas;
	}

	public List<MapDensityLevelMarkerData> mapDatas;
}

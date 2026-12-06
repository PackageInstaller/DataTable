using System;
using System.Collections.Generic;
using UnityEngine;

namespace DynamicWorld;

[Serializable]
public class DZDynamicSceneProfilerObject : ScriptableObject
{
	public DZDynamicSceneOverviewProfilerData overviewProfilerData;

	public List<DZDynamicSceneProfilerData> profilerDatas = new List<DZDynamicSceneProfilerData>();
}

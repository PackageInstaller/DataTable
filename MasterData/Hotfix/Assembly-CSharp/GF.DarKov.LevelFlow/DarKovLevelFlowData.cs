using System;
using System.Collections.Generic;

namespace GF.DarKov.LevelFlow;

[Serializable]
public sealed class DarKovLevelFlowData
{
	public uint flowId;

	public string flowName;

	public List<DarKovLevelStopData> stops = new List<DarKovLevelStopData>();
}

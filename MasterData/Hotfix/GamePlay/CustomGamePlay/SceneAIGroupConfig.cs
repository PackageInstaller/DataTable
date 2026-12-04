using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class SceneAIGroupConfig
{
	public string _EventName;

	public List<List<int>> _StageSpawnIDList;

	public List<List<uint>> _StageSpawnWeightList;

	public List<uint> _StageLimitList;

	public uint _SpawnLimitSecond;
}

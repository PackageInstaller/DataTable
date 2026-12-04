using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class SceneAILineConfig
{
	public string EventName;

	public List<List<List<int>>> LineSpawnIDList;

	public List<int> TimeUpgradeList;

	public List<int> ScoreUpgradeList;

	public List<int> TurretDeadUpgradeList;

	public int EnhanceAttrInterval;

	public Dictionary<int, int> EnhanceAttrRate;

	public ETeam BelongTeam;

	public int RespawnInterval;
}

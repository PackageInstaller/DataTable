using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterSpawnLineData
{
	[Header("兵线 轮换波数")]
	public List<MonsterSpawnLineWaveData> WaveDatas;

	[Header("兵线 升级时间点 单位/秒")]
	public int TimeUpgrade;

	[Header("兵线 升级团队积分")]
	public int Score;

	[Header("兵线 推倒防御塔Id")]
	public TurretSpawnPoint TurretSpawnData;
}

using System.Collections.Generic;

namespace CustomGamePlay;

public struct MonsterKillStageData
{
	public long MissionId;

	public float BattleTimeLimit;

	public float MonsterRefreshInterval;

	public int MonsterPresentMaxCount;

	public int ZakoCount;

	public int NormalCount;

	public int EliteCount;

	public List<MonsterKillBossConfig>? BossConfig;
}

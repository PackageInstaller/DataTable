using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattleEndData : IPODFactory
{
	public long battleID;

	public int successTeam;

	public long hostPlayerId;

	public BattleType battleType;

	public List<BattlePlayer> players;

	public List<BattleUnitStatistics> statistics = new List<BattleUnitStatistics>();

	public List<int> allMonsterTeam = new List<int>();

	public List<int> deadMonsters = new List<int>();

	public int bossHpTotal;

	public int bossHpLast;

	public int monsterTeamGroup;

	public int restartCount;

	public IPOD GeneratePOD()
	{
		return new BattleEndPOD
		{
			battleId = battleID,
			battleType = battleType,
			hostPlayerId = hostPlayerId,
			successTeam = (BattleTeamId)successTeam
		};
	}

	public BattleStatisticsPOD GenStatisticPOD(long pid = 0L)
	{
		BattleStatisticsPOD battleStatisticsPOD = new BattleStatisticsPOD();
		foreach (BattleUnitStatistics statistic in statistics)
		{
			BattleUnitPOD unit = statistic.unit;
			if (unit.pid != 0L && (pid <= 0 || unit.pid == pid))
			{
				int hp = unit.attrs[1];
				int sp = unit.attrs[7];
				battleStatisticsPOD.units.Add(new BattleStatisticsUnitPOD
				{
					cid = unit.configID,
					skinCid = unit.skinID,
					hp = hp,
					sp = sp,
					maxHp = unit.attrs[2],
					maxSp = unit.attrs[9],
					damage = statistic.damage,
					cure = statistic.cure,
					hurt = statistic.hurt,
					isMvp = statistic.isMvp
				});
			}
		}
		battleStatisticsPOD.allMonsterTeam.AddRange(allMonsterTeam);
		battleStatisticsPOD.bossTotalHp = bossHpTotal;
		battleStatisticsPOD.bossLastHp = bossHpLast;
		return battleStatisticsPOD;
	}
}

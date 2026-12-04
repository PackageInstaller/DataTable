using System.Collections.Generic;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleSettlementData
{
	public BattleResultType resultType;

	public int recommendedCombatPower;

	public List<int> allMonsterTeam = new List<int>();

	public List<BattleStatisticsUnitPOD> statisticsPods = new List<BattleStatisticsUnitPOD>();

	public List<(int, int)> rewards = new List<(int, int)>();

	public static BattleSettlementData Parse(BattleSettlementPOD settlementPOD, int recommendedCombatPower = 0)
	{
		BattleSettlementData battleSettlementData = new BattleSettlementData();
		battleSettlementData.resultType = settlementPOD.resultType;
		battleSettlementData.recommendedCombatPower = recommendedCombatPower;
		if (settlementPOD.statisticsPOD != null)
		{
			battleSettlementData.statisticsPods = settlementPOD.statisticsPOD.units;
			battleSettlementData.allMonsterTeam.AddRange(settlementPOD.statisticsPOD.unsafe_allMonsterTeam);
		}
		else
		{
			battleSettlementData.statisticsPods = new List<BattleStatisticsUnitPOD>();
		}
		if (settlementPOD.awards != null && settlementPOD.awards.Count > 0)
		{
			foreach (ItemShowPOD award in settlementPOD.awards)
			{
				battleSettlementData.rewards.Add((award.cid, award.num));
			}
		}
		return battleSettlementData;
	}
}

using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class BattleResultFriendlyArena : BattleResultMultiPlayer
{
	protected override void CollectBattleEndStepParam()
	{
		base.CollectBattleEndStepParam();
		if (m_collection.battleType == BattleType.BattleType_PeakArena)
		{
			m_battleEndStepParamMap.Add("BattleMode", m_collection.battleMode);
		}
		else if (m_collection.battleType == BattleType.BattleType_PeakArenaPlus)
		{
			m_battleEndStepParamMap.Add("BattleMode", m_collection.battleMode);
		}
		else if (m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			m_battleEndStepParamMap.Add("BattleMode", m_collection.battleMode);
		}
	}
}

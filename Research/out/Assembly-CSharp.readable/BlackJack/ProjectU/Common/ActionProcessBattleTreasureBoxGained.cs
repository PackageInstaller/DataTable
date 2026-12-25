using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBattleTreasureBoxGained : ActionProcess
{
	public ConfigDataBattleTreasureBoxInfo m_battleTreasureBoxInfo;

	public BattleActorChar m_actor;

	public ActionProcessBattleTreasureBoxGained(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BattleTreasureBoxGained;
	}
}

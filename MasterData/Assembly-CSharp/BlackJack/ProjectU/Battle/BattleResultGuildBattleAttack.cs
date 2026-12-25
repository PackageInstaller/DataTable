using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultGuildBattleAttack : BattleResultLocal
{
	private ulong m_targetGuildId;

	private int m_attackIndex;

	private int m_teamIndex;

	private int m_battleTypeTag;

	protected override int sectionId => m_attackIndex;

	protected override bool canRetry => false;

	protected override bool needSendNetTaskOnLose => true;

	protected override bool needSendNetTaskOnFormation => false;

	protected override void OnInit()
	{
		m_targetGuildId = GameStaticVar.gamePlayer._0024vBe()?.TargetGuildId ?? 0;
		m_attackIndex = GameStaticVar.gamePlayer._0024KKd(0);
		m_teamIndex = GameStaticVar.gamePlayer._0024KKd(1);
		m_battleTypeTag = GameStaticVar.gamePlayer._0024KKd(2);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (m_battleTypeTag == 1)
		{
			return new GuildBattleSimulationFinishNetTask(m_attackIndex, m_record);
		}
		return new GuildBattleAttackFinishNetTask(m_targetGuildId, m_attackIndex, m_teamIndex, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		NetWorkTaskBase netWorkTaskBase = null;
		netWorkTaskBase = ((m_battleTypeTag != 1) ? ((NetWorkTaskBase)new GuildBattleAttackStartNetTask(m_targetGuildId, m_teamIndex, m_attackIndex)) : ((NetWorkTaskBase)new GuildBattleSimulationStartNetTask(m_attackIndex)));
		netWorkTaskBase.EventOnStop += OnNetTaskEnd;
		netWorkTaskBase.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		NetWorkTaskBase netWorkTaskBase = p1 as NetWorkTaskBase;
		HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("BattleTypeTag", m_battleTypeTag);
		m_battleEndStepParamMap.Add("IsDefendSetting", false);
		m_battleEndStepParamMap.Add("TargetGuildId", m_targetGuildId);
		m_battleEndStepParamMap.Add("BattleFinishNetResult", m_collection.result);
		m_battleEndStepParamMap.Add("BreakIndex", m_attackIndex);
	}
}

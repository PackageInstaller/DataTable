using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleCommandCommitReqNetTask : BattleNetTaskBase
{
	private ulong m_gameSessionId;

	private IRawBattleCommand m_rawBattleCommand;

	public BattleCommandCommitReqNetTask(ulong p1, IRawBattleCommand p2)
	{
		m_gameSessionId = p1;
		m_rawBattleCommand = p2;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendBattleCommandCommitReq(m_gameSessionId, m_rawBattleCommand);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBattleCommandCommitAck += OnCommandCommitFail;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBattleCommandCommitAck -= OnCommandCommitFail;
	}

	private void OnCommandCommitFail(IRawBattleCommand p1, int p2)
	{
		if (p2 != 0)
		{
			DebugUtility._0024WDb("BattleCommandCommitReqNetTask::OnCommandCommit result:{0}", p2);
		}
		OnMessageAck(p2);
	}
}

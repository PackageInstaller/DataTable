using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleCommandCommitReqNetTask : BattleNetTaskBase
{
	private ulong m_gameSessionId;

	private IRawBattleCommand m_rawBattleCommand;

	public BattleCommandCommitReqNetTask(ulong _1, IRawBattleCommand _1)
	{
		m_gameSessionId = _1;
		m_rawBattleCommand = _1;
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

	private void OnCommandCommitFail(IRawBattleCommand _1, int _1)
	{
		if (_1 != 0)
		{
			DebugUtility._0024Pdb("BattleCommandCommitReqNetTask::OnCommandCommit result:{0}", _1);
		}
		OnMessageAck(_1);
	}
}

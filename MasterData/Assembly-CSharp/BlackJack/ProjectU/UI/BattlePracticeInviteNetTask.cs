using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeInviteNetTask : NetWorkTaskBase
{
	private string m_targetUserId;

	private int m_practiceMode;

	private int m_battleType;

	private int m_battleMode;

	private int m_sceneId;

	public int OverdueTime { get; set; }

	public BattlePracticeInviteNetTask(string _1, int _1, int _1 = 17, int _1 = 0, int _1 = 0)
	{
		m_targetUserId = _1;
		m_practiceMode = _1;
		m_battleType = _1;
		m_battleMode = _1;
		m_sceneId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnArenaBattleInviteAck += OnBattlePracticeInviteAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnArenaBattleInviteAck -= OnBattlePracticeInviteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendArenaBattleInviteReq(m_targetUserId, m_practiceMode, m_battleType, m_battleMode, m_sceneId);
	}

	protected void OnBattlePracticeInviteAck(int _1, int _1)
	{
		Result = _1;
		OverdueTime = _1;
		OnTransactionComplete();
	}
}

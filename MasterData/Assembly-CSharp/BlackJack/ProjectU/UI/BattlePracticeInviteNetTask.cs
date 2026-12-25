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

	public BattlePracticeInviteNetTask(string p1, int p2, int p3 = 17, int p4 = 0, int p5 = 0)
	{
		m_targetUserId = p1;
		m_practiceMode = p2;
		m_battleType = p3;
		m_battleMode = p4;
		m_sceneId = p5;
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

	protected void OnBattlePracticeInviteAck(int p1, int p2)
	{
		Result = p1;
		OverdueTime = p2;
		OnTransactionComplete();
	}
}

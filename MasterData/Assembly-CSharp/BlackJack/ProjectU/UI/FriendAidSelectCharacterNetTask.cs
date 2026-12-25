using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FriendAidSelectCharacterNetTask : NetWorkTaskBase
{
	public CharInstanceInfo CharInsInfo;

	private string m_userId;

	private string m_userName;

	private bool m_isFriend;

	private int m_charId;

	public FriendAidSelectCharacterNetTask(string p1, string p2, bool p3, int p4)
	{
		m_userId = p1;
		m_userName = p2;
		m_isFriend = p3;
		m_charId = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAidSelectCharacterAck += OnFriendAidSelectCharacterAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAidSelectCharacterAck -= OnFriendAidSelectCharacterAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAidSelectCharacterReq(m_userId, m_userName, m_isFriend, m_charId);
	}

	private void OnFriendAidSelectCharacterAck(int p1, CharInstanceInfo p2)
	{
		Result = p1;
		CharInsInfo = p2;
		OnTransactionComplete();
	}
}

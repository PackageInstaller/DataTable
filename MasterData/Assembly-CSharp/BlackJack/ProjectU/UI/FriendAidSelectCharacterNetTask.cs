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

	public FriendAidSelectCharacterNetTask(string _1, string _1, bool _1, int _1)
	{
		m_userId = _1;
		m_userName = _1;
		m_isFriend = _1;
		m_charId = _1;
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

	private void OnFriendAidSelectCharacterAck(int _1, CharInstanceInfo _1)
	{
		Result = _1;
		CharInsInfo = _1;
		OnTransactionComplete();
	}
}

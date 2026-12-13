using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FriendAidGetCharacterInstanceInfoNetTask : NetWorkTaskBase
{
	private readonly string m_userId;

	private readonly int m_charId;

	public FriendAidGetCharacterInstanceInfoNetTask(string _1, int _1)
	{
		m_userId = _1;
		m_charId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAidGetCharacterInstanceInfoReq(m_userId, m_charId);
	}

	private void OnFriendAidGetCharacterInstanceInfo(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}

using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FriendAidGetCharacterInstanceInfoNetTask : NetWorkTaskBase
{
	private readonly string m_userId;

	private readonly int m_charId;

	public FriendAidGetCharacterInstanceInfoNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_charId = p2;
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

	private void OnFriendAidGetCharacterInstanceInfo(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendGroupCreateNetTask : NetWorkTaskBase
{
	private string m_groupNmae;

	private List<string> m_userIDList;

	public FriendGroupCreateNetTask(string p1, List<string> p2)
	{
		m_groupNmae = p1;
		m_userIDList = new List<string>(p2);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		_ = GameManager.Instance.PlayerContext;
		return true;
	}
}

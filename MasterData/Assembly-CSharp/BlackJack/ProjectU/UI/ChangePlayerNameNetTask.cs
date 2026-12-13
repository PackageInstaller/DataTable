using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangePlayerNameNetTask : NetWorkTaskBase
{
	public string m_playerNewName;

	private bool m_bSystemChanged;

	public ChangePlayerNameNetTask(string _1, bool _1 = false)
	{
		m_playerNewName = _1;
		m_bSystemChanged = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnPlayerNameChangeAck += OnPlayerNameChangeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerNameChangeAck -= OnPlayerNameChangeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerNameChangeReq(m_playerNewName, m_bSystemChanged);
	}

	protected void OnPlayerNameChangeAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}

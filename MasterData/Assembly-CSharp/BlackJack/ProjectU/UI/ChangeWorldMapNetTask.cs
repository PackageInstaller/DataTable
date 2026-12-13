using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeWorldMapNetTask : NetWorkTaskBase
{
	private int m_worldMapId;

	public int WorldMapId => m_worldMapId;

	public ChangeWorldMapNetTask(int _1)
	{
		m_worldMapId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnChangeWorld += OnEventOnChangeWorld;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnChangeWorld -= OnEventOnChangeWorld;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendChangeWorldMapReq(m_worldMapId);
	}

	private void OnEventOnChangeWorld(int _1, int _1)
	{
		Result = _1;
		m_worldMapId = _1;
		Stop();
	}
}

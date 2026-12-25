using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeWorldMapNetTask : NetWorkTaskBase
{
	private int m_worldMapId;

	public int WorldMapId => m_worldMapId;

	public ChangeWorldMapNetTask(int p1)
	{
		m_worldMapId = p1;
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

	private void OnEventOnChangeWorld(int p1, int p2)
	{
		Result = p1;
		m_worldMapId = p2;
		Stop();
	}
}

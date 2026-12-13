namespace BlackJack.ProjectU.UI;

public class SelectDefendBattleMapReqNetTask : ArenaNetTask
{
	private readonly int m_sceneMapId;

	public SelectDefendBattleMapReqNetTask(int _1)
	{
		m_sceneMapId = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendSelectDefendBattleMap(m_sceneMapId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSelectDefendBattleMap += OnSelectDefendBattleMap;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSelectDefendBattleMap -= OnSelectDefendBattleMap;
	}

	protected void OnSelectDefendBattleMap(int _1, int _1)
	{
		OnMessageAck(_1);
	}
}

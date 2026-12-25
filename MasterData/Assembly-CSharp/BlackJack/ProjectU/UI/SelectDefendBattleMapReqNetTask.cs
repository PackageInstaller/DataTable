namespace BlackJack.ProjectU.UI;

public class SelectDefendBattleMapReqNetTask : ArenaNetTask
{
	private readonly int m_sceneMapId;

	public SelectDefendBattleMapReqNetTask(int p1)
	{
		m_sceneMapId = p1;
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

	protected void OnSelectDefendBattleMap(int p1, int p2)
	{
		OnMessageAck(p1);
	}
}

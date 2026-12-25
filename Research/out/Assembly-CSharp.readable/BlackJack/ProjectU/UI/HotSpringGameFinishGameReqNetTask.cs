using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameFinishGameReqNetTask : NetWorkTaskBase<HotSpringGameFinishGameReqNetTask>
{
	public int m_levelId;

	public int m_startRandomSeed;

	public HotSpringGameStatisticInfo m_statisticInfo;

	public HotSpringGameFinishGameReqNetTask(int p1, int p2, HotSpringGameStatisticInfo p3)
	{
		m_levelId = p1;
		m_startRandomSeed = p2;
		m_statisticInfo = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringFinishGameAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringFinishGameAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendHotSpringFinishGameReq(m_levelId, m_startRandomSeed, m_statisticInfo);
	}

	protected void OnNetWorkAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}

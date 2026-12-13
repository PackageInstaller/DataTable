using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameFinishGameReqNetTask : NetWorkTaskBase<HotSpringGameFinishGameReqNetTask>
{
	public int m_levelId;

	public int m_startRandomSeed;

	public HotSpringGameStatisticInfo m_statisticInfo;

	public HotSpringGameFinishGameReqNetTask(int _1, int _1, HotSpringGameStatisticInfo _1)
	{
		m_levelId = _1;
		m_startRandomSeed = _1;
		m_statisticInfo = _1;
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

	protected void OnNetWorkAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}

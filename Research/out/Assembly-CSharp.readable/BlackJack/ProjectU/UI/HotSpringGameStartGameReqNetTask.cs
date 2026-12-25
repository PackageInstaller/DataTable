using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameStartGameReqNetTask : NetWorkTaskBase<HotSpringGameStartGameReqNetTask>
{
	public int m_levelId;

	public List<int> m_randomRoles;

	public int m_startRandomSeed;

	public HotSpringGameStartGameReqNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringStartGameAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringStartGameAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendHotSpringStartGameReq(m_levelId);
	}

	protected void OnNetWorkAck(int p1, int p2, int p3, List<int> p4)
	{
		Result = p1;
		m_startRandomSeed = p3;
		m_randomRoles = p4;
		OnTransactionComplete();
	}
}

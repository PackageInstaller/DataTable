using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameStartGameReqNetTask : NetWorkTaskBase<HotSpringGameStartGameReqNetTask>
{
	public int m_levelId;

	public List<int> m_randomRoles;

	public int m_startRandomSeed;

	public HotSpringGameStartGameReqNetTask(int _1)
	{
		m_levelId = _1;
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

	protected void OnNetWorkAck(int _1, int _1, int _1, List<int> _1)
	{
		Result = _1;
		m_startRandomSeed = _1;
		m_randomRoles = _1;
		OnTransactionComplete();
	}
}

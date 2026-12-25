using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalStrengthenReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalStrengthenReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public int currExp { get; private set; }

	public List<ItemInfo> useItems { get; private set; }

	public SBSectHuanShouCrystalStrengthenReqNetTask(long p1, int p2, List<ItemInfo> p3)
	{
		crystalInstanceId = p1;
		currExp = p2;
		useItems = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalStrengthenReq(crystalInstanceId, currExp, useItems);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalStrengthenAck += OnReqStrengthenAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalStrengthenAck -= OnReqStrengthenAck;
	}

	private void OnReqStrengthenAck(int p1, long p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}

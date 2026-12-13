using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalStrengthenReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalStrengthenReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public int currExp { get; private set; }

	public List<ItemInfo> useItems { get; private set; }

	public SBSectHuanShouCrystalStrengthenReqNetTask(long _1, int _1, List<ItemInfo> _1)
	{
		crystalInstanceId = _1;
		currExp = _1;
		useItems = _1;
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

	private void OnReqStrengthenAck(int _1, long _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}

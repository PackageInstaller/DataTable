using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalComposeNetTask : NetWorkTaskBase
{
	private int m_index;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> ItemList { get; set; }

	public HuanShouCrystalComposeNetTask(int _1)
	{
		m_index = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalGainFragRewardReq(m_index);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalGainFragRewardAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalGainFragRewardAck -= OnNetAck;
	}

	private void OnNetAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		ItemList = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}

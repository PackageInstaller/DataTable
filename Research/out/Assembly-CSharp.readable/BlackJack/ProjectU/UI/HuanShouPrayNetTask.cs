using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouPrayNetTask : NetWorkTaskBase
{
	private int m_prayPointId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> ItemList { get; set; }

	public HuanShouPrayNetTask(int p1)
	{
		m_prayPointId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouPrayReq(m_prayPointId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouPrayAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouPrayAck -= OnNetAck;
	}

	private void OnNetAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		ItemList = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainShopBuyNetTask : ProjectUNetWorkTansactionTask
{
	private int m_index;

	private List<BagItem> m_rewardList;

	public int index => m_index;

	public List<BagItem> rewardList => m_rewardList;

	public MountainShopBuyNetTask(int _1)
	{
		m_index = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainShopBuy += OnMountainShopBuy;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainShopBuy -= OnMountainShopBuy;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainShopBuy(m_index);
		}
		return result;
	}

	private void OnMountainShopBuy(int _1, int _1, List<BagItem> _1)
	{
		m_result = _1;
		m_index = _1;
		m_rewardList = _1;
		OnTransactionComplete();
	}
}

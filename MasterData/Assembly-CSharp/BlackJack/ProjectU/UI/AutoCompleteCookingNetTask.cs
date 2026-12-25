using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AutoCompleteCookingNetTask : NetWorkTaskBase
{
	private int m_dishId;

	private int m_dishCount;

	public List<BagItem> m_items;

	public int m_foodId;

	public int m_foodCount;

	public AutoCompleteCookingNetTask(int p1, int p2)
	{
		m_dishId = p1;
		m_dishCount = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAutoCookingAck += OnAutoCookingAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAutoCookingAck -= OnAutoCookingAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAutoCookingFoodReq(m_dishId, m_dishCount);
	}

	private void OnAutoCookingAck(int p1, int p2, int p3)
	{
		Result = p1;
		m_foodId = p2;
		m_foodCount = p3;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_foodId);
		m_items = new List<BagItem>();
		m_items.Add(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, m_foodCount));
		OnTransactionComplete();
	}
}

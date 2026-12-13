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

	public AutoCompleteCookingNetTask(int _1, int _1)
	{
		m_dishId = _1;
		m_dishCount = _1;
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

	private void OnAutoCookingAck(int _1, int _1, int _1)
	{
		Result = _1;
		m_foodId = _1;
		m_foodCount = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_foodId);
		m_items = new List<BagItem>();
		m_items.Add(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, m_foodCount));
		OnTransactionComplete();
	}
}

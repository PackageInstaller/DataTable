using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoExtractNetTask : PeakArenaNetTaskBase<FaBaoLingBaoExtractNetTask>
{
	public int extractCount { get; private set; }

	public int perNum { get; private set; }

	public List<BagItem> rewards { get; private set; }

	public List<BagItem> decomposeItems { get; private set; }

	public BagItem decomposeGetMaterial { get; private set; }

	public FaBaoLingBaoExtractNetTask(int p1)
	{
		m_autoRetry = false;
		extractCount = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnFaBaoLinbaoExtractAck += OnExtractAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnFaBaoLinbaoExtractAck -= OnExtractAck;
	}

	protected void OnExtractAck(int p1, int p2, int p3, List<BagItem> p4, Dictionary<int, int> p5, int p6)
	{
		Result = p1;
		perNum = p3;
		rewards = p4;
		if (p6 > 0)
		{
			ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
			if (configDataFabaoLinbaoDecomposeItem != null)
			{
				decomposeGetMaterial = new BagItem(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, p6);
				decomposeItems = new List<BagItem>();
				foreach (KeyValuePair<int, int> item in p5)
				{
					for (int i = 0; i < p4.Count; i++)
					{
						if (item.Key == p4.get_Item(i).m_itemId)
						{
							decomposeItems.Add(new BagItem(p4.get_Item(i).m_type, item.Key, item.Value));
							break;
						}
					}
				}
			}
		}
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFaBaoLinbaoExtractReq(extractCount);
	}
}

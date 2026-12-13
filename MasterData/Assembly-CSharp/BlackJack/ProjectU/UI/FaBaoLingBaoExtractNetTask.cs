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

	public FaBaoLingBaoExtractNetTask(int _1)
	{
		m_autoRetry = false;
		extractCount = _1;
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

	protected void OnExtractAck(int _1, int _1, int _1, List<BagItem> _1, Dictionary<int, int> _1, int _1)
	{
		Result = _1;
		perNum = _1;
		rewards = _1;
		if (_1 > 0)
		{
			ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
			if (configDataFabaoLinbaoDecomposeItem != null)
			{
				decomposeGetMaterial = new BagItem(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, _1);
				decomposeItems = new List<BagItem>();
				foreach (KeyValuePair<int, int> item in _1)
				{
					for (int i = 0; i < _1.Count; i++)
					{
						if (item.Key == _1.get_Item(i).m_itemId)
						{
							decomposeItems.Add(new BagItem(_1.get_Item(i).m_type, item.Key, item.Value));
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

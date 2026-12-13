using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class SelectCardUIUtil
{
	public static int GetSpecialTicketId(ConfigDataCardPoolInfo _1, SelectCardCostTypeResult _1, bool _1)
	{
		if (_1 != null && _1.CostType == SelectCardCostType.SpecialTicket && _1.SpecialTicketId > 0)
		{
			return _1.SpecialTicketId;
		}
		if (_1 == null || _1.SpecialTickets == null || _1.SpecialTickets.Count <= 0)
		{
			return 0;
		}
		for (int i = 0; i < _1.SpecialTickets.Count; i++)
		{
			if (_1.SpecialTickets.get_Item(i).IsSingle == _1)
			{
				return _1.SpecialTickets.get_Item(i).Ticket;
			}
		}
		return _1.SpecialTickets.get_Item(0).Ticket;
	}

	public static void UpdateSpecialTicketCostView(int _1, Text _1, Image _1, bool _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			if (_1 != null)
			{
				string arg = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
				int num = (_1 ? 1 : 10);
				_1.SetTextSafely($"{arg}x{num}");
			}
			UIUtility.SetItemIcon(_1, _1, ItemType.ItemType_Item);
		}
	}

	public static int GetAllSelectedCountWithShare(int _1)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024IRD(_1);
		if (cardPoolInfo == null)
		{
			return 0;
		}
		int num = cardPoolInfo._0024lKb();
		if (cardPoolInfo.Config.PresentShareGroupId != 0)
		{
			foreach (int cardPoolId in ConfigDataLoader.Instance.GetConfigDataPresentFormShareGroupInfo(cardPoolInfo.Config.PresentShareGroupId).CardPoolIds)
			{
				if (cardPoolId != _1)
				{
					CardPoolInfo cardPoolInfo2 = GameStaticVar.gamePlayer._0024IRD(cardPoolId);
					num += cardPoolInfo2._0024lKb();
				}
			}
		}
		return num;
	}
}

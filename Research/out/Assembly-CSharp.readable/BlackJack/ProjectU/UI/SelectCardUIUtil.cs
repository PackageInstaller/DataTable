using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class SelectCardUIUtil
{
	public static int GetSpecialTicketId(ConfigDataCardPoolInfo p1, SelectCardCostTypeResult p2, bool p3)
	{
		if (p2 != null && p2.CostType == SelectCardCostType.SpecialTicket && p2.SpecialTicketId > 0)
		{
			return p2.SpecialTicketId;
		}
		if (p1 == null || p1.SpecialTickets == null || p1.SpecialTickets.Count <= 0)
		{
			return 0;
		}
		for (int i = 0; i < p1.SpecialTickets.Count; i++)
		{
			if (p1.SpecialTickets.get_Item(i).IsSingle == p3)
			{
				return p1.SpecialTickets.get_Item(i).Ticket;
			}
		}
		return p1.SpecialTickets.get_Item(0).Ticket;
	}

	public static void UpdateSpecialTicketCostView(int p1, Text p2, Image p3, bool p4)
	{
		if (p1 <= 0)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			if (p2 != null)
			{
				string arg = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
				int num = (p4 ? 1 : 10);
				p2.SetTextSafely($"{arg}x{num}");
			}
			UIUtility.SetItemIcon(p3, p1, ItemType.ItemType_Item);
		}
	}

	public static int GetAllSelectedCountWithShare(int p1)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(p1);
		if (cardPoolInfo == null)
		{
			return 0;
		}
		int num = cardPoolInfo._0024Ulb();
		if (cardPoolInfo.Config.PresentShareGroupId != 0)
		{
			foreach (int cardPoolId in ConfigDataLoader.Instance.GetConfigDataPresentFormShareGroupInfo(cardPoolInfo.Config.PresentShareGroupId).CardPoolIds)
			{
				if (cardPoolId != p1)
				{
					CardPoolInfo cardPoolInfo2 = GameStaticVar.gamePlayer._0024cyD(cardPoolId);
					num += cardPoolInfo2._0024Ulb();
				}
			}
		}
		return num;
	}
}

using System.Collections.Generic;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class StoreVIPCardRulePanelController : APanelController
{
	private MonoStoreVIPCardRulePanelController monoData;

	protected override void OnOpen()
	{
		monoData.transScrollDesc.GetComponent<ScrollView>().verticalNormalizedPosition = 1f;
		MonthlyWeeklyCard monthlyWeeklyCard = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get(1);
		monoData.txtDesc.SetTBText(monthlyWeeklyCard.Help);
		MonoVIPCardRuleRewardItem component = monoData.transMoon.GetComponent<MonoVIPCardRuleRewardItem>();
		SetRewardItem(component, VIPCardIds.Monthly);
		MonoVIPCardRuleRewardItem component2 = monoData.transWeek.GetComponent<MonoVIPCardRuleRewardItem>();
		SetRewardItem(component2, VIPCardIds.Weekly);
	}

	protected override void OnClose()
	{
	}

	private void SetRewardItem(MonoVIPCardRuleRewardItem item, VIPCardIds id)
	{
		MonthlyWeeklyCard monthlyWeeklyCard = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get((int)id);
		item.txtTitle.SetTBText(monthlyWeeklyCard.Title);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		using (Dictionary<int, int>.Enumerator enumerator = monthlyWeeklyCard.Instantlyrewards.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				int num = current.Key;
				if (num == 99)
				{
					num = 2;
				}
				if (dictionary.ContainsKey(num))
				{
					dictionary.get_Item(num) += current.Value;
				}
				else
				{
					dictionary.Add(num, current.Value);
				}
				item.txtOneDesc.SetText("×" + IntToStringCache.ToStringCached(current.Value));
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(num).Icon, item.imgOnceIcon);
			}
		}
		foreach (KeyValuePair<int, int> everdayreward in monthlyWeeklyCard.Everdayrewards)
		{
			int num2 = everdayreward.Key;
			if (num2 == 99)
			{
				num2 = 2;
			}
			int num3 = everdayreward.Value * monthlyWeeklyCard.Days;
			if (dictionary.ContainsKey(num2))
			{
				dictionary.get_Item(num2) += num3;
			}
			else
			{
				dictionary.Add(num2, num3);
			}
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num2);
			if (num2 == 2)
			{
				item.txtEveryDesc.SetText("×" + IntToStringCache.ToStringCached(everdayreward.Value));
				UIUtils.SetImageAsync(itemsBase.Icon, item.imgEveryIcon);
			}
			else
			{
				item.txtEveryTicket.SetText("×" + IntToStringCache.ToStringCached(everdayreward.Value));
				UIUtils.SetImageAsync(itemsBase.Icon, item.imgEveryTicket);
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(item2.Key);
			if (item2.Key == 2)
			{
				item.txtTotalDesc.SetText("×" + IntToStringCache.ToStringCached(item2.Value));
				UIUtils.SetImageAsync(itemsBase2.Icon, item.imgTotalIcon);
			}
			else
			{
				item.txtTotalTicket.SetText("×" + IntToStringCache.ToStringCached(item2.Value));
				UIUtils.SetImageAsync(itemsBase2.Icon, item.imgTotalTicket);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreVIPCardRulePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

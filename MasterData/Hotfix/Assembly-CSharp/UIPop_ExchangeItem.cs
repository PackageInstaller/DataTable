using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ExchangeItem : UIBase
{
	public Transform trans_costList;

	public Transform trans_exchangeItem;

	public UILabel label_content;

	public UILabel label_limit;

	public UIGrid ui_grid;

	public UIComponent_RewardItem[] _compCostItems = new UIComponent_RewardItem[2];

	public UIComponent_RewardItem compExchangeItem;

	public Action _sureAction;

	public void CallBack_ClickSure()
	{
		_sureAction?.Invoke();
		CB_BottomBack();
	}

	public override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExchangeItem_RefreshUI>(RefreshUI);
		base.Init();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExchangeItem_RefreshUI>(RefreshUI);
	}

	public void RefreshUI(List<VecInt2> costList, VecInt2 exchangeItem, string limitStr, Action sureAction)
	{
		if (costList == null)
		{
			return;
		}
		_sureAction = sureAction;
		for (int i = 0; i < _compCostItems.Length; i++)
		{
			if (i < costList.Count)
			{
				GLMisc.SetActive(_compCostItems[i], in_enable: true);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(costList.get_Item(i).x);
				_compCostItems[i].RefreshData(data, costList.get_Item(i).y);
			}
			else
			{
				GLMisc.SetActive(_compCostItems[i], in_enable: false);
			}
		}
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(exchangeItem.x);
		if (data2 != null)
		{
			compExchangeItem.RefreshData(data2, exchangeItem.y);
		}
		string itemStr = GetItemStr(exchangeItem);
		string itemStr2 = GetItemStr(costList.get_Item(0));
		if (costList.Count == 2)
		{
			string itemStr3 = GetItemStr(costList.get_Item(1));
			GLMisc.SetText(label_content, GLMisc.StringText("UIPop_ExchangeStaminaText7", itemStr2, itemStr3, itemStr));
		}
		else
		{
			GLMisc.SetText(label_content, GLMisc.StringText("UIPop_ExchangeStaminaText8", itemStr2, itemStr));
		}
		GLMisc.SetText(label_limit, limitStr);
	}

	private string GetItemStr(VecInt2 itemdata)
	{
		_ = string.Empty;
		int x = itemdata.x;
		return "[d0ff95]" + itemdata.y + "[-]" + DataMisc.GetItemName(x);
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpecificResourceExchangeUIController : UIControllerBase
{
	public Action AcionOnCloseClick;

	public Action<int> ActionOnExchange;

	private GameObjectPool<SpecificResourceExchangeItemUIController> m_exchangeItemPool = new GameObjectPool<SpecificResourceExchangeItemUIController>();

	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BGImage/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exchangeItemRoot;

	[AutoBind("./ScrollView/Viewport/Content/Itemgroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_exchangeItemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_exchangeItemPool.Setup(m_exchangeItemProto, m_exchangeItemRoot);
		m_closeBtn.AddClickListener(() =>
		{
			if (AcionOnCloseClick != null)
			{
				AcionOnCloseClick();
			}
		});
		m_explainBtn.AddClickListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterExclusiveMaterialExchange);
		});
	}

	public void ShowUI(List<UTuple<ItemInfo, ItemInfo>> p1, int p2, List<int> p3)
	{
		m_charId = p2;
		m_exchangeItemPool.Deactive();
		p1.Sort(ExchangeItemsSort);
		foreach (UTuple<ItemInfo, ItemInfo> item in p1)
		{
			SpecificResourceExchangeItemUIController specificResourceExchangeItemUIController = m_exchangeItemPool.Allocate();
			GameStaticVar.gamePlayer._0024qND(p2, item.Item1.ItemId, p3: false, out var p4, out var p5, out var _);
			specificResourceExchangeItemUIController.FillItem(p6: p5 == 0 && p3 != null && p3.Contains(item.Item1.ItemId), p1: item.Item1.ItemId, p2: item.Item1.Count, p3: item.Item2.ItemId, p4: p4, p5: p5);
			UTuple<ItemInfo, ItemInfo> exchangeInfoCopy = item;
			specificResourceExchangeItemUIController.ActionOnExchange = () =>
			{
				if (ActionOnExchange != null)
				{
					ActionOnExchange(exchangeInfoCopy.Item1.ItemId);
				}
			};
		}
		m_scrollRect.verticalNormalizedPosition = 1f;
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private int ExchangeItemsSort(UTuple<ItemInfo, ItemInfo> p1, UTuple<ItemInfo, ItemInfo> p2)
	{
		GameStaticVar.gamePlayer._0024qND(m_charId, p1.Item1.ItemId, p3: false, out var p3, out var p4, out var p5);
		GameStaticVar.gamePlayer._0024qND(m_charId, p2.Item1.ItemId, p3: false, out var p6, out var p7, out p5);
		if (p4 == 0 && p7 == 0)
		{
			return p1.Item2.ItemId.CompareTo(p2.Item2.ItemId);
		}
		if (p3 == p6)
		{
			return p7.CompareTo(p4);
		}
		return p6.CompareTo(p3);
	}
}

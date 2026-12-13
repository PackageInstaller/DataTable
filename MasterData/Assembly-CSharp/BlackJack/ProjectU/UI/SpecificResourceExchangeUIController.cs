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

	public void ShowUI(List<UTuple<ItemInfo, ItemInfo>> _1, int _1, List<int> _1)
	{
		m_charId = _1;
		m_exchangeItemPool.Deactive();
		_1.Sort(ExchangeItemsSort);
		foreach (UTuple<ItemInfo, ItemInfo> item in _1)
		{
			SpecificResourceExchangeItemUIController specificResourceExchangeItemUIController = m_exchangeItemPool.Allocate();
			GameStaticVar.gamePlayer._0024oMD(_1, item.Item1.ItemId, _1: false, out var _2, out var _3, out var _);
			bool flag = _3 == 0 && _1 != null && _1.Contains(item.Item1.ItemId);
			specificResourceExchangeItemUIController.FillItem(item.Item1.ItemId, item.Item1.Count, item.Item2.ItemId, _2, _3, flag);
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

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private int ExchangeItemsSort(UTuple<ItemInfo, ItemInfo> _1, UTuple<ItemInfo, ItemInfo> _1)
	{
		GameStaticVar.gamePlayer._0024oMD(m_charId, _1.Item1.ItemId, _1: false, out var _2, out var _3, out var _4);
		GameStaticVar.gamePlayer._0024oMD(m_charId, _1.Item1.ItemId, _1: false, out var _5, out var _6, out _4);
		if (_3 == 0 && _6 == 0)
		{
			return _1.Item2.ItemId.CompareTo(_1.Item2.ItemId);
		}
		if (_2 == _5)
		{
			return _6.CompareTo(_3);
		}
		return _5.CompareTo(_2);
	}
}

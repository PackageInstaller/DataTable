using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_BackPack : UIBase
{
	private static readonly Vector3 _COUNT_VECTOR1 = new Vector3(-507f, 792f);

	private static readonly Vector3 _COUNT_VECTOR2 = new Vector3(-410f, 792f);

	private Ctrl_BackPack _ctrlBackPack;

	private CompItemData _nowCompItemData;

	private PageLabel _nowPage = PageLabel.None;

	[Header("分页")]
	public UIPage_Item _uiPage_item;

	public UIPage_Gift _uiPage_gift;

	public UIPage_Suit _uiPage_suit;

	[Header("快速排序")]
	public GameObject uiObj_orderArrow;

	[Header("动效")]
	public DEffect_Toggle dEffect_Toggle;

	[Header("排序")]
	public UIInst_Sort _uiInst_sort;

	[Header("筛选")]
	public GameObject uiObj_filter;

	[Header("分解")]
	public GameObject uiObj_decompose;

	[Header("数量")]
	public GameObject uiObj_countNode;

	[Header("一键解锁")]
	public GameObject uiObj_oneKeyUnlock;

	public UI2DSprite sprite_oneKeyUnlock;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_BackPack_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_BackPack_LockRefresh>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_BackPack_SuitOneKeyUnlockRefresh>(CallBack_RefreshSuitOneKeyUnlock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
		_ctrlBackPack = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPack>();
		RefreshInit();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BackPack_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BackPack_LockRefresh>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BackPack_SuitOneKeyUnlockRefresh>(CallBack_RefreshSuitOneKeyUnlock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText276", PrefabName);
	}

	public override void LastViewClose()
	{
		base.LastViewClose();
		SwitchPage(_nowPage);
	}

	private void RefreshInit()
	{
		_uiPage_item.SetInit();
		_uiPage_suit.SetInit();
		_uiPage_gift.SetInit();
		CB_SwitchPageToItem();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		SwitchPage(_nowPage);
	}

	public void CB_SwitchPageToItem()
	{
		SwitchPage(PageLabel.Item);
	}

	public void CB_SwitchPageToGift()
	{
		SwitchPage(PageLabel.Gift);
	}

	public void CB_SwitchPageToSuit()
	{
		SwitchPage(PageLabel.Suit);
	}

	public void CB_ClickTipUse()
	{
		_ctrlBackPack.DoUse(_nowCompItemData);
	}

	public void CB_Filter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		if (_nowPage == PageLabel.Item)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(_uiPage_item.ItemFilterData);
		}
		else if (_nowPage == PageLabel.Suit)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(_uiPage_suit.SuitFilter);
		}
		else if (_nowPage == PageLabel.Gift)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(_uiPage_gift.GiftFilter);
		}
	}

	public void CB_QuickOrder()
	{
		if (_nowPage == PageLabel.Item)
		{
			_uiPage_item.ChangeQuality();
		}
		else if (_nowPage == PageLabel.Suit)
		{
			_uiPage_suit.ChangeQuality();
		}
		else if (_nowPage == PageLabel.Gift)
		{
			_uiPage_gift.ChangeQuality();
		}
	}

	public void CB_ClickDecompose()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PackageSuitDecompose });
	}

	public void CB_ClickCompose()
	{
		CommonUI.ShowSynthetic(CombineType.Suit);
	}

	public void CB_ClickOneKeyUnlock()
	{
		if (_nowPage == PageLabel.Suit)
		{
			_uiPage_suit.UnlockAllSuit();
		}
	}

	private void CallBack_RefreshSortData(SortType type, SortOrder order)
	{
		uiObj_orderArrow.transform.localEulerAngles = ((order == SortOrder.Descend) ? new Vector3(0f, 0f, 0f) : new Vector3(0f, 0f, 180f));
		if (_nowPage == PageLabel.Item)
		{
			_uiPage_item.RP_SetOrder(order == SortOrder.Ascend);
		}
		else if (_nowPage == PageLabel.Suit)
		{
			_uiPage_suit.RP_SetOrder(type, order);
		}
		else if (_nowPage == PageLabel.Gift)
		{
			_uiPage_gift.RP_SetOrder(type, order);
		}
	}

	private void CallBack_RefreshLock()
	{
		if (_nowPage == PageLabel.Suit)
		{
			_uiPage_suit.DListBackPackSuit.RefreshLock();
			_uiPage_suit.RefreshOneKeyBtn();
		}
		else if (_nowPage == PageLabel.Gift)
		{
			_uiPage_gift._dListBackPackItem.RefreshLock();
		}
	}

	private void CallBack_SwitchPage(int page)
	{
		SwitchPage((PageLabel)page);
	}

	private void CallBack_RefreshSuitData(long itemId)
	{
		_uiPage_suit.RefreshSuitData(itemId);
	}

	private void CallBack_RefreshSuitOneKeyUnlock(bool isUnlock)
	{
		if (!isUnlock)
		{
			GLMisc.SetUI2DSprite_Common(sprite_oneKeyUnlock, "icon_locking2");
		}
		else
		{
			GLMisc.SetUI2DSprite_Common(sprite_oneKeyUnlock, "icon_unlocking");
		}
	}

	private void SwitchPage(PageLabel pageLabel)
	{
		_nowPage = pageLabel;
		_ctrlBackPack.ResetModel();
		SetSortUI(pageLabel);
		GLMisc.SetActive(_uiPage_gift, pageLabel == PageLabel.Gift);
		GLMisc.SetActive(_uiPage_item, pageLabel == PageLabel.Item);
		GLMisc.SetActive(_uiPage_suit, pageLabel == PageLabel.Suit);
		bool flag = false;
		int num = 0;
		switch (pageLabel)
		{
		case PageLabel.Item:
			_uiPage_item.RefreshInit();
			flag = _uiPage_item.NowOrder;
			num = _uiPage_item.GetItemsNum();
			break;
		case PageLabel.Gift:
			_uiPage_gift.RefreshInit();
			flag = _uiPage_gift.NowOrder;
			num = _uiPage_gift.GetItemsNum();
			break;
		case PageLabel.Suit:
			_uiPage_suit.RefreshInit();
			flag = _uiPage_suit.NowOrder;
			num = _uiPage_suit.GetItemsNum();
			break;
		}
		ShowTopComponent(pageLabel, num == 0);
		uiObj_orderArrow.transform.localEulerAngles = (flag ? new Vector3(0f, 0f, 0f) : new Vector3(0f, 0f, 180f));
		dEffect_Toggle.SwitchTo((int)pageLabel);
	}

	private void ShowTopComponent(PageLabel pageLabel, bool isEmpty)
	{
		switch (pageLabel)
		{
		case PageLabel.Item:
			GLMisc.SetActive(uiObj_decompose, in_enable: false);
			GLMisc.SetActive(uiObj_countNode, in_enable: false);
			GLMisc.SetActive(uiObj_filter, in_enable: false);
			GLMisc.SetActive(uiObj_oneKeyUnlock, in_enable: false);
			break;
		case PageLabel.Suit:
			GLMisc.SetActive(uiObj_decompose, !isEmpty);
			GLMisc.SetActive(uiObj_countNode, !isEmpty);
			GLMisc.SetActive(uiObj_filter, !isEmpty);
			GLMisc.SetActive(uiObj_oneKeyUnlock, in_enable: true);
			uiObj_countNode.transform.localPosition = (isEmpty ? _COUNT_VECTOR1 : _COUNT_VECTOR2);
			break;
		case PageLabel.Gift:
			GLMisc.SetActive(uiObj_decompose, in_enable: false);
			GLMisc.SetActive(uiObj_countNode, !isEmpty);
			GLMisc.SetActive(uiObj_filter, !isEmpty);
			GLMisc.SetActive(uiObj_oneKeyUnlock, in_enable: false);
			uiObj_countNode.transform.localPosition = _COUNT_VECTOR1;
			break;
		}
	}

	private void SetSortUI(PageLabel pageLabel)
	{
		List<SortType> list = new List<SortType>();
		SortOrder order = SortOrder.Descend;
		int initSortTypeIndex = 0;
		switch (pageLabel)
		{
		case PageLabel.Item:
			list = new List<SortType> { SortType.Star };
			order = ((!_uiPage_item.NowOrder) ? SortOrder.Ascend : SortOrder.Descend);
			break;
		case PageLabel.Gift:
			list = new List<SortType>
			{
				SortType.Star,
				SortType.Level,
				SortType.Awake
			};
			order = _uiPage_gift.Order;
			initSortTypeIndex = Math.Max(0, list.IndexOf(_uiPage_gift.SortType));
			break;
		case PageLabel.Suit:
			list = new List<SortType>
			{
				SortType.Star,
				SortType.Level,
				SortType.Seat
			};
			order = _uiPage_suit.Order;
			initSortTypeIndex = Math.Max(0, list.IndexOf(_uiPage_suit.SortType));
			break;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(GLMisc.GetSortTypeText(list.get_Item(i)));
		}
		_uiInst_sort.Init(list, list2, CallBack_RefreshSortData, order, initSortTypeIndex);
	}
}

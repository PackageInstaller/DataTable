using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Mall : UIBase
{
	private static readonly string _RECOMMOND_PAGE = "RecommondPage";

	private static readonly byte _MAX_COIN_NUM = 3;

	[Header("分页")]
	public UIPage_MallRecommend page_Recommend;

	public UIPage_MallGiftPack page_GiftPack;

	public UIPage_MallRecharge page_Recharge;

	[Header("顶部通用节点")]
	public GameObject uiObj_topCommonNode;

	public GameObject uiObj_topCommonNode_GiftPack;

	public GameObject uiObj_topCommonNode_Recharge;

	[Header("顶部货币")]
	public UIGrid grid_topMoney;

	public GameObject[] arrObj_topCoin = new GameObject[_MAX_COIN_NUM];

	public UINode_Coin[] uiNode_coins = new UINode_Coin[_MAX_COIN_NUM];

	[Header("底部选择按钮")]
	public DEffect_Toggle toggle_bottom;

	private Ctrl_Mall _ctrlMall;

	private int _prePageIndex;

	private List<CSV_shopType> _currShopTypeList = new List<CSV_shopType>();

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_InitRecommondPage>(CallBack_InitRecommondPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshRecommondPage>(CallBack_RefreshRecommondPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_SwitchBottomPage>(CallBack_SwitchBottomPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshGiftPackPage>(CallBack_RefreshGiftPackPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_SwitchGiftPackPage>(CallBack_SwitchGiftPackPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshGiftPackList>(CallBack_RefreshGiftPackList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshRechargePage>(CallBack_RefreshRechargePage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshTotalRechargeRedPoint>(CallBack_RefreshRedPoint);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall_RefreshNewItemRedPoint>(CallBack_RefreshNewItemRedPoint);
		_ctrlMall = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Mall>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_InitRecommondPage>(CallBack_InitRecommondPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshRecommondPage>(CallBack_RefreshRecommondPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_SwitchBottomPage>(CallBack_SwitchBottomPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshGiftPackPage>(CallBack_RefreshGiftPackPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_SwitchGiftPackPage>(CallBack_SwitchGiftPackPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshGiftPackList>(CallBack_RefreshGiftPackList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshRechargePage>(CallBack_RefreshRechargePage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshTotalRechargeRedPoint>(CallBack_RefreshRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall_RefreshNewItemRedPoint>(CallBack_RefreshNewItemRedPoint);
		GameTimer.Clear(PayManager.NAME_PAY_TIMER, ignoreAction: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlMall.RP_RequestMallData();
		RefreshTopMoney();
		RefreshBottomRedPoint();
		RefreshTotalRechargeRedPoint();
	}

	private void CallBack_InitRecommondPage()
	{
		page_Recommend.ShowPage(isShow: true);
		page_GiftPack.ShowPage(isShow: false);
		page_Recharge.ShowPage(isShow: false);
		GLMisc.SetActive(uiObj_topCommonNode, in_enable: false);
	}

	private void CallBack_RefreshRecommondPage()
	{
		page_Recommend.RefreshPage();
	}

	private void CallBack_RefreshGiftPackPage(List<CSV_shopType> shopTypes)
	{
		page_Recommend.ShowPage(isShow: false);
		page_GiftPack.ShowPage(isShow: true);
		page_Recharge.ShowPage(isShow: false);
		page_GiftPack.RefreshPage(shopTypes, _ctrlMall);
		page_GiftPack.RefreshTopRedPoint();
		PlayAnim("UI_Mall_Top_Open", 4);
		GLMisc.SetActive(uiObj_topCommonNode, in_enable: true);
		GLMisc.SetActive(uiObj_topCommonNode_GiftPack, in_enable: true);
		GLMisc.SetActive(uiObj_topCommonNode_Recharge, in_enable: false);
	}

	private void CallBack_SwitchBottomPage(int page)
	{
		toggle_bottom.SwitchTo(page, null, noSlideAnim: true);
	}

	private void CallBack_SwitchGiftPackPage(int page)
	{
		page_GiftPack.SwitchPage(page);
	}

	private void CallBack_RefreshGiftPackList(int shopId, List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount)
	{
		page_GiftPack.RefreshPanel(shopId, listItem, dictBoughtCount);
		page_GiftPack.RefreshTopRedPoint();
		RefreshBottomRedPoint();
	}

	private void CallBack_RefreshRechargePage(List<CSV_shopPay> rechargeList, List<int> firstPayList)
	{
		page_Recommend.ShowPage(isShow: false);
		page_GiftPack.ShowPage(isShow: false);
		page_Recharge.ShowPage(isShow: true);
		page_Recharge.RefreshPage(rechargeList, firstPayList);
		page_Recharge.RefreshRedPoint();
		RefreshTotalRechargeRedPoint();
		PlayAnim("UI_Mall_Top_Open", 4);
		GLMisc.SetActive(uiObj_topCommonNode, in_enable: true);
		GLMisc.SetActive(uiObj_topCommonNode_GiftPack, in_enable: false);
		GLMisc.SetActive(uiObj_topCommonNode_Recharge, in_enable: true);
	}

	private void RefreshTopMoney()
	{
		List<int> mallTopMoney = _ctrlMall.GetMallTopMoney();
		if (mallTopMoney.Count == 0)
		{
			GLMisc.SetActive(arrObj_topCoin, in_enable: false);
			return;
		}
		for (int i = 0; i < _MAX_COIN_NUM; i++)
		{
			GLMisc.SetActive(arrObj_topCoin[i], i < mallTopMoney.Count);
			if (i < mallTopMoney.Count)
			{
				uiNode_coins[i].RefreshCoin(mallTopMoney.get_Item(i));
			}
		}
		grid_topMoney.Reposition();
	}

	private void RefreshTitle()
	{
		CSV_shopType cSV_shopType = _currShopTypeList.get_Item(_prePageIndex);
		if (cSV_shopType != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(GLMisc.StringText(cSV_shopType.title), PrefabName);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_Title });
		}
	}

	public void CB_ClickRecommendBtn()
	{
		if (toggle_bottom.Index != 0)
		{
			toggle_bottom.SwitchTo(0, () =>
			{
				_ctrlMall.RP_SwitchPage(0);
			});
		}
	}

	public void CB_ClickGiftPackBtn()
	{
		if (toggle_bottom.Index != 1)
		{
			toggle_bottom.SwitchTo(1, () =>
			{
				_ctrlMall.RP_SwitchPage(1);
			});
		}
	}

	public void CB_ClickRechargeBtn()
	{
		if (toggle_bottom.Index != 2)
		{
			toggle_bottom.SwitchTo(2, () =>
			{
				_ctrlMall.RP_SwitchPage(2);
			});
		}
	}

	private void CallBack_RefreshNewItemRedPoint()
	{
		page_GiftPack.RefreshTopRedPoint();
		RefreshBottomRedPoint();
	}

	private void CallBack_RefreshRedPoint()
	{
		RefreshTotalRechargeRedPoint();
		page_Recharge.RefreshRedPoint();
	}

	public void RefreshBottomRedPoint()
	{
		bool show = Singleton<RedManager>.Get().CheckHasFreeShopMallItemCanBuy() || Singleton<RedManager>.Get().CheckHasNewMallItem();
		toggle_bottom.SetRedPoint(1, show, 140, 68);
	}

	public void RefreshTotalRechargeRedPoint()
	{
		bool show = Singleton<RedManager>.Get().CheckHasTotalRechargeRed();
		toggle_bottom.SetRedPoint(2, show, 110, 68);
	}
}

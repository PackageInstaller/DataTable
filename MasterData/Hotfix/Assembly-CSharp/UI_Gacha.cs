using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_Gacha : MonoBehaviour
{
	private static readonly int POOL_ITEM_LENGTH = 395;

	[Header("界面类型")]
	public Transform trans_panelList;

	[Header("顶部货币信息")]
	public Component_Coin coin_cost;

	public GameObject uiObj_optionalBtn;

	public Transform trans_optionalRed;

	public UILabel label_optionalProgress;

	public Transform trans_anim_optional;

	[Header("抽卡按钮")]
	public Transform trans_gachaOnceBtn;

	public UI2DSprite uiSprite_gachaOnceIcon;

	public UILabel uiLabel_gachaOnceNum;

	public Transform trans_gachaTenBtn;

	public UI2DSprite uiSprite_gachaTenIcon;

	public UILabel uiLabel_gachaTenNum;

	public Transform trans_free;

	public Transform trans_discount;

	public UILabel label_discount;

	public Transform trans_tenTimesRed;

	[Header("卡池列表")]
	public UIScrollView scrollView;

	public UIGrid gird_pool;

	public Transform trans_poolItem;

	private List<UIComponent_GachaPoolItem> poolItemList = new List<UIComponent_GachaPoolItem>();

	[Header("角色试玩列表")]
	public int[] arrBuddyPlay = new int[6];

	[Header("每日限购")]
	public UILabel uiLabel_limit;

	public GameObject uiObj_limit;

	private Ctrl_Gacha _ctrlGacha;

	private List<GameData_GachaDetail> _gachaDetails;

	private int _nowIndex = -1;

	private GameData_GachaDetail _nowGachaDetail;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RefreshGachaPool>(CallBack_RefreshGachaPool);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_RefreshOptionalBtn>(CallBack_RefreshGachaOptionalBtn);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Gacha>(Callback_RefreshGachaTenTimesRed);
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
	}

	public void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RefreshGachaPool>(CallBack_RefreshGachaPool);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_RefreshOptionalBtn>(CallBack_RefreshGachaOptionalBtn);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Gacha>(Callback_RefreshGachaTenTimesRed);
	}

	public void RequestData()
	{
		_nowIndex = -1;
		_ctrlGacha.InitData();
	}

	private void CallBack_InitData(List<GameData_GachaDetail> gachaDetails, List<ProtoData_Gacha__getPool> poolDatas)
	{
		if (gachaDetails == null)
		{
			return;
		}
		_gachaDetails = gachaDetails;
		GLMisc.HideAllChild(gird_pool.transform);
		for (int i = 0; i < gachaDetails.Count; i++)
		{
			if (i >= poolItemList.Count)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(gird_pool.transform, i.ToString(), trans_poolItem);
				poolItemList.Add(childWithClone.GetComponent<UIComponent_GachaPoolItem>());
			}
			UIComponent_GachaPoolItem uIComponent_GachaPoolItem = poolItemList.get_Item(i);
			if (!(uIComponent_GachaPoolItem == null))
			{
				GLMisc.SetActive(uIComponent_GachaPoolItem, in_enable: true);
				int pageIndex = i;
				uIComponent_GachaPoolItem.RefreshData(gachaDetails.get_Item(i), GetPoolInfo(poolDatas, gachaDetails.get_Item(i).detailId), () =>
				{
					ClickGachaPoolItem(pageIndex);
				});
				uIComponent_GachaPoolItem.RefreshSelect(isSelect: false);
			}
		}
		gird_pool.Reposition();
		RefreshGachaPoolItemBtnRed();
	}

	private void ClickGachaPoolItem(int pageIndex)
	{
		int num = -POOL_ITEM_LENGTH * pageIndex;
		SpringPanel.Begin(scrollView.gameObject, new Vector3(num, 0f, 0f), 8f);
		for (int i = 0; i < poolItemList.Count; i++)
		{
			GameData_GachaDetail gameData_GachaDetail = _gachaDetails.get_Item(pageIndex);
			if (pageIndex == i)
			{
				poolItemList.get_Item(i).RefreshSelect(isSelect: true);
				RemoveRedPoint(gameData_GachaDetail.detailId);
				RefreshGachaPoolItemBtnRed();
			}
			else
			{
				poolItemList.get_Item(i).RefreshSelect(Singleton<RedManager>.Get().CheckGachaPoolRed(gameData_GachaDetail.detailId));
			}
		}
		if (_nowIndex != pageIndex)
		{
			_nowIndex = pageIndex;
			_ctrlGacha.RP_SelectGachaPool(pageIndex);
		}
	}

	public void CallBack_UpdateSelect()
	{
		float x = scrollView.panel.clipOffset.x;
		for (int i = 0; i < poolItemList.Count; i++)
		{
			_ = POOL_ITEM_LENGTH;
			float num = Mathf.Clamp(Mathf.Abs(x - (float)(POOL_ITEM_LENGTH * i)), 0f, POOL_ITEM_LENGTH);
			float rate = Mathf.Lerp(1f, 0.8f, num / (float)POOL_ITEM_LENGTH);
			poolItemList.get_Item(i).RefreshSize(rate);
		}
		int num2 = CalculatePageIndex();
		if (num2 != _nowIndex)
		{
			_nowIndex = num2;
			_ctrlGacha.RP_SelectGachaPool(num2);
		}
	}

	public void CallBack_SweepLeftPage()
	{
		int num = _nowIndex - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= _gachaDetails.Count)
		{
			num = _gachaDetails.Count - 1;
		}
		ClickGachaPoolItem(num);
	}

	public void CallBack_SweepRightPage()
	{
		int num = _nowIndex + 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= _gachaDetails.Count)
		{
			num = _gachaDetails.Count - 1;
		}
		ClickGachaPoolItem(num);
	}

	public void CallBack_DragFinished()
	{
		ClickGachaPoolItem(CalculatePageIndex());
	}

	private int CalculatePageIndex()
	{
		if (_gachaDetails == null || scrollView == null)
		{
			return 0;
		}
		int num = (int)Math.Floor((scrollView.transform.localPosition.x - (float)(POOL_ITEM_LENGTH / 2)) / (float)(-POOL_ITEM_LENGTH));
		if (num < 0)
		{
			num = 0;
		}
		if (num >= _gachaDetails.Count)
		{
			num = _gachaDetails.Count - 1;
		}
		return num;
	}

	private void CallBack_SwitchPage(int nowIndex)
	{
		_nowIndex = -1;
		ClickGachaPoolItem(nowIndex);
	}

	private void CallBack_RefreshGachaPool(GameData_GachaDetail datailsData, ProtoData_Gacha__getPool poolInfo)
	{
		_nowGachaDetail = datailsData;
		if (_nowGachaDetail != null)
		{
			SetGachaBtnInfo(datailsData.detailId);
			GLMisc.HideAllChild(trans_panelList);
			GLMisc.SetActive(trans_panelList, datailsData.PanelType.ToString(), in_enable: true);
			SetGachaTenBtn(datailsData, poolInfo);
			PlayPanelAnim(datailsData.PanelType);
			SetGachaBtnPos(datailsData);
			RefreshDailyLimitLabel(datailsData.detailId);
		}
	}

	private void RefreshDailyLimitLabel(int gachaPoolId)
	{
		if (!(uiLabel_limit == null))
		{
			if (!GachaDailyLimit.HasDailyLimit(gachaPoolId))
			{
				GLMisc.SetActive(uiObj_limit, in_enable: false);
				return;
			}
			GLMisc.SetActive(uiObj_limit, in_enable: true);
			GLMisc.SetText(uiLabel_limit, GachaDailyLimit.GetDailyUsedCount(gachaPoolId) + "/" + GachaDailyLimit.GetDailyMaxCount(gachaPoolId));
		}
	}

	private void SetGachaBtnPos(GameData_GachaDetail datailsData)
	{
		if (datailsData == null)
		{
			return;
		}
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(datailsData.detailId);
		if (data == null)
		{
			return;
		}
		DateTime dateTime = Misc.TimeStringDataTime(data.startDate);
		if (Misc.GetServerTime_dt() < dateTime)
		{
			GLMisc.SetActive(trans_gachaOnceBtn, in_enable: false);
			GLMisc.SetActive(trans_gachaTenBtn, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_gachaTenBtn, in_enable: true);
		if (datailsData.flag == 1)
		{
			GLMisc.SetActive(trans_gachaOnceBtn, in_enable: false);
			trans_gachaTenBtn.localPosition = new Vector3(0f, -623f, 0f);
		}
		else
		{
			GLMisc.SetActive(trans_gachaOnceBtn, in_enable: true);
			trans_gachaTenBtn.localPosition = new Vector3(199f, -623f, 0f);
		}
	}

	private void SetGachaBtnInfo(int gachaPoolId)
	{
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(gachaPoolId);
		if (data != null)
		{
			int gachaCoinId = data.gachaCoinId;
			if (Singleton<DataHub>.Get().GetData<GameData_Item>(gachaCoinId) != null)
			{
				coin_cost.ItemId = gachaCoinId;
				coin_cost.Init();
				UI2DSprite uI2DSprite = uiSprite_gachaTenIcon;
				Sprite sprite2D = (uiSprite_gachaOnceIcon.sprite2D = coin_cost.sprite_icon.sprite2D);
				uI2DSprite.sprite2D = sprite2D;
			}
		}
	}

	private void SetGachaTenBtn(GameData_GachaDetail datailsData, ProtoData_Gacha__getPool poolInfo)
	{
		GLMisc.SetActive(trans_free, in_enable: false);
		GLMisc.SetActive(trans_discount, in_enable: false);
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(datailsData.detailId);
		int num = poolInfo?.discount ?? 0;
		if (GLMisc.CheckInDateTime(data.discountStartDate, data.discountEndDate) && num < data.discountCount)
		{
			VecInt2 vecInt = GLMisc.ParseVec2FromStr_noCache(data.discountCost);
			if (vecInt.y == 0)
			{
				GLMisc.SetActive(trans_free, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(trans_discount, in_enable: true);
				VecInt2 vecInt2 = GLMisc.ParseVec2FromStr_noCache(data.lotteryItemCost);
				int num2 = (vecInt2.y * 10 - vecInt.y) / vecInt2.y * 10;
				GLMisc.SetText(label_discount, "-" + num2.ToString("f2") + "%");
				GLMisc.SetText(uiLabel_gachaTenNum, "X " + vecInt.y);
			}
		}
		else
		{
			VecInt2 vecInt3 = GLMisc.ParseVec2FromStr_noCache(data.lotteryItemCost);
			GLMisc.SetText(uiLabel_gachaTenNum, "X " + vecInt3.y * 10);
		}
		RefreshTenTimeBtnRed();
	}

	private void Callback_RefreshGachaTenTimesRed()
	{
		RefreshTenTimeBtnRed();
		RefreshGachaPoolItemBtnRed();
	}

	private void RefreshTenTimeBtnRed()
	{
		if (_nowGachaDetail != null)
		{
			bool active = Singleton<RedManager>.Get().CheckGachaTenTimesRed(_nowGachaDetail.detailId);
			GLMisc.SetRedPoint(trans_tenTimesRed, active);
		}
	}

	private void RefreshGachaPoolItemBtnRed()
	{
		for (int i = 0; i < poolItemList.Count; i++)
		{
			if (!(poolItemList.get_Item(i) == null) && poolItemList.get_Item(i).GachaDetailData != null)
			{
				int detailId = poolItemList.get_Item(i).GachaDetailData.detailId;
				bool isRed = Singleton<RedManager>.Get().CheckGachaTenTimesRed(detailId) || Singleton<RedManager>.Get().CheckGachaPoolIsNewOpen(detailId) || Singleton<RedManager>.Get().CheckGachaPoolRed(detailId);
				poolItemList.get_Item(i).RefreshRedPoint(isRed);
			}
		}
	}

	private void CallBack_RefreshGachaOptionalBtn(bool isShow, bool isShowRed, string progress)
	{
		RefreshGachaPoolItemBtnRed();
		if (isShow)
		{
			GameTimer.ClearOnce("PlayOptionalBtnAnim", ignoreAction: true);
			GameTimer.CreateOnce("PlayOptionalBtnAnim", 0.5f, null, () =>
			{
				GLMisc.SetActive(uiObj_optionalBtn, in_enable: true);
				GLMisc.PlayAnimations(trans_anim_optional, new List<string> { "UI_Gacha_anchorMC_Open", "UI_Gacha_anchorMC_Loop" });
			});
		}
		else
		{
			GLMisc.SetActive(uiObj_optionalBtn, in_enable: false);
			GameTimer.ClearOnce("PlayOptionalBtnAnim", ignoreAction: true);
		}
		GLMisc.SetText(label_optionalProgress, progress);
		GLMisc.SetRedPoint(trans_optionalRed, isShowRed, 104, 128);
	}

	private void RemoveRedPoint(int poolId)
	{
		if (Singleton<RedManager>.Get().CheckGachaPoolIsNewOpen(poolId))
		{
			Singleton<RedManager>.Get().RemoveNewOpenGachaPool(poolId);
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Gacha>()?.Invoke();
		}
	}

	public void CB_GachaOnce()
	{
		_ctrlGacha.GachaCard(1);
	}

	public void CB_GachaTen()
	{
		_ctrlGacha.GachaCard(10);
	}

	public void CB_ClickShop()
	{
		HelperGotoUI.Go(3 + ";1;2");
	}

	public void CB_ClickHistory()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaHistory });
	}

	public void CB_GotoGachaDetail()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaDetail });
		_ctrlGacha.InitGachaDetail();
	}

	public void CB_ClickOptional()
	{
		_ctrlGacha.RP_CharacterOptional();
	}

	public void CB_ClickDetailBtn1()
	{
		ShowGachaDetailInfo(0);
	}

	public void CB_ClickDetailBtn2()
	{
		ShowGachaDetailInfo(1);
	}

	public void CB_ClickDetailBtn3()
	{
		ShowGachaDetailInfo(2);
	}

	public void CB_ClickDetailBtn4()
	{
		ShowGachaDetailInfo(3);
	}

	public void CB_ClickDetailBtn5()
	{
		ShowGachaDetailInfo(4);
	}

	public void CB_ClickDetailBtn6()
	{
		ShowGachaDetailInfo(5);
	}

	public void CB_ClickDetailBtn7()
	{
		ShowGachaDetailInfo(6);
	}

	public void CB_ClickDetailBtn8()
	{
		ShowGachaDetailInfo(7);
	}

	public void CB_GotoBuddPlay1()
	{
		GotoPlayBuddy(arrBuddyPlay[0]);
	}

	public void CB_GotoBuddPlay2()
	{
		GotoPlayBuddy(arrBuddyPlay[1]);
	}

	public void CB_GotoBuddPlay3()
	{
		GotoPlayBuddy(arrBuddyPlay[2]);
	}

	public void CB_GotoBuddPlay4()
	{
		GotoPlayBuddy(arrBuddyPlay[3]);
	}

	public void CB_GotoBuddPlay5()
	{
		GotoPlayBuddy(arrBuddyPlay[4]);
	}

	public void CB_GotoBuddPlay6()
	{
		GotoPlayBuddy(arrBuddyPlay[5]);
	}

	private void ShowGachaDetailInfo(int index)
	{
		if (_nowGachaDetail == null)
		{
			return;
		}
		string preview = _nowGachaDetail.preview;
		if (preview == "")
		{
			return;
		}
		List<VecInt3> list = GLMisc.ParseMultiVec3FromStr_noCache(preview);
		if (index >= list.Count)
		{
			return;
		}
		int x = list.get_Item(index).x;
		int y = list.get_Item(index).y;
		if (x == 1)
		{
			CommonUI.ShowCatalogCharacterView(y);
			return;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(y);
		if (data != null)
		{
			CommonUI.ShowCommonItemTips(data);
		}
	}

	private void GotoPlayBuddy(int buddyId)
	{
		_ctrlGacha.RP_GotoPlayBuddy(buddyId);
	}

	private ProtoData_Gacha__getPool GetPoolInfo(List<ProtoData_Gacha__getPool> pools, int id)
	{
		if (pools != null)
		{
			for (int i = 0; i < pools.Count; i++)
			{
				if (pools.get_Item(i).id == id)
				{
					return pools.get_Item(i);
				}
			}
		}
		return null;
	}

	private void PlayPanelAnim(int panelTypdId)
	{
		Transform child = GLMisc.GetChild(trans_panelList, panelTypdId.ToString());
		GLMisc.StopAnimation(child, "UI_Gacha_Panel_" + panelTypdId);
		GLMisc.PlayAnimation(child, "UI_Gacha_Panel_" + panelTypdId);
		GLMisc.PlayAnimationCrossFade(child, "UI_Gacha_Panel_Loop_" + panelTypdId);
	}

	public void PlayLoopAnim()
	{
		if (_nowGachaDetail != null)
		{
			int panelType = _nowGachaDetail.PanelType;
			GLMisc.PlayAnimation(GLMisc.GetChild(trans_panelList, panelType.ToString()), "UI_Gacha_Panel_Loop_" + panelType);
		}
	}
}

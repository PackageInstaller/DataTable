using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SuitStorage : UIBase
{
	private static readonly Vector3 SUIT_SELECT_OFFSET = new Vector3(-550f, 0f, 0f);

	private static readonly Vector3 SUIT_SELECT_UNOFFSET = Vector3.zero;

	[Header("魂迹弹窗")]
	public UICtrl_PopSuit uiCtrl_popWear;

	public UICtrl_PopSuit uiCtrl_popSelect;

	public UIWidget uiWidget_popWear;

	public UIWidget uiWidget_popSelect;

	[Header("魂迹列表")]
	public UIWidget uiWidget_suitList;

	public DList_Suit dList_suit;

	[Header("位置按钮")]
	public UI2DSprite[] arrSprite_seat = new UI2DSprite[GlobalConfig.SUIT_SEAT_MAX];

	public UIInst_Sort uIInst_Sort;

	private bool _isWear;

	private bool _isSelect;

	private Ctrl_SuitStorage _ctrl_suitStorage;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSuitSorter>(CallBack_RefreshSuitSorter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateSeat>(CallBack_RefreshSuitSeat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_EnableOperate>(CallBack_EnableOperate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateWearData>(CallBack_RefreshWearData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSelectData>(CallBack_RefreshSelectData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdatePromoteData>(CallBack_RefreshPromoteData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_OffsetSelectData>(CallBack_OffsetSelectPop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSuitList>(CallBack_RefreshSuitList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSuitListSelect>(CallBack_RefreshSuitListSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateWearPopLock>(CallBack_RefreshWearPopLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSelectPopLock>(CallBack_RefreshSelectPopLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateWearPopDiscard>(CallBack_RefreshWearPopDiscard);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_UpdateSelectPopDiscard>(CallBack_RefreshSelectPopDiscard);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_EnableSlot>(CallBack_EnableSlot);
		_ctrl_suitStorage = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SuitStorage>();
		InitPages();
		dList_suit.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_suitStorage.RP_RequestData();
	}

	public override void OpenAnimStart()
	{
		base.OpenAnimStart();
		if (_isWear)
		{
			TweenAlpha.Begin(uiWidget_popWear.gameObject, 0.33f, 1f);
		}
		if (_isSelect)
		{
			TweenAlpha.Begin(uiWidget_popSelect.gameObject, 0.33f, 1f);
		}
	}

	public override void CloseAnimStart()
	{
		base.CloseAnimStart();
		if (_isWear)
		{
			TweenAlpha.Begin(uiWidget_popWear.gameObject, 0.33f, 0f);
		}
		if (_isSelect)
		{
			TweenAlpha.Begin(uiWidget_popSelect.gameObject, 0.33f, 0f);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSuitSorter>(CallBack_RefreshSuitSorter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateSeat>(CallBack_RefreshSuitSeat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_EnableOperate>(CallBack_EnableOperate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateWearData>(CallBack_RefreshWearData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSelectData>(CallBack_RefreshSelectData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdatePromoteData>(CallBack_RefreshPromoteData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_OffsetSelectData>(CallBack_OffsetSelectPop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSuitList>(CallBack_RefreshSuitList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSuitListSelect>(CallBack_RefreshSuitListSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateWearPopLock>(CallBack_RefreshWearPopLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSelectPopLock>(CallBack_RefreshSelectPopLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateWearPopDiscard>(CallBack_RefreshWearPopDiscard);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_UpdateSelectPopDiscard>(CallBack_RefreshSelectPopDiscard);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_EnableSlot>(CallBack_EnableSlot);
	}

	public void CB_SwitchPreBuddy()
	{
		_ctrl_suitStorage.RP_SwitchPreBuddy();
	}

	public void CB_SwitchNextBuddy()
	{
		_ctrl_suitStorage.RP_SwitchNextBuddy();
	}

	public void CB_SwitchSuitPage()
	{
		_ctrl_suitStorage.RP_SwitchSuitPage();
	}

	public void CB_SwitchGroupPage()
	{
		_ctrl_suitStorage.RP_SwitchGroupPage();
	}

	public void CB_SetFilter()
	{
		_ctrl_suitStorage.RP_SetFilter();
	}

	public void CB_SelectAll()
	{
		_ctrl_suitStorage.RP_SelectSeat(0);
	}

	public void CB_SelectSeat1()
	{
		_ctrl_suitStorage.RP_SelectSeat(1);
	}

	public void CB_SelectSeat2()
	{
		_ctrl_suitStorage.RP_SelectSeat(2);
	}

	public void CB_SelectSeat3()
	{
		_ctrl_suitStorage.RP_SelectSeat(3);
	}

	public void CB_SelectSeat4()
	{
		_ctrl_suitStorage.RP_SelectSeat(4);
	}

	public void CB_SelectSeat5()
	{
		_ctrl_suitStorage.RP_SelectSeat(5);
	}

	public void CB_SelectSeat6()
	{
		_ctrl_suitStorage.RP_SelectSeat(6);
	}

	public void CB_MergeWear()
	{
		_ctrl_suitStorage.RP_MergeWearSuit();
	}

	public void CB_DecomposeWear()
	{
		_ctrl_suitStorage.RP_DecomposeWearSuit();
	}

	public void CB_LockWear()
	{
		_ctrl_suitStorage.RP_LockWearSuit();
	}

	public void CB_DiscardWear()
	{
		_ctrl_suitStorage.RP_DiscardWearSuit();
	}

	public void CB_UpgradeWear()
	{
		_ctrl_suitStorage.RP_UpgradeWear();
	}

	public void CB_MergeSelect()
	{
		_ctrl_suitStorage.RP_MergeSelectSuit();
	}

	public void CB_DecomposeSelect()
	{
		_ctrl_suitStorage.RP_DecomposeSelectSuit();
	}

	public void CB_LockSelect()
	{
		_ctrl_suitStorage.RP_LockSelectSuit();
	}

	public void CB_DiscardSelect()
	{
		_ctrl_suitStorage.RP_DiscardSelectSuit();
	}

	public void CB_UpgradeSelect()
	{
		_ctrl_suitStorage.RP_UpgradeSelect();
	}

	public void CB_Wear()
	{
		_ctrl_suitStorage.RP_WearSuit();
	}

	public void CB_TakeOff()
	{
		_ctrl_suitStorage.RP_UnwearSuit();
	}

	public void CB_WearAll()
	{
		_ctrl_suitStorage.RP_WearAllSuit();
	}

	public void CB_UnwearAll()
	{
		_ctrl_suitStorage.RP_UnwearAllSuit();
	}

	public void CB_CloseComparePage()
	{
		_ctrl_suitStorage.RP_CloseComparePage();
	}

	public void CB_ClosePop()
	{
		TweenAlpha.Begin(uiWidget_popWear.gameObject, 0.33f, 0f);
		TweenAlpha.Begin(uiWidget_popSelect.gameObject, 0.33f, 0f);
	}

	public void CB_SetOrder()
	{
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		_ctrl_suitStorage.RP_SetOrder(type, order);
	}

	public void CB_OpenFilter()
	{
		_ctrl_suitStorage.RP_OpenFilter();
	}

	private void CallBack_RefreshSuitSorter(List<SortType> listSort, List<string> listText, SortOrder order, int index)
	{
		uIInst_Sort.Init(listSort, listText, CallBack_SelectSortType, order, index);
	}

	private void CallBack_RefreshSuitSeat(bool[] seats)
	{
		if (seats != null)
		{
			for (int i = 0; i < arrSprite_seat.Length; i++)
			{
				if (i < seats.Length && seats[i])
				{
					arrSprite_seat[i].color = CommonColor.C_FF8560;
				}
				else
				{
					arrSprite_seat[i].color = CommonColor.C_E2E2E2;
				}
			}
		}
		else
		{
			for (int j = 0; j < arrSprite_seat.Length; j++)
			{
				arrSprite_seat[j].color = CommonColor.C_E2E2E2;
			}
		}
	}

	private void CallBack_EnableOperate(bool enabled)
	{
		uiWidget_suitList.alpha = (enabled ? 1 : 0);
	}

	private void CallBack_RefreshWearData(CompSuitData suitData, CompSuitGroupData groupData, bool wear, bool canOperate)
	{
		if (!suitData.Valid())
		{
			TweenAlpha.Begin(uiWidget_popWear.gameObject, 0.33f, 0f);
			_isWear = false;
			return;
		}
		TweenAlpha.Begin(uiWidget_popWear.gameObject, 0.33f, 1f);
		uiCtrl_popWear.RefreshSuit(suitData, own: true, wear, canOperate);
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(suitData.Proto.attr, suitData.Proto.level, suitData.Rarity);
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(suitData.Proto.entrys, suitData.Rarity, suitData.Proto.level, 0);
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(suitData.Proto.entrys_echo, suitData.Rarity, suitData.Proto.level, 0);
		uiCtrl_popWear.RefreshMain(suitMainAttribute);
		uiCtrl_popWear.RefreshExtra(suitExtraAttribute, suitEchoAttribute, suitData.Proto.entrys_echo);
		uiCtrl_popWear.RefreshGroupEffect(groupData);
		_isWear = true;
	}

	private void CallBack_RefreshSelectData(CompSuitData suitData, CompSuitGroupData groupData, bool wear, bool offset)
	{
		if (!suitData.Valid())
		{
			uiWidget_popSelect.alpha = 0f;
			_isSelect = false;
			return;
		}
		if (offset)
		{
			uiWidget_popSelect.gameObject.transform.localPosition = SUIT_SELECT_OFFSET;
		}
		else
		{
			uiWidget_popSelect.gameObject.transform.localPosition = SUIT_SELECT_UNOFFSET;
		}
		TweenAlpha.Begin(uiWidget_popSelect.gameObject, 0.33f, 1f);
		uiCtrl_popSelect.RefreshSuit(suitData, own: false, wear, canOperate: true);
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(suitData.Proto.attr, suitData.Proto.level, suitData.Rarity);
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(suitData.Proto.entrys, suitData.Rarity, suitData.Proto.level, 0);
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(suitData.Proto.entrys_echo, suitData.Rarity, suitData.Proto.level, 0);
		uiCtrl_popSelect.RefreshMain(suitMainAttribute);
		uiCtrl_popSelect.RefreshExtra(suitExtraAttribute, suitEchoAttribute, suitData.Proto.entrys_echo);
		uiCtrl_popSelect.RefreshGroupEffect(groupData);
		_isSelect = true;
	}

	private void CallBack_RefreshPromoteData(CompSuitData suitData, bool wear)
	{
		if (wear)
		{
			uiCtrl_popWear.RefreshPromoteData(suitData);
		}
		else
		{
			uiCtrl_popSelect.RefreshPromoteData(suitData);
		}
	}

	private void CallBack_OffsetSelectPop(bool offset)
	{
		if (offset)
		{
			TweenPosition.Begin(uiWidget_popSelect.gameObject, 0.33f, SUIT_SELECT_OFFSET);
			uiCtrl_popSelect.RefreshBtnText(showWear: true);
		}
		else
		{
			TweenPosition.Begin(uiWidget_popSelect.gameObject, 0.33f, SUIT_SELECT_UNOFFSET);
			uiCtrl_popSelect.RefreshBtnText(showWear: false);
		}
	}

	private void CallBack_RefreshSuitList()
	{
		dList_suit.ResetDList();
	}

	private void CallBack_RefreshSuitListSelect()
	{
		dList_suit.RefreshSelect();
	}

	private void CallBack_RefreshBtnHide(bool hide)
	{
	}

	private void CallBack_RefreshWearPopLock(long itemId, bool isLock)
	{
		uiCtrl_popWear.RefreshLock(isLock);
		dList_suit.RefreshLock(itemId);
	}

	private void CallBack_RefreshWearPopDiscard(long itemId, bool isDiscard)
	{
		uiCtrl_popWear.RefreshDiscard(isDiscard);
		dList_suit.RefreshDiscard(itemId);
	}

	private void CallBack_EnableSlot(bool enabled)
	{
	}

	private void CallBack_RefreshSelectPopLock(long itemId, bool isLock)
	{
		uiCtrl_popSelect.RefreshLock(isLock);
		dList_suit.RefreshLock(itemId);
	}

	private void CallBack_RefreshSelectPopDiscard(long itemId, bool isDiscard)
	{
		uiCtrl_popSelect.RefreshDiscard(isDiscard);
		dList_suit.RefreshDiscard(itemId);
	}

	private void InitPages()
	{
		uiWidget_popWear.alpha = 0f;
		uiWidget_popSelect.alpha = 0f;
	}

	public void CB_Back()
	{
		MonoSingleton<UIPage_EquipSuit>.Get()?.CB_CloseStorage();
	}
}

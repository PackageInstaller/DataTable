using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipSelectedInfo : UIBaseNode
{
	protected class UIB_UIN_HeroEquipSelectedInfo
	{
		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject emptyScroll { get; protected set; }

		public ExButton buttonClose { get; protected set; }

		public GameObject equipTipsCompare { get; protected set; }

		public GameObject equipTipsCurrent { get; protected set; }

		public GameObject equipSortAndFilter { get; protected set; }

		public ExButton buttonCloseBG { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value);
			loopVerticalScrollRect = value;
			__binding.TryGetVariableValue<GameObject>("emptyScroll", out var value2);
			emptyScroll = value2;
			__binding.TryGetVariableValue<ExButton>("buttonClose", out var value3);
			buttonClose = value3;
			__binding.TryGetVariableValue<GameObject>("equipTipsCompare", out var value4);
			equipTipsCompare = value4;
			__binding.TryGetVariableValue<GameObject>("equipTipsCurrent", out var value5);
			equipTipsCurrent = value5;
			__binding.TryGetVariableValue<GameObject>("equipSortAndFilter", out var value6);
			equipSortAndFilter = value6;
			__binding.TryGetVariableValue<ExButton>("buttonCloseBG", out var value7);
			buttonCloseBG = value7;
		}
	}

	private LoopScrollAdapter<UIN_OneItem> equipItems;

	private UIN_CommonEquipTips currTip;

	private UIN_CommonEquipTips compareTip;

	private UIN_EquipSortAndFilter _filter;

	private EquipFilter filter = EquipFilter.Default;

	private EquipSort sort = EquipSort.Default;

	private HeroData heroData;

	private int equipPos = -1;

	private ItemEquipmentData curEquipItem;

	private List<ItemEquipmentData> listEquipData;

	private List<ItemEquipmentData> listCurrEquipData;

	private int selectedEquipIndex = -1;

	private long selectedEquipId = -1L;

	protected UIB_UIN_HeroEquipSelectedInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipSelectedInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		equipItems = InitLoopScroll<UIN_OneItem>(ui.loopVerticalScrollRect, OnEquipItemChanged);
		equipItems.InitSelector(OnEquipItemSelected);
		currTip = InitChildNode<UIN_CommonEquipTips>(ui.equipTipsCurrent);
		compareTip = InitChildNode<UIN_CommonEquipTips>(ui.equipTipsCompare);
		_filter = InitChildNode<UIN_EquipSortAndFilter>(ui.equipSortAndFilter);
		HideUnit();
	}

	protected override void OnShow()
	{
		_filter.SyncSort(sort, filter);
		_filter.Show();
	}

	protected override void OnHide()
	{
		HideUnit();
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.buttonClose.onClick.AddListener(OnClickClose);
		ui.buttonCloseBG.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<EquipSort>(MsgEventType.EquipSort, OnMsgSort);
		uiMsgDispatcher.AddListener<EquipFilter>(MsgEventType.EquipFilter, OnMsgFilter);
		uiMsgDispatcher.AddListener(MsgEventType.ItemChanged, OnItemsChanged);
	}

	private void OnItemsChanged()
	{
		if (isActive && heroData != null)
		{
			ShowWarehouse();
		}
	}

	protected override void OnDispose()
	{
	}

	private void OnClickClose()
	{
		UIN_HeroEquip parentUnit = GetParentUnit();
		Hide();
		parentUnit?.RefreshEquipWhenCloseSelectedPanel();
	}

	private UIN_HeroEquip GetParentUnit()
	{
		return parentNode as UIN_HeroEquip;
	}

	private void OnMsgSort(EquipSort sort)
	{
		if (!(this.sort == sort))
		{
			this.sort.Sync(sort);
			ShowWarehouse(isMsgFitlerOrSort: true);
		}
	}

	private void OnMsgFilter(EquipFilter filter)
	{
		RefreshFilterState(filter);
	}

	private void RefreshFilterState(EquipFilter filter)
	{
		if (!(this.filter == filter))
		{
			this.filter.Sync(filter);
			ShowWarehouse(isMsgFitlerOrSort: true);
		}
	}

	private void HideUnit()
	{
		HideTipPanels();
	}

	private void HideTipPanels()
	{
		compareTip.Hide();
	}

	public void Show(HeroData heroData, int pos, long selectedEquipId)
	{
		Show();
		SetData(heroData, pos, selectedEquipId);
		ShowWarehouse();
	}

	private void ClearData()
	{
		filter = EquipFilter.Default;
		sort = EquipSort.Default;
		heroData = null;
		equipPos = -1;
		curEquipItem = null;
		listEquipData = null;
		listCurrEquipData = null;
		SetListSelectedData(-1L);
	}

	private void SetData(HeroData data, int pos, long selectedEquipId)
	{
		heroData = data;
		equipPos = pos;
		SetListSelectedData(selectedEquipId);
	}

	private void InitDataList()
	{
		if (listEquipData == null)
		{
			listEquipData = new List<ItemEquipmentData>();
		}
		listEquipData.Clear();
		GameDataCenter.PlayerData.item.GetEquipList(listEquipData);
		RefreshEquipColumnItem();
	}

	private void SetListSelectedData(long selectedEquipId, int selectedEquipIndex = -1)
	{
		this.selectedEquipId = selectedEquipId;
		this.selectedEquipIndex = selectedEquipIndex;
	}

	private void RefreshEquipColumnItem()
	{
		curEquipItem = heroData.GetWearEquipItem(equipPos);
	}

	private bool IsHeroCanWearEquips(ItemEquipmentData equipItem)
	{
		return equipItem.cfgData.WearableHeroClass.Contains(heroData.cfgData.HeroClass);
	}

	private void ShowWarehouse(bool isMsgFitlerOrSort = false)
	{
		InitDataList();
		FitlerAndSortDatalist(listEquipData);
		ShowListState(isMsgFitlerOrSort);
	}

	private void FitlerAndSortDatalist(List<ItemEquipmentData> listOrg)
	{
		FitlerDatalist(listOrg);
		SortDataList();
	}

	private void FitlerDatalist(List<ItemEquipmentData> listOrg)
	{
		ClearFitlerDataList();
		listCurrEquipData = Singleton<ItemModule>.Instance.LeachEquipList(listOrg, filter);
	}

	private void ClearFitlerDataList()
	{
		listCurrEquipData?.Clear();
	}

	private void SortDataList()
	{
		Singleton<ItemModule>.Instance.ReorderEquipList(listCurrEquipData, sort, WearSort);
	}

	private int WearSort(ItemData a, ItemData b)
	{
		HeroData currWearer = a.currWearer;
		HeroData currWearer2 = b.currWearer;
		if (currWearer == heroData && currWearer2 != heroData)
		{
			return -1;
		}
		if (currWearer != heroData && currWearer2 == heroData)
		{
			return 1;
		}
		return 0;
	}

	private void ShowListState(bool isNoSelected)
	{
		int count = listCurrEquipData.Count;
		int selectedEquipListIndex = GetSelectedEquipListIndex(listCurrEquipData, isNoSelected);
		if (selectedEquipListIndex < 0)
		{
			SetListSelectedData(-1L);
			currTip.Hide();
			HideTipPanels();
		}
		equipItems.RefillCells(count, selectedEquipListIndex);
		ui.emptyScroll.SetActive(count == 0);
	}

	private int GetSelectedEquipListIndex(List<ItemEquipmentData> list, bool isNoSelected)
	{
		if (isNoSelected)
		{
			return -1;
		}
		long num = selectedEquipId;
		if (num < 0 && heroData.equips.TryGetValue(equipPos, out var value))
		{
			num = value;
		}
		if (num > 0)
		{
			return GetEquipListIndex(list, num);
		}
		return -1;
	}

	private int GetEquipListIndex(List<ItemEquipmentData> list, long equipId)
	{
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			if (list.get_Item(i).id == equipId)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnEquipItemChanged(UIN_OneItem item, int index)
	{
		ItemEquipmentData itemEquipmentData = listCurrEquipData.get_Item(index);
		item.ShowEquip(itemEquipmentData, heroData, equipPos);
		item.SetSelected(selectedEquipId == itemEquipmentData.id);
	}

	private void OnEquipItemSelected(int index, UIN_OneItem item, bool isOn)
	{
		if (isOn)
		{
			SetListSelectedData(-1L);
			currTip.Hide();
			HideTipPanels();
			ItemEquipmentData itemEquipmentData = listCurrEquipData.get_Item(index);
			if (IsSameCidEquip(itemEquipmentData))
			{
				NoticeModule.ShowNoticeNoCall(APIUIHeroInfo.NoticeCid_SameCidEquip);
				return;
			}
			SetListSelectedData(itemEquipmentData.id, index);
			ShowTipCompare(itemEquipmentData);
			ShowTipCurrent(itemEquipmentData);
		}
	}

	private bool IsSameCidEquip(ItemEquipmentData equipItem)
	{
		if (curEquipItem != null && curEquipItem.cid == equipItem.cid)
		{
			return false;
		}
		int wearSameCidEquipPos = heroData.GetWearSameCidEquipPos(equipItem);
		if (wearSameCidEquipPos == -1)
		{
			return false;
		}
		return heroData.GetWearEquipItem(wearSameCidEquipPos) != equipItem;
	}

	private void ShowTipCurrent(ItemEquipmentData equipItem)
	{
		currTip.ShowEquipWear(equipItem, heroData, showDetailInsteadOfStrengthen: false, curEquipItem, OnClickEquipPanelBtn);
	}

	private void OnClickEquipPanelBtn(UIN_CommonEquipTips.EquipTipBtnType btnType, ItemEquipmentData equipItem)
	{
		switch (btnType)
		{
		case UIN_CommonEquipTips.EquipTipBtnType.Strengthen:
			OpenEquipInfo(equipItem);
			break;
		case UIN_CommonEquipTips.EquipTipBtnType.Wear:
			DoWear(equipItem);
			break;
		case UIN_CommonEquipTips.EquipTipBtnType.TakeOff:
			SendWear(0L, equipItem.id).Forget();
			break;
		}
	}

	private void OpenEquipInfo(ItemEquipmentData equipItem)
	{
		UD_EquipInfo uD_EquipInfo = UD_EquipInfo.NewFromPool();
		uD_EquipInfo.Sync(UIEquipInfoTabType.UpLv, equipItem, null);
		OpenUI<UIEquipInfo>(uD_EquipInfo);
	}

	private void DoWear(ItemEquipmentData equipItem)
	{
		HeroData currWearer = equipItem.currWearer;
		long equipId = equipItem.id;
		if (currWearer != null && currWearer != heroData)
		{
			string heroName = Singleton<HeroModule>.Instance.GetHeroName(currWearer);
			string heroName2 = Singleton<HeroModule>.Instance.GetHeroName(heroData);
			NoticeModule.ShowNotice(APIUIHeroInfo.NoticeCid_WearOtherHeroEquip, () =>
			{
				SendWear(equipId, 0L).Forget();
			}, null, null, heroName, equipItem.cfgData.Name, heroName2);
		}
		else
		{
			SendWear(equipId, 0L).Forget();
		}
	}

	private async UniTaskVoid SendWear(long equipId, long oldEquip = 0L)
	{
		if (isActive && heroData != null)
		{
			if (equipId != 0L && (!Singleton<ItemModule>.Instance.TryGetItem(equipId, out var item) || !(item is ItemEquipmentData)))
			{
				ShowWarehouse();
			}
			else if (await Singleton<HeroModule>.Instance.SendWearEquip(heroData.cid, equipId, equipPos) && isActive)
			{
				RefreshAfterResponse(oldEquip, equipId);
			}
		}
	}

	private void RefreshAfterResponse(long oldEquip, long equipId)
	{
		InitDataList();
		FitlerAndSortDatalist(listEquipData);
		bool flag = equipId > 0;
		if (equipId == 0L)
		{
			equipId = oldEquip;
		}
		int equipListIndex = GetEquipListIndex(listCurrEquipData, equipId);
		if (equipListIndex < 0)
		{
			flag = false;
			SetListSelectedData(-1L);
			currTip.Hide();
		}
		equipItems.RefillCellsToIndex(listCurrEquipData.Count, equipListIndex);
		ui.emptyScroll.SetActive(listCurrEquipData.Count == 0);
		UIN_HeroEquip parentUnit = GetParentUnit();
		ItemEquipmentData itemEquipmentData = (flag ? listCurrEquipData.get_Item(equipListIndex) : null);
		parentUnit?.RefreshCurrEquipView(itemEquipmentData);
		HideTipPanels();
	}

	private void ShowTipCompare(ItemEquipmentData equipItem)
	{
		if (curEquipItem == null || equipItem == curEquipItem)
		{
			compareTip.Hide();
		}
		else
		{
			compareTip.ShowEquipWear(curEquipItem, heroData);
		}
	}
}

using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipSelectedPetInfo : UIBaseNode
{
	protected class UIB_UIN_HeroEquipSelectedPetInfo
	{
		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject emptyScroll { get; protected set; }

		public ExToggle buttonSort { get; protected set; }

		public ExButton buttonScreen { get; protected set; }

		public ExButton buttonClose { get; protected set; }

		public GameObject petTipsCompare { get; protected set; }

		public GameObject petTipsCurrent { get; protected set; }

		public ExButton btnFilterClear { get; protected set; }

		public GameObject dropdownCheckBox { get; protected set; }

		public ExButton buttonClose2 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value);
			loopVerticalScrollRect = value;
			__binding.TryGetVariableValue<GameObject>("emptyScroll", out var value2);
			emptyScroll = value2;
			__binding.TryGetVariableValue<ExToggle>("buttonSort", out var value3);
			buttonSort = value3;
			__binding.TryGetVariableValue<ExButton>("buttonScreen", out var value4);
			buttonScreen = value4;
			__binding.TryGetVariableValue<ExButton>("buttonClose", out var value5);
			buttonClose = value5;
			__binding.TryGetVariableValue<GameObject>("petTipsCompare", out var value6);
			petTipsCompare = value6;
			__binding.TryGetVariableValue<GameObject>("petTipsCurrent", out var value7);
			petTipsCurrent = value7;
			__binding.TryGetVariableValue<ExButton>("btnFilterClear", out var value8);
			btnFilterClear = value8;
			__binding.TryGetVariableValue<GameObject>("dropdownCheckBox", out var value9);
			dropdownCheckBox = value9;
			__binding.TryGetVariableValue<ExButton>("buttonClose2", out var value10);
			buttonClose2 = value10;
		}
	}

	private LoopScrollAdapter<UIN_CommonPet> pets;

	private UIN_CommonPetTips currTip;

	private UIN_CommonPetTips compareTip;

	private HeroData heroData;

	private PetFilter filter = PetFilter.Default;

	private PetSort sort = PetSort.Default;

	private List<Pet> dataList = new List<Pet>(16);

	private List<Pet> dataCurrList = new List<Pet>(16);

	private long selectedId = -1L;

	private int selectedIndex = -1;

	private UIN_CommonDropdown _typeDropdown;

	protected UIB_UIN_HeroEquipSelectedPetInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipSelectedPetInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		pets = InitLoopScroll<UIN_CommonPet>(ui.loopVerticalScrollRect, OnPetChanged);
		pets.InitSelector(UnitSelectType.ByExButton, OnPetSelected);
		currTip = InitChildNode<UIN_CommonPetTips>(ui.petTipsCurrent);
		compareTip = InitChildNode<UIN_CommonPetTips>(ui.petTipsCompare);
		_typeDropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdownCheckBox, showFollowParent: true);
		_typeDropdown.onValueChanged += OnTypeDropdownValueChanged;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		HideTipPanels();
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.buttonClose.onClick.AddListener(OnClickClose);
		ui.buttonScreen.onClick.AddListener(OnClickScreenFilter);
		ui.btnFilterClear.onClick.AddListener(OnClickClearScreenFilter);
		ui.buttonSort.onValueChanged.AddListener(OnSortToggleChanged);
		ui.buttonClose2.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PetFilter>(MsgEventType.PetFilter, OnMsgFilter);
		uiMsgDispatcher.AddListener<PetSort>(MsgEventType.PetSort, OnMsgSort);
		uiMsgDispatcher.AddListener(MsgEventType.PetListChange, OnPetListChanged);
	}

	private void OnPetListChanged()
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
		parentUnit?.RefreshPetWhenCloseSelectedPanel();
	}

	private void OnClickScreenFilter()
	{
		OpenUI<UIPetFilter>(UD_UIPetFilter.Create(filter));
	}

	private void OnClickClearScreenFilter()
	{
		RefreshFilterState(PetFilter.Default);
	}

	private void OnSortToggleChanged(bool isOn)
	{
		sort.isDesc = isOn;
		SortDataList();
		ShowListState(isNoSelected: false);
	}

	private void OnMsgSort(PetSort sort)
	{
		if (!(this.sort == sort))
		{
			this.sort.Sync(sort);
			ShowWarehouse(isNoSelected: true);
		}
	}

	private void OnMsgFilter(PetFilter filter)
	{
		RefreshFilterState(filter);
	}

	private void RefreshFilterState(PetFilter filter)
	{
		this.filter.Sync(filter);
		ShowWarehouse(isNoSelected: true);
	}

	private void HideTipPanels()
	{
		currTip.Hide();
		compareTip.Hide();
	}

	public void Show(HeroData heroData)
	{
		SetData(heroData);
		Show();
		ShowWarehouse();
	}

	private void ClearData()
	{
		filter = PetFilter.Default;
		sort = PetSort.Default;
		heroData = null;
		dataList.Clear();
		dataCurrList.Clear();
		SetListSelectedData(-1L);
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		SetListSelectedData(data.petId);
		_typeDropdown.SetValues(APIUIPet.GetStrSortTypes, isRadio: true);
	}

	private void InitDataList()
	{
		dataList.Clear();
		List<Pet> petList = GameDataCenter.PlayerData.pet.GetPetList();
		dataList.AddRange(petList);
	}

	private void SetListSelectedData(long selectedId, int selectedIndex = -1)
	{
		this.selectedId = selectedId;
		this.selectedIndex = selectedIndex;
	}

	private void ShowWarehouse(bool isNoSelected = false)
	{
		InitDataList();
		FitlerAndSortDatalist();
		ShowListState(isNoSelected);
		ShowBtnClearFilter();
	}

	private void FitlerAndSortDatalist()
	{
		FitlerDatalist();
		SortDataList();
	}

	private void FitlerDatalist()
	{
		dataCurrList.Clear();
		dataCurrList = Singleton<PetModule>.Instance.LeachList(dataList, filter, dataCurrList);
	}

	private void SortDataList()
	{
		Singleton<PetModule>.Instance.ReorderList(dataCurrList, sort, WearSort);
	}

	private int WearSort(Pet a, Pet b)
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
		int count = dataCurrList.Count;
		int listSelectedIndex = GetListSelectedIndex(isNoSelected);
		if (count == 0 || listSelectedIndex < 0)
		{
			SetListSelectedData(-1L);
			HideTipPanels();
		}
		ShowPetList(count, listSelectedIndex);
		bool isEmptyList = count == 0;
		ShowEmptyList(isEmptyList);
	}

	private int GetListSelectedIndex(bool isNoSelected)
	{
		if (isNoSelected)
		{
			return -1;
		}
		int num = GetListSelectedIndexBySelectedId();
		if (num == -1)
		{
			num = Math.Min(selectedIndex, dataCurrList.Count - 1);
			num = Math.Max(num, 0);
		}
		return num;
	}

	private int GetListSelectedIndexBySelectedId()
	{
		int result = -1;
		if (selectedId > 0)
		{
			int i = 0;
			for (int count = dataCurrList.Count; i < count; i++)
			{
				if (dataCurrList.get_Item(i).id == selectedId)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	private void ShowPetList(int countList, int indexSelected)
	{
		pets.RefillCells(countList, indexSelected);
	}

	private void OnPetChanged(UIN_CommonPet item, int index)
	{
		Pet pet = dataCurrList.get_Item(index);
		item.Show(pet, heroData);
		item.SetSelected(selected: false);
	}

	private void OnPetSelected(int index, UIN_CommonPet item, bool isOn)
	{
		item?.SetSelected(isOn);
		if (isOn)
		{
			HideTipPanels();
			Pet pet = dataCurrList.get_Item(index);
			SetListSelectedData(pet.id, index);
			ShowTipCompare(pet);
			ShowTipCurrent(pet);
		}
	}

	private void ShowTipCurrent(Pet pet)
	{
		currTip.ShowWear(pet, heroData, OnClickTipPanelBtn);
	}

	private void OnClickTipPanelBtn(UIN_CommonPetTips.PetTipBtnType btnType, Pet pet)
	{
		switch (btnType)
		{
		case UIN_CommonPetTips.PetTipBtnType.Detail:
			OpenPetDetail(pet);
			break;
		case UIN_CommonPetTips.PetTipBtnType.Wear:
			DoWear(pet);
			break;
		case UIN_CommonPetTips.PetTipBtnType.TakeOff:
			SendWear(0L).Forget();
			break;
		}
	}

	private void OpenPetDetail(Pet pet)
	{
		OpenUI<UIPetWarehouse>(UD_PetWarehouse.Create(pet));
	}

	private void DoWear(Pet pet)
	{
		HeroData currWearer = pet.currWearer;
		long id = pet.id;
		if (currWearer != null && currWearer != heroData)
		{
			string heroName = Singleton<HeroModule>.Instance.GetHeroName(currWearer);
			string heroName2 = Singleton<HeroModule>.Instance.GetHeroName(heroData);
			NoticeModule.ShowNotice(APIUIHeroInfo.NoticeCid_WearOtherHeroPet, () =>
			{
				SendWear(id).Forget();
			}, null, null, heroName, pet.cfgData.Name, heroName2);
		}
		else
		{
			SendWear(id).Forget();
		}
	}

	private async UniTaskVoid SendWear(long petId)
	{
		if (isActive && heroData != null)
		{
			if (petId != 0L && !GameDataCenter.PlayerData.pet.ContainsKey(petId))
			{
				ShowWarehouse();
			}
			else if (await Singleton<HeroModule>.Instance.SendWearPet(heroData.cid, petId) && isActive)
			{
				RefreshAfterResponse(petId);
			}
		}
	}

	private UIN_HeroEquip GetParentUnit()
	{
		return parentNode as UIN_HeroEquip;
	}

	private void RefreshAfterResponse(long petId)
	{
		SortDataList();
		ShowListState(isNoSelected: false);
		GetParentUnit()?.RefreshPet();
	}

	private void ShowTipCompare(Pet pet)
	{
		long petId = heroData.petId;
		Pet outPet = null;
		bool flag = petId > 0 && pet.id != petId;
		if (flag)
		{
			flag = GameDataCenter.PlayerData.pet.TryGetValue(petId, out outPet);
		}
		if (!flag)
		{
			compareTip.Hide();
		}
		else
		{
			compareTip.ShowWear(outPet, heroData);
		}
	}

	private void ShowEmptyList(bool isEmptyList)
	{
		ui.emptyScroll.SetActive(isEmptyList);
	}

	private void ShowBtnClearFilter()
	{
		bool active = filter != PetFilter.Default;
		ui.btnFilterClear.SetActive(active);
	}

	private void OnTypeDropdownValueChanged(IReadOnlyList<int> obj)
	{
		OnMsgSort(new PetSort
		{
			sortType = obj.get_Item(0) + 1,
			isDesc = sort.isDesc
		});
	}
}

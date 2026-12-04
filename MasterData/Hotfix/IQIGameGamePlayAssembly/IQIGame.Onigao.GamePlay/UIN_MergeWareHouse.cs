using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MergeWareHouse : UIBaseNode
{
	protected class UIB_UIN_MergeWareHouse
	{
		public ExText textNum { get; protected set; }

		public ExText textLimit { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject emptyScroll { get; protected set; }

		public ExButton buttonScreen { get; protected set; }

		public ExButton btnFilterClear { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnMerge { get; protected set; }

		public GameObject dropdownCheckBox { get; protected set; }

		public ExToggle buttonSort { get; protected set; }

		public ExToggleGroup contentToggleGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textNum", out var value);
			textNum = value;
			__binding.TryGetVariableValue<ExText>("textLimit", out var value2);
			textLimit = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value3);
			loopVerticalScrollRect = value3;
			__binding.TryGetVariableValue<GameObject>("emptyScroll", out var value4);
			emptyScroll = value4;
			__binding.TryGetVariableValue<ExButton>("buttonScreen", out var value5);
			buttonScreen = value5;
			__binding.TryGetVariableValue<ExButton>("btnFilterClear", out var value6);
			btnFilterClear = value6;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value7);
			costMoney = value7;
			__binding.TryGetVariableValue<ExButton>("btnMerge", out var value8);
			btnMerge = value8;
			__binding.TryGetVariableValue<GameObject>("dropdownCheckBox", out var value9);
			dropdownCheckBox = value9;
			__binding.TryGetVariableValue<ExToggle>("buttonSort", out var value10);
			buttonSort = value10;
			__binding.TryGetVariableValue<ExToggleGroup>("contentToggleGroup", out var value11);
			contentToggleGroup = value11;
		}
	}

	private LoopScrollAdapter<UIN_CommonPet> pets;

	private Action<Pet> callOnWarehoseState;

	private List<Pet> dataList = new List<Pet>(16);

	private List<Pet> dataCurrList = new List<Pet>(16);

	private int indexSelected = -1;

	private PetFilter filter = PetFilter.Default;

	private PetSort sort = PetSort.Default;

	private UIN_CommonDropdown _typeDropdown;

	private Pet _mainPet;

	protected UIB_UIN_MergeWareHouse ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MergeWareHouse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		pets = InitLoopScroll<UIN_CommonPet>(ui.loopVerticalScrollRect, OnPetChanged);
		pets.InitSelector(new UIListSelector<UIN_CommonPet>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = 1,
			onValueChanged = OnPetSelected,
			callCheckCanSelect = CheckCanSelect
		});
		_typeDropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdownCheckBox, showFollowParent: true);
		_typeDropdown.onValueChanged += OnTypeDropdownValueChanged;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		filter = PetFilter.Default;
	}

	protected override void AddUGUIListener()
	{
		ui.btnFilterClear.onClick.AddListener(OnClickBtnFilterClear);
		ui.buttonScreen.onClick.AddListener(OnClickBtnFilter);
		ui.buttonSort.onValueChanged.AddListener(OnSortToggleChanged);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PetFilter>(MsgEventType.PetFilter, OnMsgFilter);
		uiMsgDispatcher.AddListener(MsgEventType.PetListChange, RefreshList);
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	public void Show(Action<Pet> funcWarehouseState, Pet mainPet)
	{
		callOnWarehoseState = funcWarehouseState;
		_mainPet = mainPet;
		_typeDropdown.SetValues(APIUIPet.GetStrMergeSortTypes, isRadio: true);
		InitDataList();
		ShowWarehouse();
	}

	private void InitDataList()
	{
		dataList.Clear();
		dataList.AddRange(GameDataCenter.PlayerData.pet.GetSameTypePetList(_mainPet));
	}

	private void ClearData()
	{
		_mainPet = null;
		dataList?.Clear();
		dataCurrList?.Clear();
	}

	private void ExcuteCall(Pet pet = null)
	{
		callOnWarehoseState?.Invoke(pet);
	}

	private void ShowWarehouse()
	{
		FitlerAndSortDatalist();
		ShowCapacity();
		ShowBtnFilterState();
		ShowListState();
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
		Singleton<PetModule>.Instance.ReorderList(dataCurrList, sort);
	}

	private void ShowCapacity()
	{
		int count = dataCurrList.Count;
		int bagCapacity = GameDataCenter.PlayerData.pet.bagCapacity;
		ui.textNum.text = count.ToString();
		ui.textLimit.text = "/" + bagCapacity;
	}

	private void ShowBtnFilterState()
	{
		bool active = filter != PetFilter.Default;
		ui.btnFilterClear.SetActive(active);
	}

	private void ShowListState()
	{
		int count = dataCurrList.Count;
		int listSelectedIndex = GetListSelectedIndex();
		ShowPetList(count, listSelectedIndex);
		ShowEmptyList(count == 0);
		int num = 0;
		foreach (Pet dataCurr in dataCurrList)
		{
			if (dataCurr.CanMerge())
			{
				num++;
			}
		}
		if (num == 0)
		{
			ui.contentToggleGroup.SetAllTogglesOff();
			ExcuteCall();
		}
	}

	private int GetListSelectedIndex()
	{
		int num = Math.Min(indexSelected, dataCurrList.Count - 1);
		if (num < 0 || !dataCurrList.get_Item(num).CanMerge())
		{
			num = 0;
			for (int i = 0; i < dataCurrList.Count; i++)
			{
				if (dataCurrList.get_Item(i).CanMerge())
				{
					num = i;
					break;
				}
			}
		}
		return num;
	}

	private void ShowPetList(int countList, int indexSelected)
	{
		pets.RefillCells(countList, indexSelected);
	}

	private void OnPetChanged(UIN_CommonPet item, int index)
	{
		Pet pet = dataCurrList.get_Item(index);
		item.Show(pet);
	}

	private void OnPetSelected(int index, UIN_CommonPet item, bool isOn)
	{
		if (isOn)
		{
			indexSelected = index;
			Pet pet = dataCurrList.get_Item(index);
			ExcuteCall(pet);
		}
	}

	private bool CheckCanSelect(int index)
	{
		Pet pet = dataCurrList.get_Item(index);
		if (pet != null && !pet.CanMerge())
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantMerge).Forget();
			return false;
		}
		return true;
	}

	private void ShowEmptyList(bool isEmptyList)
	{
		ui.emptyScroll.SetActive(isEmptyList);
	}

	private void OnClickBtnFilter()
	{
		OpenUI<UIPetFilter>(UD_UIPetFilter.Create(filter, affixOnly: true));
	}

	private void OnClickBtnFilterClear()
	{
		filter = PetFilter.Default;
		RefreshWearhouse();
	}

	private void RefreshWearhouse()
	{
		indexSelected = -1;
		ShowWarehouse();
	}

	private void OnMsgFilter(PetFilter filter)
	{
		this.filter.Sync(filter);
		RefreshWearhouse();
	}

	private void OnSortToggleChanged(bool isOn)
	{
		sort.isDesc = isOn;
		SortDataList();
		ShowListState();
	}

	private void OnMsgSort(PetSort sort)
	{
		if (!(this.sort == sort))
		{
			this.sort.Sync(sort);
			SortDataList();
			ShowListState();
		}
	}

	private void RefreshList()
	{
		InitDataList();
		FitlerAndSortDatalist();
		ShowListState();
		ShowCapacity();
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

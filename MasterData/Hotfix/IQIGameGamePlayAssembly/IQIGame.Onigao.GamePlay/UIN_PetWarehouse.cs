using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetWarehouse : UIBaseNode
{
	protected class UIB_UIN_PetWarehouse
	{
		public ExText textNum { get; protected set; }

		public ExText textLimit { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject emptyScroll { get; protected set; }

		public ExButton buttonScreen { get; protected set; }

		public ExButton btnFilterClear { get; protected set; }

		public ExButton btnReSelect { get; protected set; }

		public ExButton btnMix { get; protected set; }

		public GameObject dropdownCheckBox { get; protected set; }

		public ExToggle buttonSort { get; protected set; }

		public GameObject free { get; protected set; }

		public ExButton btnCancelFree { get; protected set; }

		public ExButton btnOpenFree { get; protected set; }

		public ExButton btnFreedom { get; protected set; }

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
			__binding.TryGetVariableValue<ExButton>("btnReSelect", out var value7);
			btnReSelect = value7;
			__binding.TryGetVariableValue<ExButton>("btnMix", out var value8);
			btnMix = value8;
			__binding.TryGetVariableValue<GameObject>("dropdownCheckBox", out var value9);
			dropdownCheckBox = value9;
			__binding.TryGetVariableValue<ExToggle>("buttonSort", out var value10);
			buttonSort = value10;
			__binding.TryGetVariableValue<GameObject>("free", out var value11);
			free = value11;
			__binding.TryGetVariableValue<ExButton>("btnCancelFree", out var value12);
			btnCancelFree = value12;
			__binding.TryGetVariableValue<ExButton>("btnOpenFree", out var value13);
			btnOpenFree = value13;
			__binding.TryGetVariableValue<ExButton>("btnFreedom", out var value14);
			btnFreedom = value14;
		}
	}

	private LoopScrollAdapter<UIN_CommonRedDotPet> pets;

	private Action<Pet, bool> callOnWarehoseState;

	private Action<Pet> callOnRefinement;

	private long currPetId = -1L;

	private List<Pet> dataList = new List<Pet>(16);

	private List<Pet> dataCurrList = new List<Pet>(16);

	private int indexSelected = -1;

	private PetFilter filter = PetFilter.Default;

	private PetSort sort = PetSort.Default;

	private UIN_PetFree _petFree;

	private bool _isfilterFreshSelect;

	private bool _freeMode;

	private List<Pet> _freeList = new List<Pet>();

	private UIN_CommonRedDotPet _currPet;

	private UIN_CommonDropdown _typeDropdown;

	protected UIB_UIN_PetWarehouse ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetWarehouse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		pets = InitLoopScroll<UIN_CommonRedDotPet>(ui.loopVerticalScrollRect, OnPetChanged);
		pets.InitSelector(new UIListSelector<UIN_CommonRedDotPet>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = 1,
			onValueChanged = OnPetSelected,
			callCheckCanSelect = CheckPetIsCanSelected
		});
		_petFree = InitChildNode<UIN_PetFree>(ui.free);
		_typeDropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdownCheckBox, showFollowParent: true);
		_typeDropdown.onValueChanged += OnTypeDropdownValueChanged;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		if (_freeMode)
		{
			ResetFreeMode();
		}
		filter = PetFilter.Default;
	}

	protected override void AddUGUIListener()
	{
		ui.btnFilterClear.onClick.AddListener(OnClickBtnFilterClear);
		ui.buttonScreen.onClick.AddListener(OnClickBtnFilter);
		ui.buttonSort.onValueChanged.AddListener(OnSortToggleChanged);
		ui.btnReSelect.onClick.AddListener(OnClickReSelect);
		ui.btnMix.onClick.AddListener(OnClickBtnMix);
		ui.btnCancelFree.onClick.AddListener(OnClickBtnCancelFree);
		ui.btnOpenFree.onClick.AddListener(OnClickBtnOpenFree);
		ui.btnFreedom.onClick.AddListener(OnClickBtnFreedom);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PetFilter>(MsgEventType.PetFilter, OnMsgFilter);
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	public void Show(Action<Pet, bool> funcWarehouseState, Action<Pet> funcRefinement, long currPetId = -1L)
	{
		SetData(funcWarehouseState, funcRefinement, currPetId);
		Show();
		ShowWarehouse();
	}

	private void SetData(Action<Pet, bool> funcWarehouseState, Action<Pet> funcRefinement, long currPetId)
	{
		callOnWarehoseState = funcWarehouseState;
		callOnRefinement = funcRefinement;
		this.currPetId = currPetId;
		_typeDropdown.SetValues(APIUIPet.GetStrSortTypes, isRadio: true);
		InitDataList();
	}

	private void InitDataList()
	{
		dataList.Clear();
		List<Pet> petList = GameDataCenter.PlayerData.pet.GetPetList();
		dataList.AddRange(petList);
	}

	private void ClearData()
	{
		callOnWarehoseState = null;
		callOnRefinement = null;
		currPetId = -1L;
		dataList?.Clear();
		dataCurrList?.Clear();
	}

	private void ExcuteCall(Pet pet = null)
	{
		callOnWarehoseState?.Invoke(pet, _freeMode);
	}

	private void ShowWarehouse()
	{
		FitlerAndSortDatalist();
		EnsureFreeModeSelection();
		ShowCapacity();
		ShowBtnFilterState();
		ShowListState();
	}

	private void EnsureFreeModeSelection()
	{
		if (!_freeMode)
		{
			return;
		}
		for (int num = _freeList.Count - 1; num >= 0; num--)
		{
			Pet pet = _freeList.get_Item(num);
			if (pet.isLock || pet.currWearer != null)
			{
				pet.isReleaseSelected = false;
				_freeList.RemoveAt(num);
			}
		}
		if (_freeList.Count > 0 || dataCurrList.Count == 0)
		{
			return;
		}
		Pet pet2 = null;
		for (int i = 0; i < dataCurrList.Count; i++)
		{
			Pet pet3 = dataCurrList.get_Item(i);
			if (!pet3.isLock && pet3.currWearer == null)
			{
				if (pet2 == null)
				{
					pet2 = pet3;
				}
				if (pet3.id == currPetId)
				{
					pet2 = pet3;
					break;
				}
			}
		}
		if (pet2 != null)
		{
			pet2.isReleaseSelected = true;
			_freeList.Add(pet2);
			currPetId = pet2.id;
		}
	}

	private void FitlerAndSortDatalist()
	{
		FitlerDatalist();
		SortDataList();
	}

	private void FitlerDatalist()
	{
		dataCurrList.Clear();
		PetFilter petFilter = filter;
		if (_freeMode)
		{
			petFilter.Sync(petFilter.orgTypeMask, 2, 2);
		}
		dataCurrList = Singleton<PetModule>.Instance.LeachList(dataList, petFilter, dataCurrList);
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
		bool flag = count == 0;
		ShowEmptyList(flag);
		if (flag)
		{
			ExcuteCall();
		}
	}

	private int GetListSelectedIndex()
	{
		int num = GetListSelectedIndexByCurrPetId();
		if (num == -1)
		{
			num = Math.Min(indexSelected, dataCurrList.Count - 1);
		}
		if (num != -1)
		{
			return num;
		}
		return 0;
	}

	private int GetListSelectedIndexByCurrPetId()
	{
		int result = -1;
		if (currPetId > 0)
		{
			int i = 0;
			for (int count = dataCurrList.Count; i < count; i++)
			{
				if (dataCurrList.get_Item(i).id == currPetId)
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
		_isfilterFreshSelect = true;
	}

	private void OnPetChanged(UIN_CommonRedDotPet item, int index)
	{
		Pet pet = dataCurrList.get_Item(index);
		item.Show(pet, checkRedDot: true);
	}

	private void OnPetSelected(int index, UIN_CommonRedDotPet item, bool isOn)
	{
		Pet pet = dataCurrList.get_Item(index);
		if (_isfilterFreshSelect && _freeMode)
		{
			if (pet.isReleaseSelected)
			{
				if (_freeList.Count > 1)
				{
					pet.isReleaseSelected = false;
					_freeList.Remove(pet);
				}
			}
			else if (isOn && !pet.isLock && pet.currWearer == null)
			{
				pet.isReleaseSelected = true;
				_freeList.Add(pet);
			}
		}
		if (_currPet != null)
		{
			_currPet.SetSelected(selected: false);
		}
		_currPet = item;
		_currPet?.SetSelected(selected: true);
		item?.Show(pet, checkRedDot: true);
		indexSelected = index;
		currPetId = pet.id;
		ExcuteCall(pet);
	}

	private void ShowEmptyList(bool isEmptyList)
	{
		ui.emptyScroll.SetActive(isEmptyList);
		ui.btnReSelect.SetActive(!isEmptyList && !_freeMode);
		ui.btnMix.SetActive(!isEmptyList && !_freeMode);
		ui.btnFreedom.SetActive(!isEmptyList && !_freeMode);
	}

	private void OnClickBtnFilter()
	{
		OpenUI<UIPetFilter>(UD_UIPetFilter.Create(filter));
	}

	private void OnClickBtnFilterClear()
	{
		filter = PetFilter.Default;
		_isfilterFreshSelect = false;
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
		_isfilterFreshSelect = false;
		RefreshWearhouse();
	}

	private void OnSortToggleChanged(bool isOn)
	{
		sort.isDesc = isOn;
		SortDataList();
		_isfilterFreshSelect = false;
		ShowListState();
	}

	private void OnMsgSort(PetSort sort)
	{
		if (!(this.sort == sort))
		{
			this.sort.Sync(sort);
			SortDataList();
			_isfilterFreshSelect = false;
			ShowListState();
		}
	}

	private void OnClickReSelect()
	{
		if (!_freeMode && dataCurrList.Count > 0)
		{
			callOnRefinement?.Invoke(dataCurrList.get_Item(indexSelected));
		}
	}

	private void OnClickBtnMix()
	{
		if (!_freeMode && dataCurrList.Count > 0)
		{
			ManagerCenter.UI.ShowWindowSync<UIPetMerge>(UD_PetMerge.Create(dataCurrList.get_Item(indexSelected)));
		}
	}

	private void OnClickBtnCancelFree()
	{
		ExitFreeMode();
	}

	private void OnClickBtnFreedom()
	{
		OnMsgPetFreeState(isFree: true);
	}

	public void ExitFreeMode()
	{
		if (_freeMode)
		{
			OnMsgPetFreeState(isFree: false);
		}
	}

	private void OnClickBtnOpenFree()
	{
		if (_freeList.Count <= 0)
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_MixPetSelect).Forget();
		}
		else
		{
			_petFree.Show(_freeList);
		}
	}

	private void OnMsgPetFreeState(bool isFree)
	{
		ui.btnCancelFree.SetActive(isFree);
		ui.btnOpenFree.SetActive(isFree);
		_freeMode = isFree;
		foreach (Pet free in _freeList)
		{
			free.isReleaseSelected = false;
		}
		_freeList.Clear();
		if (isFree)
		{
			_currPet = null;
			filter.Sync(filter.orgTypeMask, 2, 2);
			indexSelected = -1;
			_isfilterFreshSelect = false;
			ShowWarehouse();
		}
		else
		{
			filter.Sync(filter.orgTypeMask, 0, 0);
			pets.SetMaxSelectCount(1);
			ShowWarehouse();
		}
		MsgDispatcher.Broadcast(MsgEventType.PetFreeState, isFree);
	}

	private void ResetFreeMode()
	{
		foreach (Pet free in _freeList)
		{
			free.isReleaseSelected = false;
		}
		_freeList.Clear();
		_freeMode = false;
		_currPet = null;
		filter.Sync(filter.orgTypeMask, 0, 0);
		pets.SetMaxSelectCount(1);
		ui.btnCancelFree.SetActive(isActive: false);
		ui.btnOpenFree.SetActive(isActive: false);
	}

	private void OnTypeDropdownValueChanged(IReadOnlyList<int> obj)
	{
		OnMsgSort(new PetSort
		{
			sortType = obj.get_Item(0) + 1,
			isDesc = sort.isDesc
		});
	}

	private bool CheckPetIsCanSelected(int index)
	{
		if (_freeMode)
		{
			Pet pet = dataCurrList.get_Item(index);
			if (pet.isLock)
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFree).Forget();
				return false;
			}
			if (pet.currWearer != null)
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFreeWorn).Forget();
				return false;
			}
			return true;
		}
		return indexSelected != index;
	}
}

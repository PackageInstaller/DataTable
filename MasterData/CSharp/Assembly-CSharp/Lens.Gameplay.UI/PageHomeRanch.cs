using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeRanchNew")]
public class PageHomeRanch : CheckBattleStatePageBase
{
	private const string MODULE_RANCH_PET = "module_ranchPet";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string TOGGLE_MODE = "toggle_mode";

	private const string LIST_CELL_PET_STATIONED = "list_cellPetStationed";

	private const string MODULE_REWARD = "module_reward";

	private const string ON_CLICK_BTN_PET_MGR = "onClick_btnPetMgr";

	private UIBindingBinderWrap<ModuleStationInfo> m_moduleRanchPet;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LToggleBinderWrapBool m_toggleMode;

	private LListBinderModuleWrap<CellPetStationedInModuleHomeCenter> m_listCellPetStationed;

	private UIBindingBinderWrap<ModuleHomeRanchReward> m_moduleReward;

	private LButtonBinderWrap<UnityAction> m_onClickBtnPetMgr;

	private TableComponent<CellPetStationedInModuleHomeCenter> m_CellPetStationedTableComponent;

	private PageHomeRanchData m_UIData;

	private bool _skipOnShowRefresh;

	private UIInputActionBinding m_inputActionBinding;

	private UINavigationBinding m_navigationBinding;

	private int m_autoFocusVersion;

	private const string BOTTOM_GROUP_NO_REWARD = "NoReward";

	private const string BOTTOM_GROUP_ON_REWARD = "OnReward";

	private bool m_areaInit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleRanchPet = new UIBindingBinderWrap<ModuleStationInfo>("module_ranchPet", bind, this);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_toggleMode = new LToggleBinderWrapBool("toggle_mode", bind);
		m_listCellPetStationed = new LListBinderModuleWrap<CellPetStationedInModuleHomeCenter>("list_cellPetStationed", bind, this);
		m_moduleReward = new UIBindingBinderWrap<ModuleHomeRanchReward>("module_reward", bind, this);
		m_onClickBtnPetMgr = new LButtonBinderWrap<UnityAction>("onClick_btnPetMgr", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleRanchPet.Dispose();
		m_listCellPetStationed.Dispose();
		m_moduleReward.Dispose();
	}

	public override bool Check(UIOptions op)
	{
		bool flag = base.Check(op);
		if (flag)
		{
			flag = AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(171);
		}
		return flag;
	}

	public override void Created()
	{
		m_CellPetStationedTableComponent = AddComponent<TableComponent<CellPetStationedInModuleHomeCenter>>();
		m_listCellPetStationed.SetOnAddAction(OnCellPetStationedAdd);
		m_onClickClose.Add = OnEventBtnClose;
		m_onClickBtnPetMgr.Add = OnEventBtnPetMgr;
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		m_moduleReward.Value.onGridRefreshFinish += OnRewardGridRefreshFinish;
		m_moduleReward.Value.onCellScaleValid -= OnCellScaleValid;
		m_moduleReward.Value.onCellScaleValid += OnCellScaleValid;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnEventBtnPetMgr()
	{
		UIManager.Open("pageHomePastureManage", new HomePetMgrOption
		{
			OpenSource = HomePetMgrOpenSource.RANCH,
			RanchBlockId = m_UIData.BlockId
		});
	}

	public override void OnPreOpen()
	{
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnEventHomeStoreSync);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeRanchSync, OnEventHomeStoreSync);
		_InitFreeWorkPosId2UnlockCondition();
		_CalcMaxFreeWorkNum();
		RefreshData();
		RefreshUI();
		_skipOnShowRefresh = true;
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
		if (!_skipOnShowRefresh)
		{
			RefreshData();
			RefreshUI();
		}
		_skipOnShowRefresh = false;
		InputManager.SetGamepadUIInputMap("PageHomeRanchNew", isEnable: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		InputManager.SetGamepadUIInputMap("PageHomeRanchNew", isEnable: false);
	}

	public override void OnClose()
	{
		m_autoFocusVersion++;
		m_listCellPetStationed.SetOnAddAction(null);
		if (m_moduleReward.Value != null)
		{
			m_moduleReward.Value.onGridRefreshFinish -= OnRewardGridRefreshFinish;
			m_moduleReward.Value.onCellScaleValid -= OnCellScaleValid;
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnEventHomeStoreSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeRanchSync, OnEventHomeStoreSync);
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_UIData.FreeWorkPosId2UnlockCondition);
	}

	private void OnEventHomeStoreSync(EHomeStoreEvent id, VarList args = null)
	{
		RefreshData();
		if (isOnTop)
		{
			RefreshUI();
		}
	}

	private void OnEventPetRefresh(EPetEvent id, VarList args = null)
	{
		RefreshData();
		if (isOnTop)
		{
			RefreshUI();
		}
	}

	private void OnEventBtnClose()
	{
		UIManager.Close(name);
	}

	private void OnCellPetStationedAdd(GameObject go, int index, bool isAdd, CellPetStationedInModuleHomeCenter cell)
	{
		if (index >= m_UIData.PetStationedDataList.Count)
		{
			cell.ClearTimer();
			go.SetActive(value: false);
		}
		else
		{
			CellPetStationedInModuleHomeCenterData data = m_UIData.PetStationedDataList.get_Item(index);
			cell.RefreshData(data);
			cell.RefreshView();
		}
	}

	private void OnCellPetStationedDelete(GameObject go, int index, bool isAdd)
	{
		m_CellPetStationedTableComponent.Spawn(go, index).ClearTimer();
		go.SetActive(value: false);
	}

	private void RefreshData()
	{
		m_UIData.BlockId = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(0);
		m_UIData.CurPetStationedNum = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(m_UIData.BlockId).productPets.Count;
		m_UIData.PetStationedDataList = GetPetStationedDataList();
		m_UIData.UnlockedPetStationedNum = GetUnlockedPetStationedNum();
	}

	private void RefreshUI()
	{
		RefreshPetStionedPart();
		m_moduleRanchPet.Value.InitRanch((int)m_UIData.BlockId);
		List<ulong> list = new List<ulong>(m_UIData.PetStationedDataList.Count);
		foreach (CellPetStationedInModuleHomeCenterData petStationedData in m_UIData.PetStationedDataList)
		{
			list.Add(petStationedData.PetGuid);
		}
		m_moduleReward.Value.RefreshView(m_UIData.BlockId, list);
		string groupName = ((m_moduleReward.Value.GetNumOfRewards() > 0) ? "OnReward" : "NoReward");
		if ((bool)m_inputActionBinding)
		{
			m_inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
		TryAutoFocusRewardGrid("RefreshUI");
	}

	private void OnRewardGridRefreshFinish()
	{
		TryAutoFocusRewardGrid("refreshCellsFinish");
	}

	private void TryAutoFocusRewardGrid(string from)
	{
		if (!InputManager.IsEnableGamePad)
		{
			return;
		}
		ModuleHomeRanchReward value = m_moduleReward.Value;
		if (value == null)
		{
			return;
		}
		int numOfRewards = value.GetNumOfRewards();
		bool hasVisibleCells = value.HasVisibleCells;
		if (numOfRewards > 0 && hasVisibleCells && !(m_navigationBinding == null))
		{
			GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
			Transform gridTransform = value.GridTransform;
			if (!(gameObject != null) || !(gridTransform != null) || !gameObject.transform.IsChildOf(gridTransform))
			{
				AutoFocusRewardGridAsync(from, ++m_autoFocusVersion).Forget();
			}
		}
	}

	private async UniTaskVoid AutoFocusRewardGridAsync(string from, int version)
	{
		for (int frame = 0; frame < 120; frame++)
		{
			if (version != m_autoFocusVersion)
			{
				break;
			}
			ModuleHomeRanchReward value = m_moduleReward.Value;
			if (value == null || m_navigationBinding == null || !InputManager.IsEnableGamePad || !isOnTop || value.GetNumOfRewards() <= 0)
			{
				break;
			}
			Selectable firstVisibleCellSelectable = value.FirstVisibleCellSelectable;
			if (firstVisibleCellSelectable == null)
			{
				break;
			}
			GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
			if (gameObject != null && value.GridTransform != null && gameObject.transform.IsChildOf(value.GridTransform))
			{
				break;
			}
			if (!UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(firstVisibleCellSelectable.transform))
			{
				m_navigationBinding.ResetCurrentArea();
				GameObject obj = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
				m_areaInit = true;
				if (obj != null)
				{
					break;
				}
			}
			await UniTask.DelayFrame(1);
		}
	}

	private void OnCellScaleValid(CellHomeRanchReward cell)
	{
		if (m_areaInit && !(m_navigationBinding == null) && cell != null)
		{
			m_navigationBinding.InitCurrentAreaContainerCell(cell.gameObject);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!m_areaInit && InputManager.IsEnableGamePad)
		{
			OnRewardGridRefreshFinish();
		}
	}

	private void RefreshPetStionedPart()
	{
		int count = Math.Min(25, m_UIData.MaxPetStationedNum);
		m_listCellPetStationed.Count = count;
	}

	private List<CellPetStationedInModuleHomeCenterData> GetPetStationedDataList()
	{
		List<CellPetStationedInModuleHomeCenterData> list = new List<CellPetStationedInModuleHomeCenterData>();
		Dictionary<uint, HomeRanchProductPetInfo> productPets = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(m_UIData.BlockId).productPets;
		PetStore store = StoreManager.GetStore<PetStore>();
		CellPetStationedInModuleHomeCenterData item = default;
		foreach (KeyValuePair<uint, HomeRanchProductPetInfo> item2 in productPets)
		{
			item.PetGuid = item2.Value.petGuid;
			PetData petData = store.petDic.get_Item(item.PetGuid);
			if (petData != null)
			{
				item.PetId = petData.configId;
				list.Add(item);
			}
		}
		return list;
	}

	private int GetUnlockedPetStationedNum()
	{
		return TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
	}

	private void _InitFreeWorkPosId2UnlockCondition()
	{
		m_UIData.FreeWorkPosId2UnlockCondition = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
	}

	private void _CalcMaxFreeWorkNum()
	{
		m_UIData.MaxPetStationedNum = HomeUtil.GetRanchWorkingLimit();
	}
}

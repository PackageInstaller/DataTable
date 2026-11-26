using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pagePetDuelFormationNew")]
public class PagePetDuelFormationNew : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable, IPetDuelEditCoreHost, IPetDuelPetEditHostPage
{
	protected const string MODULE_PET_DUEL_PET_EDIT = "module_petDuelPetEdit";

	protected const string MODULE_PET_DUEL_PET_EDIT_NAME = "module_petDuelPetEditName";

	protected LDynamicModuleBinderWrap<string> m_modulePetDuelPetEditName;

	private const string SLOT_PET_EDIT = "root_petEditModule";

	private const string KEY_PET_EDIT_MODULE = "modulePetDuelPetEdit";

	private const string ASSET_PET_EDIT_MODULE = "UI/Pages/PetDuelOutside/modulePetDuelPetEdit";

	private const int FORMATION_TYPE_WORLD = 1;

	private const string INPUT_AREA_PET_LEFT = "petLeftArea";

	private const string INPUT_AREA_PET_RIGHT = "petRightArea";

	private PetDuelEditCore m_core;

	private TimerComponent m_timerComponent;

	private UIInputActionBinding m_gamepadAreaBinding;

	private int m_levelId;

	private PetDuelGameType m_gameMode = PetDuelGameType.Arena;

	private KiBoDuelStore.KiboDuelLevelType m_levelType;

	private bool m_dontBack2RootWhenClose;

	private LuaFunction m_closeCallback;

	private LuaFunction m_hideCallback;

	private LuaFunction m_setSelectTabIdCallback;

	private Action<bool> m_hideCallbackAction;

	private Action<int> m_setSelectTabIdAction;

	private ModulePetDuelPetEdit m_closeCheckModule;

	private LDynamicModule PetEditLdm
	{
		get
		{
			if (bind == null)
			{
				return null;
			}
			return bind.Get<LDynamicModule>("module_petDuelPetEdit");
		}
	}

	public PetDuelEditCore EditCore => m_core;

	public PetDuelPetEditContext PetEditContext { get; private set; }

	public Action<bool> HideCallback => m_hideCallbackAction;

	public Action<int> SetSelectTabIdCallBack => m_setSelectTabIdAction;

	public bool DontBack2RootWhenClose => m_dontBack2RootWhenClose;

	public int LevelId => m_levelId;

	public PetDuelGameType GameMode => m_gameMode;

	public int Mode => 0;

	public KiBoDuelStore.KiboDuelLevelType LevelType => m_levelType;

	public bool IsFailureJumpFormationLocked => false;

	public bool IsPlayingAnimation => false;

	public bool IsFormationPage => false;

	public bool IsSubFormation => true;

	public bool IsBind
	{
		get
		{
			if (bind != null)
			{
				return gameObject != null;
			}
			return false;
		}
	}

	public bool IsPetEditActive => false;

	public Action<CellIconPetDuelEntranceNew> OnClickPrepareFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickEditFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickRemoveFromFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolSelect => null;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolRemove => null;

	public bool HasArenaCostModule => false;

	public Animation CardListRootAnim => null;

	public RectTransform RectDrag => null;

	public RectTransform RectContent => null;

	public LGridView ScrollPetGrid => null;

	public CellIconPetDuelEntranceNew DragCardModule => null;

	public IModuleSortFilter SortFilterModule => null;

	public IPetDuelPetPropertyPanel PetPropertyPanel => null;

	public int RealIndex => 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePetDuelPetEditName = new LDynamicModuleBinderWrap<string>("module_petDuelPetEditName", bind);
	}

	public override void Created()
	{
		m_core = new PetDuelEditCore(this);
	}

	public bool Check(UIOptions options)
	{
		return !AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.KiboDuel, isRefuseReq: true);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ParseOptions(options);
		RegisterGamepadAreaCorrection();
		m_core.InitFormationDataOnly();
		PetEditContext = new PetDuelPetEditContext
		{
			IsPetEdit = true,
			SaveAndStay = true,
			PureUIHost = true,
			NoSaveConfirm = true
		};
		PetEditLdm?.AddToggleModuleDef("modulePetDuelPetEdit", "UI/Pages/PetDuelOutside/modulePetDuelPetEdit");
		ModulePetDuelPetEdit module = null;
		PetEditLdm?.SetCurrentModule(this, "modulePetDuelPetEdit", "UI/Pages/PetDuelOutside/modulePetDuelPetEdit", ELPrefabLoadType.ForceSync, (ModulePetDuelPetEdit m) =>
		{
			module = m;
		});
		if (module == null)
		{
			MJLog.LogError("PagePetDuelFormationNew 打开 modulePetDuelPetEdit 失败", ELogModule.KiboDuel);
		}
		CorrectGamepadAreaTargets();
		AzurWorld.HUDMgr.SetAllVisible(visible: false, name);
		UIManager.CloseCutin();
	}

	public override void OnShow()
	{
		base.OnShow();
		RegisterGamepadAreaCorrection();
		CorrectGamepadAreaTargets();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
	}

	public override void OnClose()
	{
		UnregisterGamepadAreaCorrection();
		base.OnClose();
		AzurWorld.HUDMgr.SetAllVisible(visible: true, name);
		if (m_closeCallback != null)
		{
			m_closeCallback.Action();
			m_closeCallback.Dispose();
			m_closeCallback = null;
		}
		DisposeOptionCallbacks();
		m_timerComponent?.ClearTimer();
		m_closeCheckModule = null;
	}

	public override void Destroy()
	{
		UnregisterGamepadAreaCorrection();
		m_core?.Dispose();
		m_core = null;
		DisposeOptionCallbacks();
		base.Destroy();
	}

	private void RegisterGamepadAreaCorrection()
	{
		if (!(m_gamepadAreaBinding == inputActionBinding))
		{
			UnregisterGamepadAreaCorrection();
			m_gamepadAreaBinding = inputActionBinding;
			if (m_gamepadAreaBinding != null)
			{
				m_gamepadAreaBinding.OnInitFinished += CorrectGamepadAreaTargets;
			}
		}
	}

	private void UnregisterGamepadAreaCorrection()
	{
		if (m_gamepadAreaBinding != null)
		{
			m_gamepadAreaBinding.OnInitFinished -= CorrectGamepadAreaTargets;
		}
		m_gamepadAreaBinding = null;
	}

	private void CorrectGamepadAreaTargets()
	{
		UIInputActionBinding uIInputActionBinding = GetPetEditModule()?.inputActionBinding;
		if (!(uIInputActionBinding == null))
		{
			CorrectGamepadAreaTarget(uIInputActionBinding, "petLeftArea", "petRightArea");
			CorrectGamepadAreaTarget(uIInputActionBinding, "petRightArea", "petLeftArea");
		}
	}

	private void CorrectGamepadAreaTarget(UIInputActionBinding moduleBinding, string sourceAreaName, string targetAreaName)
	{
		UIInputActionBinding.BindAreaConfig bindAreaConfig = moduleBinding.FindAreaByName(sourceAreaName);
		if (bindAreaConfig?.inputAreaBindConfigs == null)
		{
			return;
		}
		PageAreaState firstPageAreaStateBoundToModule = UIPageAreaStateMachine.instance.GetFirstPageAreaStateBoundToModule(name, moduleBinding.m_ModuleName, targetAreaName);
		if (firstPageAreaStateBoundToModule == null)
		{
			return;
		}
		UIInputActionBinding.InputAreaBindConfig[] inputAreaBindConfigs = bindAreaConfig.inputAreaBindConfigs;
		foreach (UIInputActionBinding.InputAreaBindConfig inputAreaBindConfig in inputAreaBindConfigs)
		{
			if (inputAreaBindConfig != null && inputAreaBindConfig.bindType == EInputAreaBindType.InputKey && !inputAreaBindConfig.isPop && !(inputAreaBindConfig.inputKeyTypeName != "EGamepadUI_Triangle") && !(inputAreaBindConfig.areaInfo == null) && !(inputAreaBindConfig.areaInfo.areaName != targetAreaName))
			{
				inputAreaBindConfig.areaInfo.runtimeAreaName = firstPageAreaStateBoundToModule.areaName;
			}
		}
	}

	private void ParseOptions(UIOptions uiOptions)
	{
		m_closeCallback = null;
		m_hideCallback = null;
		m_setSelectTabIdCallback = null;
		if (uiOptions is LuaUIOptions { table: not null, table: var table } luaUIOptions)
		{
			m_gameMode = ((!table.ContainsKey("gameMode")) ? PetDuelGameType.Arena : ((PetDuelGameType)luaUIOptions.Get<int>("gameMode")));
			m_levelId = (table.ContainsKey("levelId") ? luaUIOptions.Get<int>("levelId") : 0);
			m_dontBack2RootWhenClose = luaUIOptions.Get<bool>("dontBack2RootWhenClose");
			m_closeCallback = luaUIOptions.Get<LuaFunction>("callback");
			m_hideCallback = luaUIOptions.Get<LuaFunction>("setShowCallBack");
			m_setSelectTabIdCallback = luaUIOptions.Get<LuaFunction>("setSelectTabIdCallBack");
		}
		else
		{
			m_gameMode = PetDuelGameType.Arena;
			m_levelId = 0;
			m_dontBack2RootWhenClose = false;
		}
		if (m_levelId > 0)
		{
			if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(m_levelId))
			{
				m_levelType = (KiBoDuelStore.KiboDuelLevelType)TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_levelId).levelType;
			}
			else
			{
				MJLog.LogError("PagePetDuelFormationNew 关卡配置缺失, levelId: {0}", m_levelId, ELogModule.KiboDuel);
				m_levelType = KiBoDuelStore.KiboDuelLevelType.player;
			}
		}
		else
		{
			m_levelType = KiBoDuelStore.KiboDuelLevelType.player;
		}
		m_hideCallbackAction = ((m_hideCallback != null) ? new Action<bool>(InvokeHideCallback) : null);
		m_setSelectTabIdAction = ((m_setSelectTabIdCallback != null) ? new Action<int>(InvokeSetSelectTabIdCallback) : null);
	}

	private void InvokeHideCallback(bool isShow)
	{
		m_hideCallback?.Action(isShow);
	}

	private void InvokeSetSelectTabIdCallback(int tabType)
	{
		m_setSelectTabIdCallback?.Action(tabType);
	}

	private void DisposeOptionCallbacks()
	{
		if (m_hideCallback != null)
		{
			m_hideCallback.Dispose();
			m_hideCallback = null;
		}
		if (m_setSelectTabIdCallback != null)
		{
			m_setSelectTabIdCallback.Dispose();
			m_setSelectTabIdCallback = null;
		}
		m_hideCallbackAction = null;
		m_setSelectTabIdAction = null;
	}

	public void OnRefreshTopBar()
	{
		IntegrateModule_TopBar topBarModule = AzurWorld.IntegrateMgr.TopBarModule;
		topBarModule.SetTopBarCloseFunc(OnEsc);
		topBarModule.SetTopBarMainBtnFunc(BackToMainHandle);
		topBarModule.SetTopBarBackName(TDWordsTable.GetValue("ui_systemMessage_17"));
	}

	public void OnEsc()
	{
		ModulePetDuelPetEdit petEditModule = GetPetEditModule();
		if (petEditModule != null)
		{
			if (!petEditModule.TryClosePetDetail())
			{
				petEditModule.CancelEdit();
			}
		}
		else if (m_dontBack2RootWhenClose)
		{
			UIManager.Close(name);
		}
		else
		{
			UIManager.BackToRoot();
		}
	}

	private void BackToMainHandle()
	{
		UIManager.BackToRoot();
	}

	private ModulePetDuelPetEdit GetPetEditModule()
	{
		if (bind == null || gameObject == null)
		{
			return null;
		}
		LDynamicModule petEditLdm = PetEditLdm;
		if (petEditLdm == null || petEditLdm.currentModuleName != "modulePetDuelPetEdit")
		{
			return null;
		}
		return petEditLdm.GetCurrentUIModule() as ModulePetDuelPetEdit;
	}

	public void OnModuleEditExit(bool saved, int slotId)
	{
		if (slotId > 0)
		{
			m_core.SelectFormationSlotId = slotId;
		}
		if (m_dontBack2RootWhenClose)
		{
			UIManager.Close(name);
		}
		else
		{
			UIManager.BackToRoot();
		}
	}

	public bool closeCheck()
	{
		ModulePetDuelPetEdit petEditModule = GetPetEditModule();
		if (petEditModule == null)
		{
			return true;
		}
		if (petEditModule.GameMode == PetDuelGameType.Arena && petEditModule.CheckCostConditionExceeded())
		{
			m_closeCheckModule = petEditModule;
			petEditModule.EditCore.ShowCostConfirmTips(OnCloseCheckCostConfirm);
			return false;
		}
		return true;
	}

	private void OnCloseCheckCostConfirm()
	{
		ModulePetDuelPetEdit closeCheckModule = m_closeCheckModule;
		m_closeCheckModule = null;
		closeCheckModule?.EditCore.RevertArenaFormationSlotData(closeCheckModule.EditCore.SelectFormationSlotId);
		m_setSelectTabIdCallback?.Action(1);
	}

	public void AddTimerOnce(float delay, Action callback)
	{
		if (callback != null)
		{
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_timerComponent.AddTimerOnce((float _) =>
			{
				callback();
			}, delay);
		}
	}

	public int AddTimerRepeat(float interval, Action callback)
	{
		if (callback == null)
		{
			return -1;
		}
		if (m_timerComponent == null)
		{
			m_timerComponent = AddComponent<TimerComponent>();
		}
		return m_timerComponent.AddTimer((float _) =>
		{
			callback();
		}, interval);
	}

	public void RemoveTimer(int timerId)
	{
		m_timerComponent?.RemoveTimer(timerId);
	}

	public void SetFormationEditListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
	}

	public void SetFormationPrepareListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
	}

	public void RefreshFormationEditCells()
	{
	}

	public void SetPetPoolListData(List<CellIconPetDuelEntranceNewData> items)
	{
	}

	public void SetPetPoolFocusIndex(int focusIndex1Based)
	{
	}

	public void RefreshPetPoolCells()
	{
	}

	public void RefreshPoolSelectFrames(int selectSlotId)
	{
	}

	public CellIconPetDuelEntranceNew GetFormationEditCell(int index0Based)
	{
		return null;
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumFormationEditCells()
	{
		yield break;
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumPoolCells()
	{
		yield break;
	}

	public void SetArenaCostModuleActive(bool active)
	{
	}

	public int GetArenaCostCurNum()
	{
		return 0;
	}

	public void SetArenaCostCurNum(int num)
	{
	}

	public void SetSaveButtonStateByCost(bool costExceeded, string tip)
	{
	}

	public void SetCancelEditButtonActive(bool active)
	{
	}

	public void SetFormationSwitchButtonsActive(bool active)
	{
	}

	public void SetCurFormationName(string text)
	{
	}

	public void SetFilterToggleOn(bool on)
	{
	}

	public void SetPetGridSwitchButtonsActive(bool active)
	{
	}

	public void SetPetPoolEmptyState(bool hasPets)
	{
	}

	public void SetBlockClickWhenAnimation(bool active)
	{
	}

	public void InitPetBoxFilterModule(Action<int> onSelectCallback)
	{
	}

	public void PetBoxFilterChangeIndexOutside(int index)
	{
	}

	public IPetDuelPetPropertyPanel EnsurePetPropertyPanel()
	{
		return null;
	}

	public void ResetPetPropertyPanel()
	{
	}

	public void RefreshHeroShow(bool bSwitch)
	{
	}

	public void OnEditFormation(bool isEdit, bool noSave)
	{
	}

	public void RestoreTopBarCloseFunc()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
	}

	public void SetSnapToItemIndex(int index)
	{
	}

	public void ClearFilter()
	{
	}
}

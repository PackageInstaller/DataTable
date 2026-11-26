using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMountRoulette")]
public class PageMountRoulette : Page, IUpdateSystem, ICheckable
{
	protected const string ON_CLICK_MASK = "onClick_mask";

	protected const string ON_CLICK_EDIT = "onClick_edit";

	protected const string ACTIVE_SNACK_BAG = "active_snackBag";

	protected const string ON_UP_EDIT = "onUp_edit";

	protected const string TXT_ROULETTE_TITLE = "txt_rouletteTitle";

	protected const string RECT_TOP_TAB = "rect_topTab";

	protected const string RECT_ROULETTE = "rect_roulette";

	protected const string RECT_SNACK_BAG = "rect_snackBag";

	protected const string RECT_BTN_EDIT = "rect_btnEdit";

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LButtonBinderWrap<UnityAction> m_onClickEdit;

	protected GameObjectBinderWrapBool m_activeSnackBag;

	protected LButtonBinderWrap<UnityAction> m_onUpEdit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRouletteTitle;

	protected RectTransformBinderWrapVector2 m_rectTopTab;

	protected RectTransformBinderWrapVector2 m_rectRoulette;

	protected RectTransformBinderWrapVector2 m_rectSnackBag;

	protected RectTransformBinderWrapVector2 m_rectBtnEdit;

	protected const string MODULE_COMMON_TOP_TAB = "moduleCommonTopTab";

	protected const string MODULE_COMMON_ROULETTE = "moduleCommonRoulette";

	protected const string MODULE_MOUNT_SNACK_BAG = "ModuleMountSnackBag";

	protected const string ANI_PAGE_MOUNT_ROULETTE = "ani_pageMountRoulette";

	protected const string ANI_MODULE_MOUNT_ROULETTE = "ani_moduleMountRoulette";

	protected const string ANIM_BOARD = "anim_board";

	protected UIBinding m_moduleCommonTopTab;

	protected UIBinding m_moduleCommonRoulette;

	protected UIBinding m_moduleMountSnackBag;

	protected Animation m_aniPageMountRoulette;

	protected Animation m_aniModuleMountRoulette;

	protected Animation m_animBoard;

	private EMountType mCurSelectMountType;

	private ModuleMountRoulette m_rouletteModule;

	private ModuleMountSnackBag m_mountSnackBagModule;

	private ModuleCommonTab_Lua m_commonTabModule;

	private bool m_isPause;

	private LuaFunction m_luaSetDataRoulette;

	private LuaFunction m_luaUpdate;

	private LuaFunction m_luaRefreshMount;

	private LuaFunction m_luaTopTabInitData;

	private LuaFunction m_luaGetSelectIndex;

	private LuaFunction m_luaDetermineRouletteTarget;

	private int m_lastSelectIdx;

	private bool m_isSelecting;

	private bool m_openByGamepadGuide;

	private int m_guideGamepadTargetIndex = -1;

	private const string GUIDE_ROULETTE_INDEX = "rouletteIndex";

	private const string GUIDE_SWITCH_NAME = "rouletteSwitchName";

	private const string GUIDE_SELECT_NOTICE = "ui_gamepad_guide_roulette_select_notice";

	private bool m_suppressStrayClick;

	private string m_WordKey_MountTypeKibo = "MountTypeName_Kibo";

	private string m_WordKey_MountTypeVehicle = "MountTypeName_Vehicle";

	private bool mHasInitSwitchTab;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTopTab = bind.GetComponent<UIBinding>("moduleCommonTopTab");
		m_moduleCommonRoulette = bind.GetComponent<UIBinding>("moduleCommonRoulette");
		m_moduleMountSnackBag = bind.GetComponent<UIBinding>("ModuleMountSnackBag");
		m_aniPageMountRoulette = bind.GetComponent<Animation>("ani_pageMountRoulette");
		m_aniModuleMountRoulette = bind.GetComponent<Animation>("ani_moduleMountRoulette");
		m_animBoard = bind.GetComponent<Animation>("anim_board");
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickEdit = new LButtonBinderWrap<UnityAction>("onClick_edit", bind);
		m_activeSnackBag = new GameObjectBinderWrapBool("active_snackBag", bind);
		m_onUpEdit = new LButtonBinderWrap<UnityAction>("onUp_edit", bind);
		m_txtRouletteTitle = new LTextMeshProUGUIBinderWrap<string>("txt_rouletteTitle", bind);
		m_rectTopTab = new RectTransformBinderWrapVector2("rect_topTab", bind);
		m_rectRoulette = new RectTransformBinderWrapVector2("rect_roulette", bind);
		m_rectSnackBag = new RectTransformBinderWrapVector2("rect_snackBag", bind);
		m_rectBtnEdit = new RectTransformBinderWrapVector2("rect_btnEdit", bind);
	}

	public bool Check(UIOptions options)
	{
		if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10) && !AzurWorld.FeatureControlMgr.CheckFunctionDisable(10) && StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(101) && !AzurWorld.FeatureControlMgr.CheckFunctionDisable(101) && !Macro.NotAllowMountRoulette)
		{
			return AzurWorld.PlayableUnitMgr.IsPlayableAllowMount();
		}
		return false;
	}

	public override void Created()
	{
		m_onClickMask.Add = OnClickMask;
		m_onClickEdit.Add = OnClickEdit;
		m_rouletteModule = AddModule<ModuleMountRoulette, GameObject>(this, m_moduleCommonRoulette.gameObject);
		m_mountSnackBagModule = AddModule<ModuleMountSnackBag, GameObject>(this, m_moduleMountSnackBag.gameObject);
		m_commonTabModule = AddModule<ModuleCommonTab_Lua, GameObject>(this, m_moduleCommonTopTab.gameObject);
		SetupEmitMethods();
		CacheLuaFunctions();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_suppressStrayClick = IsPointerHeld();
		m_rouletteModule?.OnOpen();
		m_mountSnackBagModule.Init(enableButton: true);
		InitRouletteModule();
		InitTopTab();
		m_aniModuleMountRoulette.Play("anim_mountwheel_in");
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnKeyEventEdit);
		UpdateTitleText("ui_controller_roulette_title_select");
		RefreshGamePadVisible();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
	}

	public override void OnClose()
	{
		m_rouletteModule?.OnClose();
		m_onClickMask.Remove = OnClickMask;
		m_onClickEdit.Remove = OnClickEdit;
		m_luaSetDataRoulette?.Dispose();
		m_luaSetDataRoulette = null;
		m_luaUpdate?.Dispose();
		m_luaUpdate = null;
		m_luaRefreshMount?.Dispose();
		m_luaRefreshMount = null;
		m_rouletteModule = null;
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnKeyEventEdit);
		m_luaGetSelectIndex?.Dispose();
		m_luaGetSelectIndex = null;
		m_luaDetermineRouletteTarget?.Dispose();
		m_luaDetermineRouletteTarget = null;
		if (m_openByGamepadGuide)
		{
			m_guideGamepadTargetIndex = -1;
		}
		RemoveListeners();
		base.OnClose();
		if (!UIManager.IsPageShowed("pageControllerRouletteSwitcher"))
		{
			UIManager.RecoverMainCityPage();
		}
	}

	public void OnUpdate(float time)
	{
		if (m_isPause || !isShowed || UIManager.GetTopPage(EUIGroup.Stack) != this)
		{
			m_isSelecting = false;
			return;
		}
		m_luaUpdate?.Action(m_rouletteModule.scriptObject);
		if (InputManager.IsEnableGamePad)
		{
			m_lastSelectIdx = m_luaGetSelectIndex?.Func<LuaTable, int>(m_rouletteModule.scriptObject) ?? 0;
		}
	}

	private void SetupEmitMethods()
	{
		if (m_rouletteModule?.scriptObject != null)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set<string, Action<object, int>>("onClick_empty", (object parent, int index) =>
			{
				OnClickEmpty(index);
			});
			luaTable.Set<string, Action<object>>("onClick_inMounting", (object parent) =>
			{
				OnClickInMounting();
			});
			luaTable.Set<string, Action<object, int>>("onClick_equipped", (object parent, int index) =>
			{
				OnClickEquipped();
			});
			luaTable.Set<string, Action<object, int>>("onClick_notEquipped", (object parent, int index) =>
			{
				OnClickNotEquipped(index);
			});
			m_rouletteModule.scriptObject.Set("emitMethods", luaTable);
		}
	}

	private void CacheLuaFunctions()
	{
		if (m_rouletteModule?.scriptObject != null)
		{
			m_luaSetDataRoulette = m_rouletteModule.scriptObject.Get<LuaFunction>("setData_roulette");
			m_luaUpdate = m_rouletteModule.scriptObject.Get<LuaFunction>("update");
			m_luaTopTabInitData = m_commonTabModule.scriptObject.Get<LuaFunction>("initData");
			m_luaGetSelectIndex = m_rouletteModule.scriptObject.Get<LuaFunction>("getSelectIndex");
			m_luaDetermineRouletteTarget = m_rouletteModule.scriptObject.Get<LuaFunction>("determineRouletteTarget");
			m_luaRefreshMount = m_rouletteModule.scriptObject.Get<LuaFunction>("RefreshMount");
		}
	}

	public override void SetOptions(UIOptions uioptions)
	{
		base.SetOptions(uioptions);
		if (uioptions is CommonUIOptions<int, bool, int, UIOptions> commonUIOptions)
		{
			m_guideGamepadTargetIndex = commonUIOptions.value3;
			m_openByGamepadGuide = m_guideGamepadTargetIndex > 0;
		}
	}

	private void InitTopTab()
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		LuaTable luaTable = luaEnv.NewTable();
		LuaTable luaTable2 = luaEnv.NewTable();
		luaTable2.Set("id", 1);
		luaTable2.Set("name", TDWordsTable.GetValue(m_WordKey_MountTypeKibo));
		luaTable.Set(1, luaTable2);
		LuaTable luaTable3 = luaEnv.NewTable();
		luaTable3.Set("id", 2);
		luaTable3.Set("name", TDWordsTable.GetValue(m_WordKey_MountTypeVehicle));
		luaTable.Set(2, luaTable3);
		int a = 1;
		if (AzurWorld.mountMgr.GetEquipMountType() == EMountType.Vehicle)
		{
			a = 2;
		}
		m_luaTopTabInitData?.Action<LuaTable, LuaTable, Action<int>, int>(m_commonTabModule.scriptObject, luaTable, (int tabId) =>
		{
			OnTabChanged(tabId);
		}, a);
	}

	private void OnTabChanged(int tabId)
	{
		switch (tabId)
		{
		case 1:
			OnClickTabKibo();
			if (mHasInitSwitchTab)
			{
				m_animBoard.Play("anim_mountwheel_switchL");
				GameAudioManager.PlaySound("Play_SFX_System_UI_General_Tab_Click_L1");
			}
			break;
		case 2:
			OnClickTabVehicle();
			if (mHasInitSwitchTab)
			{
				m_animBoard.Play("anim_mountwheel_switchR");
				GameAudioManager.PlaySound("Play_SFX_System_UI_General_Tab_Click_L1");
			}
			break;
		}
		mHasInitSwitchTab = true;
	}

	private void InitRouletteModule()
	{
		m_luaSetDataRoulette?.Action(m_rouletteModule.scriptObject, (int)mCurSelectMountType);
	}

	private void OnClickTabKibo()
	{
		mCurSelectMountType = EMountType.Kibo;
		SwitchRouletteContent(mCurSelectMountType);
		m_activeSnackBag.Value = true;
	}

	private void OnClickTabVehicle()
	{
		mCurSelectMountType = EMountType.Vehicle;
		SwitchRouletteContent(mCurSelectMountType);
		m_activeSnackBag.Value = false;
	}

	private void SwitchRouletteContent(EMountType type)
	{
		if (type != EMountType.Kibo)
		{
			_ = 1;
		}
		m_luaRefreshMount?.Action(m_rouletteModule.scriptObject, (int)type);
	}

	private void OnClickMask()
	{
		if (!ConsumeStrayClick())
		{
			UIManager.Close(name);
		}
	}

	private void OnClickFeed()
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_cookingHungry_08"));
	}

	private void OnClickEdit()
	{
		if (!ConsumeStrayClick())
		{
			EnterEditPage();
		}
	}

	private void EnterEditPage(int assignedIndex = 0)
	{
		if (LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle"))
		{
			WorldAdapter.ShowFlyMsg(LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1018));
			return;
		}
		m_isPause = true;
		m_aniPageMountRoulette.Stop();
		m_aniPageMountRoulette.Play("anim_mountwheel_hide");
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		if (!InputManager.IsEnableGamePad || m_openByGamepadGuide)
		{
			luaOptions.Set<string, Action>("callback", _OnEditPageClosed);
		}
		luaOptions.Set("mountType", (int)mCurSelectMountType);
		if (assignedIndex != 0)
		{
			luaOptions.Set("assignedIndex", assignedIndex);
		}
		UIManager.Open("pageMountEditRoulette", luaOptions);
	}

	private void _OnEditPageClosed()
	{
		m_isPause = false;
		m_aniPageMountRoulette.Stop();
		m_aniPageMountRoulette.Play("anim_mountwheel_show");
	}

	private static bool IsPointerHeld()
	{
		if (Input.touchCount <= 0)
		{
			return Input.GetMouseButton(0);
		}
		return true;
	}

	private bool ConsumeStrayClick()
	{
		if (!m_suppressStrayClick)
		{
			return false;
		}
		m_suppressStrayClick = false;
		return true;
	}

	private void OnClickEmpty(int index)
	{
		EnterEditPage(index);
	}

	private void OnClickInMounting()
	{
		UIManager.Close(name, null, () =>
		{
			AzurWorld.mountMgr.ReqLeaveMount();
		});
	}

	private void OnClickEquipped()
	{
		if (CanRideMountInCurrentScene())
		{
			UIManager.Close(name);
			AzurWorld.mountMgr.ReqRideMountFromUI(AzurWorld.mountMgr.GetEquipMountId());
		}
	}

	private void OnClickNotEquipped(int index)
	{
		Dictionary<uint, ulong> mountRouletteData = AzurWorld.mountMgr.GetMountRouletteData(mCurSelectMountType);
		if (mountRouletteData != null && mountRouletteData.ContainsKey((uint)index) && CanRideMountInCurrentScene())
		{
			UIManager.Close(name);
			AzurWorld.mountMgr.ReqRideMountFromUI(mountRouletteData.get_Item((uint)index));
		}
	}

	private static bool CanRideMountInCurrentScene()
	{
		if (AzurWorld.proxyCenter?.curProxy?.proxyType == EWorldType.Abyss || !MountUtil.CheckSceneCanMount())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
			return false;
		}
		return true;
	}

	private void OnKeyEventEdit(bool isPress)
	{
		if (isPress && !m_isPause && isShowed && UIManager.GetTopPage(EUIGroup.Stack) == this)
		{
			OnClickEdit();
		}
	}

	private void OnRStickMove(Vector2 axis)
	{
		if (m_isPause || !isShowed || UIManager.GetTopPage(EUIGroup.Stack) != this)
		{
			m_isSelecting = false;
			return;
		}
		bool flag = axis.x == 0f && axis.y == 0f;
		if (!m_isSelecting && !flag)
		{
			m_isSelecting = true;
			UpdateTitleText("ui_controller_roulette_title_confirm");
		}
		else if (m_isSelecting & flag)
		{
			UpdateTitleText("ui_controller_roulette_title_select");
			if (m_openByGamepadGuide && m_guideGamepadTargetIndex != m_lastSelectIdx)
			{
				WorldAdapter.ShowFlyMsg("ui_gamepad_guide_roulette_select_notice", isWordsKey: true);
			}
			else
			{
				m_luaDetermineRouletteTarget?.Action(m_rouletteModule.scriptObject, m_lastSelectIdx);
				ExternalManager.DispatchEvent(EExternalEventType.GuideGamepadRouletteSelect);
			}
			m_isSelecting = false;
		}
	}

	private void UpdateTitleText(string key)
	{
		m_txtRouletteTitle.Value = ControllerRouletteCommon.GetText(key);
	}

	private void RefreshGamePadVisible()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_rectTopTab.Value = new Vector2(0f, 484.9f);
			m_rectRoulette.Value = new Vector2(0f, 36f);
			m_rectSnackBag.Value = new Vector2(-540.5f, -168.8f);
			m_rectBtnEdit.Value = new Vector2(2.3f, 42.1f);
		}
		else
		{
			m_rectTopTab.Value = new Vector2(0f, 414f);
			m_rectRoulette.Value = new Vector2(0f, 40f);
			m_rectSnackBag.Value = new Vector2(-540.5f, -244.8f);
			m_rectBtnEdit.Value = new Vector2(2.3f, 40f);
		}
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshGamePadVisible();
	}
}

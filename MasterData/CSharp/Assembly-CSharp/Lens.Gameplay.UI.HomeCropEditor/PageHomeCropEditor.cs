using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI.HomeCropEditor;

[CSPage("PageHomeCropEditor")]
public class PageHomeCropEditor : Page, IEscSystem, IUISystem
{
	public enum EHomeFieldEditorType
	{
		NONE,
		PLOWING,
		RETURN
	}

	private const string BTN_CLOSE = "btn_close";

	private const string CUS_JOYSTICK = "joystick";

	private const string BTN_JUMP = "btn_jump";

	private const string BTN_DODGE = "btn_dodge";

	private const string BTN_COUNTER = "btn_counter";

	private const string BTN_PLOWING = "btn_plowing";

	private const string BTN_RETURN = "btn_return";

	private const string TRAN_RETURN_HIDE = "tran_return_hide";

	private const string TRAN_RETURN_SHOW = "tran_return_show";

	private const string TRAN_PLOWING_HIDE = "tran_plowing_hide";

	private const string TRAN_PLOWING_SHOW = "tran_plowing_show";

	private const string TRAN_MOVE_BLOCK = "tran_moveBlock";

	private const string TRAN_TIP = "tran_tip";

	private const string TRAN_PC = "tran_pc";

	private const string TRAN_MOBILE = "tran_mobile";

	private const string TXT_TIP = "txt_tip";

	private const string TGLG_ADSORB = "tglg_adsorb";

	private const string ANIM_TRAN_MOBILE = "anim_tran_mobile";

	private LJoystick m_Joystick;

	private LTextMeshProUGUI m_TxtTip;

	private RectTransform m_TranPlowingShow;

	private RectTransform m_TranPlowingHide;

	private RectTransform m_TranReturnShow;

	private RectTransform m_TranReturnHide;

	private RectTransform m_TranMoveBlock;

	private RectTransform m_TranTip;

	private RectTransform m_TranPc;

	private RectTransform m_TranMobile;

	private LButton m_BtnClose;

	private LButton m_BtnReturn;

	private LButton m_BtnPlowing;

	private LButton m_BtnJump;

	private LButton m_BtnDodge;

	private LButton m_BtnCounter;

	private LJoystick m_oldJoyStick;

	private LToggleGroup m_TglgAdsorb;

	private Animation m_anim_tran_mobile;

	private ModuleCropFieldBar m_moduleCropFieldBar;

	private uint m_buildId;

	private uint m_lastUpdateBuildId;

	private uint m_curBlockId;

	private HomeBuildBlock m_homeBlock;

	private HomeModule_Block m_moduleBlock;

	private EHomeFieldEditorType m_EditorType;

	private float m_TimerCheck;

	private TimerComponent m_TimerComponent;

	private SkillCdTimer skillCDTimer = new SkillCdTimer();

	public bool isRetireFarmLandSystemOpen => AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(157);

	private new void BindComponent()
	{
		m_TxtTip = bind.GetComponent<LTextMeshProUGUI>("txt_tip");
		m_TranPlowingShow = bind.GetComponent<RectTransform>("tran_plowing_show");
		m_TranPlowingHide = bind.GetComponent<RectTransform>("tran_plowing_hide");
		m_TranReturnShow = bind.GetComponent<RectTransform>("tran_return_show");
		m_TranReturnHide = bind.GetComponent<RectTransform>("tran_return_hide");
		m_TranMoveBlock = bind.GetComponent<RectTransform>("tran_moveBlock");
		m_TranTip = bind.GetComponent<RectTransform>("tran_tip");
		m_TranPc = bind.GetComponent<RectTransform>("tran_pc");
		m_TranMobile = bind.GetComponent<RectTransform>("tran_mobile");
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		m_BtnJump = bind.GetComponent<LButton>("btn_jump");
		m_BtnDodge = bind.GetComponent<LButton>("btn_dodge");
		m_BtnCounter = bind.GetComponent<LButton>("btn_counter");
		m_BtnReturn = bind.GetComponent<LButton>("btn_return");
		m_BtnPlowing = bind.GetComponent<LButton>("btn_plowing");
		m_Joystick = bind.GetComponent<LJoystick>("joystick");
		m_TglgAdsorb = bind.GetComponent<LToggleGroup>("tglg_adsorb");
		m_anim_tran_mobile = bind.GetComponent<Animation>("anim_tran_mobile");
		m_moduleCropFieldBar = AddModuleMulti<ModuleCropFieldBar, GameObject>(this, bind.GetComponent<UIBinding>("moduleCropFieldBar").gameObject);
		m_TimerComponent = AddComponent<TimerComponent>();
		m_BtnClose.onClick.AddListener(OnEventBtnClose);
		m_BtnPlowing.onClick.AddListener(OnEventBtnPlowing);
		m_BtnReturn.onClick.AddListener(OnEventBtnReturning);
		m_BtnJump.onDown.AddListener(OnEventBtnJump);
		m_TglgAdsorb.onValueChanged.AddListener(OnEventTglGroupAdsorb);
	}

	public override void Created()
	{
		BindComponent();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			AddModule<ModuleBattleDodgeSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		}
		else
		{
			AddModule<ModuleBattleDodgeSkillBtnMobile, GameObject>(this, m_BtnDodge.gameObject);
			AddModule<ModuleBattleCountermeasuresSkillBtnMobile, GameObject>(this, m_BtnCounter.gameObject);
		}
		m_buildId = HomeConst.HomeBuildIdOfDryFarmLand;
		m_lastUpdateBuildId = 0u;
		m_moduleCropFieldBar.SetClickCellCropFieldBarCallback(OnClickCellCropFieldBar);
		BindTimer();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.HomeMgr.OnEnterBuildEditorModel();
		AzurWorld.HomeMgr.OnSetPlayerIgnoreMoveSlide(ignoreMoveSlide: true);
		m_moduleBlock = AzurWorld.HomeMgr.BlockModule;
		OnInitPlatform();
		m_TranTip.gameObject.SetActive(value: true);
		OnRefreshView();
	}

	public override void OnClose()
	{
		skillCDTimer.StopTimer();
		base.OnClose();
		m_Joystick.ResetState();
		AzurWorld.HomeMgr.OnSetPlayerIgnoreMoveSlide(ignoreMoveSlide: false);
		if ((object)m_oldJoyStick != null)
		{
			JoystickManager.SetPlayerJoystick(m_oldJoyStick);
			m_oldJoyStick = null;
		}
		AzurWorld.HomeMgr.BlockModule.SetEditBuild(null);
		AzurWorld.HomeMgr.BlockModule.BlockEditor.OnExitEditor();
		m_buildId = 0u;
		m_lastUpdateBuildId = 0u;
		AzurWorld.HomeMgr.InteractModule.targetPlowFieldTypeId = -1;
		AzurWorld.HomeMgr.SetFocusBlock(0u);
		m_curBlockId = 0u;
		AzurWorld.HomeMgr.OnExitBuildEditorModel();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorPlace, OnEventKeyCodeF);
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorReturn, OnEventKeyCodeR);
			InputManager.RemoveKeyListener(EInputKeyType.EHomeEditorFarmlandEffectTip, OnEventKeyCodeY);
			InputManager.RemoveKeyListener(EInputKeyType.EHomeEditorToggleAdsorb, OnEventToggleAdsorb);
			UIPageAreaStateMachine.instance.RemoveKeyListenerDeferred(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
			ShortcutGuidePcManager.ShowSingleShortcut(8, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(9, isAdd: false, isGray: false);
			RefreshLeaveShortcut(isActive: false);
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		}
		else if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorPlace, OnEventKeyCodeF);
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorReturn, OnEventKeyCodeR);
			InputManager.RemoveKeyListener(EInputKeyType.EHomeEditorToggleAdsorb, OnEventToggleAdsorb);
			UIPageAreaStateMachine.instance.RemoveKeyListenerDeferred(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			m_BtnPlowing?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomeEditorPlace);
			m_BtnReturn?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomeEditorReturn);
			m_BtnJump?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
			m_BtnClose?.UnbindInputKeyToSimulateClick(EInputKeyType.EGamepadUI_Option);
		}
		m_TimerComponent.ClearTimer();
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildRefresh);
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.ExitHomeEditor);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_TglgAdsorb.selected = (AzurWorld.HomeMgr.IsOpenFieldAdsorb ? 1 : 0);
		m_TimerCheck = 0f;
		OnRefreshTipInfo();
		OnUpdateBlockGrid();
		OnUpdateTip(0f);
		m_TimerComponent.AddTimer("CropEditorUpdate", OnUpdateTip, 0.25f);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		CheckIfEnableRetireFarmLand();
		skillCDTimer.StartTimer();
	}

	private void OnInitPlatform()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_TranPc.gameObject.SetActive(value: true);
			m_TranMobile.gameObject.SetActive(value: false);
			m_TranMoveBlock.gameObject.SetActive(value: false);
			m_BtnClose.gameObject.SetActive(value: false);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorPlace, OnEventKeyCodeF);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorReturn, OnEventKeyCodeR);
			InputManager.AddKeyListener(EInputKeyType.EHomeEditorToggleAdsorb, OnEventToggleAdsorb);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
			ShortcutGuidePcManager.ShowSingleShortcut(8, isAdd: true, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(9, isAdd: true, isGray: false);
			RefreshLeaveShortcut(isActive: true);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "PageHomeCropEditor_ToggleAdsorb", 4, m_TglgAdsorb.transform as RectTransform, new Vector3(-230f, 0f, 0f), 1f, LuaCallMode.Self);
		}
		else
		{
			if (AppConfigManager.IsMobilePlatformForGamepad)
			{
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorPlace, OnEventKeyCodeF);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorReturn, OnEventKeyCodeR);
				InputManager.AddKeyListener(EInputKeyType.EHomeEditorToggleAdsorb, OnEventToggleAdsorb);
				UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "PageHomeCropEditor_ToggleAdsorb", 5, m_TglgAdsorb.transform as RectTransform, new Vector3(-380f, 0f, 0f), 1.2f, LuaCallMode.Self);
				m_BtnPlowing?.BindInputKeyToSimulateClick(EInputKeyType.EHomeEditorPlace);
				m_BtnReturn?.BindInputKeyToSimulateClick(EInputKeyType.EHomeEditorReturn);
				m_BtnJump?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
				m_BtnClose?.BindInputKeyToSimulateClick(EInputKeyType.EGamepadUI_Option);
			}
			m_TranPc.gameObject.SetActive(value: false);
			m_TranMobile.gameObject.SetActive(value: true);
			m_TranMoveBlock.gameObject.SetActive(value: true);
			m_BtnClose.gameObject.SetActive(value: true);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnShow()
	{
		base.OnShow();
		OnSetJoyStick();
		OnRefreshView();
	}

	private void OnUpdateTip(float time)
	{
		if (!isHidden)
		{
			OnUpdateBlockGrid();
			if (m_homeBlock != null)
			{
				m_TimerCheck = 0f;
			}
			else
			{
				m_TimerCheck += time;
			}
			if (m_TimerCheck >= 5f)
			{
				CommonLeave();
			}
			OnRefreshTipInfo();
			OnRefreshInteractionField();
			OnRefreshView();
		}
	}

	private void OnRefreshTipInfo()
	{
		if (m_TimerCheck > 0f)
		{
			m_TranTip.gameObject.SetActive(value: true);
			m_TxtTip.text = TDWordsTable.Get("notice_home_arrange_tip_6", Mathf.Floor(5f - m_TimerCheck));
		}
		else
		{
			m_TranTip.gameObject.SetActive(value: false);
		}
	}

	private void OnRefreshInteractionField()
	{
		m_EditorType = EHomeFieldEditorType.NONE;
		if (m_homeBlock == null)
		{
			return;
		}
		BaseHomeBuild currEditBuild = AzurWorld.HomeMgr.BlockModule.currEditBuild;
		if (currEditBuild == null)
		{
			return;
		}
		List<BaseHomeBuild> list = AzurCollectionPool<List<BaseHomeBuild>, BaseHomeBuild>.Get();
		list.Clear();
		BaseHomeBuild baseHomeBuild = null;
		foreach (BaseHomeBuild item in AzurWorld.HomeMgr.BuildModule.OnGetBuildList())
		{
			if (item.GetHomeBuildData().IsFieldBuild())
			{
				if (HomeUtil.CheckBuildCompletelyOverlap(currEditBuild, item))
				{
					baseHomeBuild = item;
					break;
				}
				if (HomeUtil.CheckBuildOverlap(currEditBuild, item))
				{
					list.Add(item);
				}
			}
		}
		if (baseHomeBuild != null)
		{
			AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid = baseHomeBuild.guid;
			m_EditorType = EHomeFieldEditorType.RETURN;
		}
		else if (list.Count > 0)
		{
			AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid = list.get_Item(0).guid;
			m_EditorType = EHomeFieldEditorType.RETURN;
		}
		if (m_EditorType == EHomeFieldEditorType.NONE)
		{
			Vector2 gridPos = HomeUtil.GridId2Pos(currEditBuild.gridId);
			if (HomeUtil.GetHomeBuildPutStateByGridInfoWhilePut(m_homeBlock, gridPos, new Vector2(2f, 2f)) == HomeBuildPutState.SUCCESS)
			{
				m_EditorType = EHomeFieldEditorType.PLOWING;
			}
		}
		uint buildSelectGuid = ((m_EditorType == EHomeFieldEditorType.RETURN) ? AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid : 0u);
		AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid = buildSelectGuid;
		if (m_EditorType == EHomeFieldEditorType.PLOWING && AzurWorld.HomeMgr.IsOpenFieldAdsorb)
		{
			List<uint> list2 = AzurCollectionPool<List<uint>, uint>.Get();
			list2.Clear();
			foreach (BaseHomeBuild item2 in AzurWorld.HomeMgr.BuildModule.OnGetBuildList())
			{
				if (item2.HomeBuildGroupType == EHomeBuildGroupType.DRY_FARMLAND)
				{
					(item2 as HomeCropBuild).OnGetNearFourGrid(ref list2);
				}
			}
			List<Vector2> list3 = AzurCollectionPool<List<Vector2>, Vector2>.Get();
			list3.Clear();
			Vector2 vector = OnGetPlayGridPos();
			Vector2 size = currEditBuild.GetSize();
			for (int i = 0; i < list2.Count; i++)
			{
				Vector2 vector2 = HomeUtil.GridId2Pos(list2.get_Item(i));
				if (HomeUtil.GetHomeBuildPutStateByGridInfoWhilePut(m_homeBlock, vector2, new Vector2(2f, 2f)) == HomeBuildPutState.SUCCESS && HomeUtil.CheckAABBOverlap(vector2, vector2 + size, vector, vector + size))
				{
					if (vector2 == vector)
					{
						list3.Insert(0, vector2);
						break;
					}
					list3.Add(vector2);
				}
			}
			if (list3.Count > 0)
			{
				currEditBuild.IsCustomPosModel = true;
				currEditBuild.SetLocate(list3.get_Item(0), currEditBuild.rotId);
			}
			else
			{
				currEditBuild.IsCustomPosModel = false;
			}
			AzurCollectionPool<List<Vector2>, Vector2>.Release(list3);
			AzurCollectionPool<List<uint>, uint>.Release(list2);
		}
		else
		{
			currEditBuild.IsCustomPosModel = false;
		}
		AzurCollectionPool<List<BaseHomeBuild>, BaseHomeBuild>.Release(list);
	}

	private Vector2 OnGetPlayGridPos()
	{
		if (m_homeBlock == null)
		{
			return Vector2.zero;
		}
		BaseHomeBuild currEditBuild = AzurWorld.HomeMgr.BlockModule.currEditBuild;
		if (currEditBuild == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = currEditBuild.GetSize() / 2f;
		Vector2 vector2 = HomeUtil.OnGetPlayerGridPos() - vector;
		return new Vector2(math.round(vector2.x), math.round(vector2.y));
	}

	public override void OnHide()
	{
	}

	private void OnRefreshView()
	{
		AzurWorld.HomeMgr.OnGetMaxNumFieldNum();
		StoreManager.GetStore<HomeStore>().GetBuildNumOfPlow();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShortcutGuidePcManager.SetShortcutActive(8, m_EditorType == EHomeFieldEditorType.PLOWING);
			ShortcutGuidePcManager.SetShortcutActive(9, m_EditorType == EHomeFieldEditorType.RETURN && isRetireFarmLandSystemOpen);
			return;
		}
		m_TranPlowingShow.gameObject.SetActive(m_EditorType == EHomeFieldEditorType.PLOWING);
		m_TranPlowingHide.gameObject.SetActive(m_EditorType != EHomeFieldEditorType.PLOWING);
		m_TranReturnShow.gameObject.SetActive(m_EditorType == EHomeFieldEditorType.RETURN);
		m_TranReturnHide.gameObject.SetActive(m_EditorType != EHomeFieldEditorType.RETURN);
	}

	private void OnUpdateBlockGrid()
	{
		AzurWorld.HomeMgr.BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		uint curBlockId = m_curBlockId;
		m_curBlockId = blockId;
		if (blockId != curBlockId || m_lastUpdateBuildId != m_buildId)
		{
			if (blockId == 0)
			{
				AzurWorld.HomeMgr.SetFocusBlock(0u);
				AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid = 0u;
				m_homeBlock = null;
			}
			else
			{
				m_homeBlock = AzurWorld.HomeMgr.BlockModule.GetHomeBlock(blockId) as HomeBuildBlock;
				AzurWorld.HomeMgr.SetFocusBlock(m_curBlockId);
				OnEditEntity();
				m_lastUpdateBuildId = m_buildId;
			}
		}
	}

	private void OnSetJoyStick()
	{
		if (!AppConfigManager.IsPcPlatformForUI && (object)m_oldJoyStick == null)
		{
			m_oldJoyStick = JoystickManager.GetPlayerJoystick();
			JoystickManager.SetPlayerJoystick(m_Joystick);
		}
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			CommonLeave();
		}
	}

	private void CommonLeave()
	{
		UIManager.Close(name);
	}

	private void OnEditEntity()
	{
		if (m_homeBlock == null)
		{
			return;
		}
		BaseHomeBuild defaultEditBuild = m_moduleBlock.DefaultEditBuild;
		if (defaultEditBuild != null)
		{
			defaultEditBuild.buildId = m_buildId;
			_ = $"[家园种田交互] 编辑建筑buildId: {defaultEditBuild.buildId}";
			Vector3 eulerAngles = CameraManager.mainCamera.transform.eulerAngles;
			defaultEditBuild.SetLocate(Vector2.zero, (uint)(Mathf.Floor((eulerAngles.y + 45f) % 360f / 90f) + 2f) % 4);
			m_moduleBlock.SetEditBuild(defaultEditBuild);
			BaseHomeBuild currEditBuild = m_moduleBlock.currEditBuild;
			if (currEditBuild != null)
			{
				currEditBuild.IsCustomPosModel = false;
			}
		}
	}

	private void OnClickCellCropFieldBar(uint buildId)
	{
		m_buildId = buildId;
	}

	private void OnEventTglGroupAdsorb(int index)
	{
		AzurWorld.HomeMgr.IsOpenFieldAdsorb = index == 1;
	}

	private void OnEventBtnClose()
	{
		m_anim_tran_mobile.Play("anim_cropeditor_tranmobile_out");
		m_TimerComponent.AddTimerOnce("pageCloseTimer", (float deltaTime) =>
		{
			UIManager.Close(name);
		}, 0.2f);
	}

	private void OnEventBtnPlowing()
	{
		if (m_homeBlock == null)
		{
			return;
		}
		BaseHomeBuild defaultEditBuild = m_moduleBlock.DefaultEditBuild;
		if (defaultEditBuild == null)
		{
			return;
		}
		int num = -1;
		foreach (KeyValuePair<int, TDHomeFieldtype> item in TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance())
		{
			int key = item.Key;
			if (item.Value.homeBuildingId == m_buildId)
			{
				num = key;
			}
		}
		if (num == -1)
		{
			MJLog.LogError($"[家园种植] 耕田失败，未找到对应的fieldType，buildId: {m_buildId}", ELogModule.Home);
			return;
		}
		AzurWorld.HomeMgr.InteractModule.targetPlowFieldTypeId = num;
		int maxBuildNumById = AzurWorld.HomeMgr.GetMaxBuildNumById((int)m_buildId);
		if (StoreManager.GetStore<HomeStore>().GetBuildNumById((int)m_buildId) >= maxBuildNumById)
		{
			string data = TDWordsTable.Get("notice_home_farmland_reachlimit", TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_buildId).name);
			AzurWorld.FlymsgManager.ShowNormalMsg(data);
		}
		else
		{
			AzurWorld.HomeMgr.InteractModule.OnPlowingField((uint)m_homeBlock.blockId, defaultEditBuild.gridId);
		}
	}

	private void OnEventBtnReturning()
	{
		if (!isRetireFarmLandSystemOpen || m_homeBlock == null || AzurWorld.HomeMgr.BlockModule == null || AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid == 0)
		{
			return;
		}
		uint selectBuildGuid = AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid;
		BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(selectBuildGuid);
		if (!(homeBuild is HomeCropBuild))
		{
			return;
		}
		uint num = homeBuild.GetStoreData().crop.homeBuildCropNxNData.mainBuildGuid;
		if (num == 0)
		{
			num = AzurWorld.HomeMgr.BlockModule.BlockEditor.BuildSelectGuid;
		}
		HomeCropBuild homeCropBuild = AzurWorld.HomeMgr.GetHomeBuild(num) as HomeCropBuild;
		HomeBuildCropData mainHomeCropBuildData = homeCropBuild.GetStoreData().crop;
		if (mainHomeCropBuildData.GetState() == HomeCropState.NONE)
		{
			AzurWorld.HomeMgr.BuildModule.OnInvokeRetireFarmland(selectBuildGuid);
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_hoe_reset_confirm");
		pageCommonTipParams.confirmCallback = () =>
		{
			mainHomeCropBuildData.Req_Delete(() =>
			{
				AzurWorld.HomeMgr.BuildModule.OnInvokeRetireFarmland(selectBuildGuid);
			});
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnEventBtnJump()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: true);
		m_TimerComponent.AddTimerOnce("FireJump", (float deltaTime) =>
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: false);
		}, 0.1f);
	}

	private void BindTimer()
	{
		foreach (UIEntity value in modules.Values)
		{
			if (value is ISkillCdTimerListener skillCdTimerListener)
			{
				skillCdTimerListener.BindTimer(skillCDTimer);
			}
		}
	}

	private void OnEventKeyCodeF(bool isPress)
	{
		OnEventBtnPlowing();
	}

	private void OnEventKeyCodeR(bool isPress)
	{
		OnEventBtnReturning();
	}

	private void OnEventKeyCodeY(bool isPress)
	{
	}

	private void OnEventMessageBuildRefresh(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		OnRefreshView();
	}

	private void OnSystemUnlockUpdated(ESystemUnlockEvent eSystemUnlockEvent, VarList varList)
	{
		if (varList.GetInt(0) == 157)
		{
			CheckIfEnableRetireFarmLand();
		}
	}

	private void CheckIfEnableRetireFarmLand()
	{
		bool isActive = isRetireFarmLandSystemOpen;
		m_BtnReturn.transform.ActiveTrans(isActive);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShortcutGuidePcManager.SetShortcutActive(9, isActive);
		}
	}

	private void OnEventToggleAdsorb(bool isPress)
	{
		m_TglgAdsorb.selected = 1 - m_TglgAdsorb.selected;
		OnEventTglGroupAdsorb(m_TglgAdsorb.selected);
	}

	private void OnEventLeave(bool isPress)
	{
		CommonLeave();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshLeaveShortcut(isActive: true);
	}

	private void RefreshLeaveShortcut(bool isActive)
	{
		ShortcutGuidePcManager.ShowSingleShortcut(10, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(219, isAdd: false, isGray: false);
		if (isActive)
		{
			if (!InputManager.IsEnableGamePad)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(10, isAdd: true, isGray: false);
			}
			else
			{
				ShortcutGuidePcManager.ShowSingleShortcut(219, isAdd: true, isGray: false);
			}
		}
	}
}

using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageHomePlayerEditNew")]
public class PageHomePlayerEditNew : Page, IEscSystem, IUISystem, ICheckable
{
	private enum EditMode
	{
		None = -1,
		Create,
		Set,
		Move,
		OnlyMove
	}

	public class PageHomePlayerEditOptions : UIOptions
	{
		public int BuildingId;

		public int BuildLevel;

		public BaseHomeBuild Entity;
	}

	protected const string NODE_PC = "nodePC";

	protected const string NODE_MOBILE = "nodeMobile";

	protected const string EDIT_NODE_PC = "editNodePC";

	protected const string TOGGLE_SURE = "toggle_sure";

	protected const string TOGGLE_GARBAGE = "toggle_garbage";

	protected const string ACTIVE_BTN_CONTINUE = "active_btnContinue";

	protected const string ACTIVE_CONTINUE_ON = "active_continueOn";

	protected const string TXT_CONTINUE_NUM = "txt_continueNum";

	protected const string GO_KEEP_LOOK = "go_keepLook";

	protected const string TIP_SET_PC = "tip_setPC";

	protected const string TXT_SET_TIP = "txt_setTip";

	protected const string TXT_BTN_CANCEL = "txt_btnCancel";

	protected const string TXT_BTN_GARBAGE = "txt_btnGarbage";

	protected const string TXT_BTN_GARBAGE_CANT = "txt_btnGarbageCant";

	protected const string TXT_BTN_ROTATE = "txt_btnRotate";

	protected const string TXT_BTN_SURE = "txt_btnSure";

	protected const string TXT_BTN_SURE_CANT = "txt_btnSureCant";

	protected const string ON_CLICK_EXIT_PC = "onClick_exitPC";

	protected const string ON_CLICK_CANCEL = "onClick_cancel";

	protected const string ON_CLICK_LOOK = "onClick_look";

	protected const string ON_CLICK_CONTINUE = "onClick_continue";

	protected const string ON_CLICK_GARBAGE = "onClick_garbage";

	protected const string ON_CLICK_ROTATE = "onClick_rotate";

	protected const string ON_CLICK_SURE = "onClick_sure";

	protected const string TOGGLE_SURE_M = "toggle_sureM";

	protected const string BTN_GARBAGE_M = "btn_garbageM";

	protected const string TIP_SET_M = "tip_setM";

	protected const string TXT_SET_TIP_M = "txt_setTipM";

	protected const string ON_CLICK_EXIT_M = "onClick_exitM";

	protected const string ON_CLICK_CANCEL_M = "onClick_cancelM";

	protected const string ON_CLICK_GARBAGE_M = "onClick_garbageM";

	protected const string ON_CLICK_ROTATE_M = "onClick_rotateM";

	protected const string ON_CLICK_SURE_M = "onClick_sureM";

	protected const string ON_CLICK_JUMP_M = "onClick_jumpM";

	protected const string TXT_BUILD_NUM_TIP = "txt_buildNumTip";

	protected const string ACTIVE_BUILD_NUM = "active_buildNum";

	protected GameObjectBinderWrapBool m_nodePC;

	protected GameObjectBinderWrapBool m_nodeMobile;

	protected GameObjectBinderWrapBool m_editNodePC;

	protected LToggleBinderWrapBool m_toggleSure;

	protected LToggleBinderWrapBool m_toggleGarbage;

	protected GameObjectBinderWrapBool m_activeBtnContinue;

	protected GameObjectBinderWrapBool m_activeContinueOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContinueNum;

	protected GameObjectBinderWrapBool m_goKeepLook;

	protected GameObjectBinderWrapBool m_tipSetPc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSetTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnCancel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnGarbage;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnGarbageCant;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnRotate;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnSure;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnSureCant;

	protected LButtonBinderWrap<UnityAction> m_onClickExitPc;

	protected LButtonBinderWrap<UnityAction> m_onClickCancel;

	protected LButtonBinderWrap<UnityAction> m_onClickLook;

	protected LButtonBinderWrap<UnityAction> m_onClickContinue;

	protected LButtonBinderWrap<UnityAction> m_onClickGarbage;

	protected LButtonBinderWrap<UnityAction> m_onClickRotate;

	protected LButtonBinderWrap<UnityAction> m_onClickSure;

	protected LToggleBinderWrapBool m_toggleSureM;

	protected GameObjectBinderWrapBool m_btnGarbageM;

	protected GameObjectBinderWrapBool m_tipSetM;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSetTipM;

	protected LButtonBinderWrap<UnityAction> m_onClickExitM;

	protected LButtonBinderWrap<UnityAction> m_onClickCancelM;

	protected LButtonBinderWrap<UnityAction> m_onClickGarbageM;

	protected LButtonBinderWrap<UnityAction> m_onClickRotateM;

	protected LButtonBinderWrap<UnityAction> m_onClickSureM;

	protected LButtonBinderWrap<UnityAction> m_onClickJumpM;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuildNumTip;

	protected GameObjectBinderWrapBool m_activeBuildNum;

	protected const string MODULE_MOVEMENT_BLOCK_NEW = "moduleMovementBlockNew";

	protected const string MODULE_HOME_BELT_PLATFORM = "moduleHomeBeltPlatform";

	protected const string OP_SHORT_KEYS = "opShortKeys";

	protected const string MODULE_BATTLE_DODGE_SKILL_BTN_PC = "moduleBattleDodgeSkillBtnPC";

	protected const string MODULE_BATTLE_DODGE_SKILL_BTN_MOBILE = "moduleBattleDodgeSkillBtnMobile";

	protected const string COUNTERMEASURES_MOBILE = "CountermeasuresMobile";

	protected const string RECT_TOGGLE_SURE = "rect_toggleSure";

	protected const string BTN_SURE = "btn_sure";

	protected const string BTN_CANCEL = "btn_cancel";

	protected const string BTN_ROTATE = "btn_rotate";

	protected const string BTN_GARBAGE = "btn_garbage";

	protected const string BTN_JUMP = "btn_jump";

	protected RectTransform m_moduleMovementBlockNew;

	protected RectTransform m_moduleHomeBeltPlatform;

	protected RectTransform m_opShortKeys;

	protected RectTransform m_moduleBattleDodgeSkillBtnPC;

	protected RectTransform m_moduleBattleDodgeSkillBtnMobile;

	protected RectTransform m_countermeasuresMobile;

	protected RectTransform m_rectToggleSure;

	protected LButton m_btnSure;

	protected LButton m_btnCancel;

	protected LButton m_btnRotate;

	protected LButton m_btnGarbage;

	protected LButton m_btnJump;

	private const string LiftAudio = "Play_SFX_System_FB_Home_Building_Lift";

	private const string DropAudio = "Play_SFX_System_FB_Home_Building_Drop";

	private const string CheckOutTimerKey = "CheckOutTimer";

	private const float CheckOutTimerFrequency = 0.3f;

	private const float CheckOutExitTime = 5f;

	private static readonly Dictionary<HomeBuildPutState, string> SetType2Tip = new Dictionary<HomeBuildPutState, string>
	{
		{
			HomeBuildPutState.OVERLAP_BUILD,
			"notice_home_arrange_tip_1"
		},
		{
			HomeBuildPutState.OUT_OF_AREA,
			"notice_home_arrange_tip_2"
		},
		{
			HomeBuildPutState.OVERLAP_BARRIER,
			"notice_home_arrange_tip_8"
		},
		{
			HomeBuildPutState.OVERLAP_MINE,
			"notice_home_arrange_tip_9"
		},
		{
			HomeBuildPutState.COUNT_OUT_LIMIT,
			"home_building_num_1"
		}
	};

	private ModuleMovementBlockNew m_moduleMovementBlock;

	private ModuleHomeBeltPlatform m_homeBeltPlatformModule;

	private ModuleBattleDodgeSkillBtn m_battleDodgeSkillBtnPC;

	private ModuleBattleDodgeSkillBtnMobile m_battleDodgeSkillBtnMobile;

	private ModuleBattleCountermeasuresSkillBtnMobile m_countermeasuresSkillBtnMobile;

	private SkillCdTimer m_skillCDTimer = new SkillCdTimer();

	private int m_buildingId;

	private int m_buildingLevel;

	private BaseHomeBuild m_entity;

	private BaseHomeBuild m_curSelectBuild;

	private HomeBuildPutState m_lastPutState = HomeBuildPutState.NONE;

	private EditMode m_buildMode;

	private int m_curBlockId;

	private BaseHomeBlock m_curBlock;

	private Dictionary<int, int> m_blockDict = new Dictionary<int, int>();

	private bool m_isSetBuildLocate;

	private bool m_hadBuildChanger;

	private bool m_isFarmland;

	private float m_checkTime;

	private bool m_checkOut;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleMovementBlockNew = bind.GetComponent<RectTransform>("moduleMovementBlockNew");
		m_moduleHomeBeltPlatform = bind.GetComponent<RectTransform>("moduleHomeBeltPlatform");
		m_opShortKeys = bind.GetComponent<RectTransform>("opShortKeys");
		m_moduleBattleDodgeSkillBtnPC = bind.GetComponent<RectTransform>("moduleBattleDodgeSkillBtnPC");
		m_moduleBattleDodgeSkillBtnMobile = bind.GetComponent<RectTransform>("moduleBattleDodgeSkillBtnMobile");
		m_countermeasuresMobile = bind.GetComponent<RectTransform>("CountermeasuresMobile");
		m_rectToggleSure = bind.GetComponent<RectTransform>("rect_toggleSure");
		m_btnSure = bind.GetComponent<LButton>("btn_sure");
		m_btnCancel = bind.GetComponent<LButton>("btn_cancel");
		m_btnRotate = bind.GetComponent<LButton>("btn_rotate");
		m_btnGarbage = bind.GetComponent<LButton>("btn_garbage");
		m_btnJump = bind.GetComponent<LButton>("btn_jump");
		m_nodePC = new GameObjectBinderWrapBool("nodePC", bind);
		m_nodeMobile = new GameObjectBinderWrapBool("nodeMobile", bind);
		m_editNodePC = new GameObjectBinderWrapBool("editNodePC", bind);
		m_toggleSure = new LToggleBinderWrapBool("toggle_sure", bind);
		m_toggleGarbage = new LToggleBinderWrapBool("toggle_garbage", bind);
		m_activeBtnContinue = new GameObjectBinderWrapBool("active_btnContinue", bind);
		m_activeContinueOn = new GameObjectBinderWrapBool("active_continueOn", bind);
		m_txtContinueNum = new LTextMeshProUGUIBinderWrap<string>("txt_continueNum", bind);
		m_goKeepLook = new GameObjectBinderWrapBool("go_keepLook", bind);
		m_tipSetPc = new GameObjectBinderWrapBool("tip_setPC", bind);
		m_txtSetTip = new LTextMeshProUGUIBinderWrap<string>("txt_setTip", bind);
		m_txtBtnCancel = new LTextMeshProUGUIBinderWrap<string>("txt_btnCancel", bind);
		m_txtBtnGarbage = new LTextMeshProUGUIBinderWrap<string>("txt_btnGarbage", bind);
		m_txtBtnGarbageCant = new LTextMeshProUGUIBinderWrap<string>("txt_btnGarbageCant", bind);
		m_txtBtnRotate = new LTextMeshProUGUIBinderWrap<string>("txt_btnRotate", bind);
		m_txtBtnSure = new LTextMeshProUGUIBinderWrap<string>("txt_btnSure", bind);
		m_txtBtnSureCant = new LTextMeshProUGUIBinderWrap<string>("txt_btnSureCant", bind);
		m_onClickExitPc = new LButtonBinderWrap<UnityAction>("onClick_exitPC", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClick_cancel", bind);
		m_onClickLook = new LButtonBinderWrap<UnityAction>("onClick_look", bind);
		m_onClickContinue = new LButtonBinderWrap<UnityAction>("onClick_continue", bind);
		m_onClickGarbage = new LButtonBinderWrap<UnityAction>("onClick_garbage", bind);
		m_onClickRotate = new LButtonBinderWrap<UnityAction>("onClick_rotate", bind);
		m_onClickSure = new LButtonBinderWrap<UnityAction>("onClick_sure", bind);
		m_toggleSureM = new LToggleBinderWrapBool("toggle_sureM", bind);
		m_btnGarbageM = new GameObjectBinderWrapBool("btn_garbageM", bind);
		m_tipSetM = new GameObjectBinderWrapBool("tip_setM", bind);
		m_txtSetTipM = new LTextMeshProUGUIBinderWrap<string>("txt_setTipM", bind);
		m_onClickExitM = new LButtonBinderWrap<UnityAction>("onClick_exitM", bind);
		m_onClickCancelM = new LButtonBinderWrap<UnityAction>("onClick_cancelM", bind);
		m_onClickGarbageM = new LButtonBinderWrap<UnityAction>("onClick_garbageM", bind);
		m_onClickRotateM = new LButtonBinderWrap<UnityAction>("onClick_rotateM", bind);
		m_onClickSureM = new LButtonBinderWrap<UnityAction>("onClick_sureM", bind);
		m_onClickJumpM = new LButtonBinderWrap<UnityAction>("onClick_jumpM", bind);
		m_txtBuildNumTip = new LTextMeshProUGUIBinderWrap<string>("txt_buildNumTip", bind);
		m_activeBuildNum = new GameObjectBinderWrapBool("active_buildNum", bind);
	}

	public override void Created()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_onClickExitPc.Add = OnClick_ClosePage;
			m_onClickCancel.Add = OnClick_ClosePage;
			m_onClickGarbage.Add = OnClickGarbage;
			m_onClickRotate.Add = OnClickRotate;
			m_onClickSure.Add = OnClickSure;
			m_battleDodgeSkillBtnPC = AddModule<ModuleBattleDodgeSkillBtn, GameObject>(this, m_moduleBattleDodgeSkillBtnPC.gameObject);
			m_battleDodgeSkillBtnPC.BindTimer(m_skillCDTimer);
		}
		else
		{
			m_onClickExitM.Add = OnClick_ClosePage;
			m_onClickCancelM.Add = OnClick_ClosePage;
			m_onClickGarbageM.Add = OnClickGarbage;
			m_onClickRotateM.Add = OnClickRotate;
			m_onClickSureM.Add = OnClickSure;
			m_onClickJumpM.Add = OnClickJump;
			m_battleDodgeSkillBtnMobile = AddModule<ModuleBattleDodgeSkillBtnMobile, GameObject>(this, m_moduleBattleDodgeSkillBtnMobile.gameObject);
			m_battleDodgeSkillBtnMobile.BindTimer(m_skillCDTimer);
			m_countermeasuresSkillBtnMobile = AddModule<ModuleBattleCountermeasuresSkillBtnMobile, GameObject>(this, m_countermeasuresMobile.gameObject);
			m_countermeasuresSkillBtnMobile.BindTimer(m_skillCDTimer);
		}
		m_moduleMovementBlock = AddModule<ModuleMovementBlockNew, GameObject>(this, m_moduleMovementBlockNew.gameObject);
		m_homeBeltPlatformModule = AddModule<ModuleHomeBeltPlatform, GameObject>(this, m_moduleHomeBeltPlatform.gameObject);
	}

	public override void OnClose()
	{
		m_skillCDTimer.StopTimer();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_onClickExitPc.Remove = OnClick_ClosePage;
			m_onClickCancel.Remove = OnClick_ClosePage;
			m_onClickGarbage.Remove = OnClickGarbage;
			m_onClickRotate.Remove = OnClickRotate;
			m_onClickSure.Remove = OnClickSure;
			UnRegisterShortCut();
			ShowShortCut(1, isAdd: false);
			ShowShortCut(2, isAdd: false);
			RefreshLeaveShortcut(isActive: false);
			ShowShortCut(4, isAdd: false);
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		else
		{
			m_onClickExitM.Remove = OnClick_ClosePage;
			m_onClickCancelM.Remove = OnClick_ClosePage;
			m_onClickGarbageM.Remove = OnClickGarbage;
			m_onClickRotateM.Remove = OnClickRotate;
			m_onClickSureM.Remove = OnClickSure;
			m_onClickJumpM.Remove = OnClickJump;
			UnRegisterShortCut();
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		if (!m_hadBuildChanger)
		{
			ResetInitPos();
		}
		AzurWorld.HomeMgr.OnExitBuildEditorModel();
		AzurWorld.HomeMgr.SetFocusBlock(0u);
		AzurWorld.HomeMgr.BlockModule.SetEditBuild(null);
		SetCurSelectedEntity(null, !m_hadBuildChanger);
		m_buildMode = EditMode.None;
		m_curBlock = null;
		m_isSetBuildLocate = false;
		m_buildingId = 0;
		m_buildingLevel = 0;
		m_entity = null;
		m_blockDict.Clear();
		m_hadBuildChanger = false;
		m_lastPutState = HomeBuildPutState.NONE;
		base.OnClose();
	}

	public override void SetOptions(UIOptions optionsArg)
	{
		if (m_curBlock != null && m_buildMode != EditMode.Set)
		{
			return;
		}
		base.SetOptions(optionsArg);
		if (optionsArg is PageHomePlayerEditOptions pageHomePlayerEditOptions)
		{
			m_buildingId = pageHomePlayerEditOptions.BuildingId;
			m_buildingLevel = pageHomePlayerEditOptions.BuildLevel;
			m_entity = pageHomePlayerEditOptions.Entity;
			if (m_buildingLevel <= 0 && m_buildingId > 0)
			{
				m_buildingLevel = HomeStore.GetStore().GetHomeBagBuildData(m_buildingId).GetMaxLevelInBag();
			}
		}
		int num = ((m_entity != null && m_entity.buildId != 0) ? TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_entity.buildId).groupId : 0);
		int num2 = ((num > 0) ? TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(num).type : 0);
		m_isFarmland = num2 == 15 || num2 == 19;
		if (optionsArg is PageHomePlayerEditOptions && m_curBlock != null && m_buildingId > 0)
		{
			DoEditEntity(m_buildingId);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.HomeMgr.OnEnterBuildEditorModel();
		m_checkTime = 0f;
		m_checkOut = false;
		m_activeBuildNum.Value = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		ShowCommon();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShowPC();
		}
		else
		{
			ShowMobile();
		}
		InitEditView();
	}

	public bool Check(UIOptions op)
	{
		AzurWorld.HomeMgr.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		BaseHomeBlock baseHomeBlock = null;
		if (data != null && data.blockType == 0 && HomeUtil.GetIsBlockUnlock((int)blockId))
		{
			baseHomeBlock = AzurWorld.HomeMgr.GetHomeBlock(blockId);
		}
		if (baseHomeBlock == null)
		{
			return false;
		}
		int num = (op as PageHomePlayerEditOptions)?.BuildingId ?? 0;
		if (num > 0 && !HomeUtil.CheckFieldHouseAbleToPut(baseHomeBlock, num, 0))
		{
			return false;
		}
		return true;
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			(m_onClickCancel.bindData.obj as LButton)?.TryPlayAudio(LTriggerAudioType.CLICK);
			OnClick_ClosePage();
		}
	}

	private void OnClick_ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnClickGarbage()
	{
		UnLocateBuilding();
	}

	private void OnClickRotate()
	{
		if (AppConfigManager.IsPcPlatformForUI || !m_isFarmland)
		{
			DoRotate();
		}
	}

	private void OnClickSure()
	{
		LocateHomeBuilding();
	}

	private void OnBeltClick(int buildingId, int viewIndex)
	{
		if (m_buildMode == EditMode.Set && buildingId != 0 && (m_curBlock == null || HomeUtil.CheckFieldHouseAbleToPut(m_curBlock, buildingId, 0)))
		{
			HomeBagBuildData homeBagBuildData = HomeStore.GetStore().GetHomeBagBuildData(buildingId);
			if (homeBagBuildData.UsedNum < homeBagBuildData.TotalNum)
			{
				m_buildingId = buildingId;
				m_buildingLevel = homeBagBuildData.GetMaxLevelInBag();
				DoEditEntity(m_buildingId);
			}
		}
	}

	private void OnCheckOutTimer(float deltaTime)
	{
		OutCheck();
		RefreshTips();
	}

	private void ShowCommon()
	{
		if (m_buildingId <= 0)
		{
			_ = m_entity;
		}
		m_activeBuildNum.Value = false;
		m_homeBeltPlatformModule.ActiveBelt();
		m_homeBeltPlatformModule.RefreshBagShow(HomeShortcutBarType.HsbtBuild);
		m_homeBeltPlatformModule.SetBelt(HomeShortcutBarType.HsbtBuild, isCanSelect: false, isGamepadCanSelect: true, new ModuleHomeBeltPlatformSetBeltParams
		{
			OnClickCell = OnBeltClick,
			BuildingId = m_buildingId
		});
		ComputeCurBlock();
		m_hadBuildChanger = false;
		m_skillCDTimer.StartTimer();
		NewOrResetTimer("CheckOutTimer", OnCheckOutTimer, 0.3f, -1);
	}

	private void InitEditView()
	{
		bool flag = m_buildMode == EditMode.Move && IsStorableBuilding((int)m_curSelectBuild.buildId);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_toggleGarbage.Value = flag;
			if (!flag)
			{
				ShowShortCut(4, isAdd: false);
			}
		}
		else
		{
			m_btnGarbageM.Value = flag;
		}
		AudioManager.Play("Play_SFX_System_FB_Home_Building_Lift");
	}

	private void RefreshTips()
	{
		GameObjectBinderWrapBool gameObjectBinderWrapBool = (AppConfigManager.IsPcPlatformForUI ? m_tipSetPc : m_tipSetM);
		LTextMeshProUGUIBinderWrap<string> lTextMeshProUGUIBinderWrap = (AppConfigManager.IsPcPlatformForUI ? m_txtSetTip : m_txtSetTipM);
		LToggleBinderWrapBool lToggleBinderWrapBool = (AppConfigManager.IsPcPlatformForUI ? m_toggleSure : m_toggleSureM);
		if (m_checkOut)
		{
			gameObjectBinderWrapBool.Value = true;
			lTextMeshProUGUIBinderWrap.Value = TDWordsTable.Get("notice_home_arrange_tip_6", math.floor(5f - m_checkTime));
			m_lastPutState = HomeBuildPutState.NONE;
		}
		else if (m_curSelectBuild != null)
		{
			HomeBuildPutState putState = m_curSelectBuild.GetPutState();
			bool flag = (lToggleBinderWrapBool.Value = putState == HomeBuildPutState.SUCCESS);
			gameObjectBinderWrapBool.Value = !flag;
			if (m_lastPutState != putState)
			{
				m_lastPutState = putState;
				if (!flag && SetType2Tip.TryGetValue(m_lastPutState, out var value))
				{
					lTextMeshProUGUIBinderWrap.Value = TDWordsTable.GetValue(value);
				}
			}
		}
		else
		{
			gameObjectBinderWrapBool.Value = false;
			m_lastPutState = HomeBuildPutState.NONE;
		}
	}

	private void SetCurSelectedEntity(BaseHomeBuild select, bool resetLastBuild)
	{
		if (m_curSelectBuild != select)
		{
			m_curSelectBuild = select;
			AzurWorld.HomeMgr.BlockModule.SetEditBuild(select);
		}
	}

	private void ResetInitPos()
	{
		BaseHomeBuild curSelectBuild = m_curSelectBuild;
		if (curSelectBuild != null)
		{
			if (AppConfigManager.IsPcPlatformForUI && curSelectBuild.IsFieldBuild())
			{
				AzurWorld.HomeMgr.CropModule.PlayFruitTreeEndRelocateAudio();
			}
			curSelectBuild.RefreshBuildState();
		}
	}

	private void ResetSelection()
	{
		m_buildMode = EditMode.None;
		SetCurSelectedEntity(null, resetLastBuild: true);
	}

	private bool GetContinueInfo()
	{
		HomeBagBuildData homeBagBuildData = HomeStore.GetStore().GetHomeBagBuildData((int)m_curSelectBuild.buildId);
		return homeBagBuildData.TotalNum - homeBagBuildData.UsedNum >= 1;
	}

	private bool IsMouseLock()
	{
		return EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.playerMouseLock;
	}

	private bool IsStorableBuilding(int buildingId)
	{
		return TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId).groupId).isStorable;
	}

	private void ShowPC()
	{
		m_nodePC.Value = true;
		m_nodeMobile.Value = false;
		m_editNodePC.Value = false;
		ShowShortCutPc();
		RegisterShortCut();
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "F", 5, m_rectToggleSure, new Vector3(0f, -84f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "Esc", 5, m_opShortKeys, new Vector3(-402.9f, 197.5f), LuaCallMode.Self);
		if (!m_isFarmland)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "R", 5, m_opShortKeys, new Vector3(-326.3f, 326.6f), LuaCallMode.Self);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "Q", 5, m_opShortKeys, new Vector3(-200.4f, 394.9f), LuaCallMode.Self);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void ShowShortCutPc()
	{
		ShowShortCut(1, isAdd: true);
		RefreshLeaveShortcut(isActive: true);
		if (!m_isFarmland)
		{
			ShowShortCut(2, isAdd: true);
			ShowShortCut(4, isAdd: true);
		}
	}

	private void OutCheck()
	{
		bool flag = true;
		if (m_curBlock == null)
		{
			flag = false;
		}
		else
		{
			m_curBlock.GetPlayerRelativeGridPos(out var playerRelativeGridPos);
			flag = m_curBlock.CheckRelativeGridPosIsInBlockArea(playerRelativeGridPos);
		}
		m_checkOut = !flag;
		if (flag)
		{
			m_checkTime = 0f;
		}
		if (m_checkOut)
		{
			m_checkTime += 0.3f;
		}
		if (!(m_checkTime <= 0f))
		{
			ComputeCurBlock();
			if (m_checkTime >= 5f)
			{
				DoExit();
			}
		}
	}

	private void ComputeCurBlock()
	{
		AzurWorld.HomeMgr.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		if (m_curBlockId == (int)blockId)
		{
			return;
		}
		m_curBlockId = (int)blockId;
		m_blockDict.TryAdd(m_curBlockId, m_curBlockId);
		if (m_curBlockId == 0)
		{
			AzurWorld.HomeMgr.SetFocusBlock(0u);
			if (m_curBlock != null && m_entity == null)
			{
				m_curBlock = null;
			}
			return;
		}
		m_curBlock = AzurWorld.HomeMgr.GetHomeBlock(blockId);
		AzurWorld.HomeMgr.SetFocusBlock((uint)m_curBlock.blockId);
		if (m_buildingId > 0)
		{
			DoEditEntity(m_buildingId);
		}
		else if (m_entity != null)
		{
			DoMoveEntity(m_entity);
		}
	}

	private void DoRotate(bool isCounterClockWise = false)
	{
		BaseHomeBuild curSelectBuild = m_curSelectBuild;
		uint rotId = curSelectBuild.rotId;
		curSelectBuild.SetLocate(rot: (uint)(rotId + ((!isCounterClockWise) ? 1 : 3)) % 4, gridPos: curSelectBuild.gridPos);
		m_curBlock?.OnUpdate();
	}

	private void LocateHomeBuilding()
	{
		if (m_curSelectBuild == null || m_curSelectBuild.GetPutState() != HomeBuildPutState.SUCCESS || (m_curSelectBuild.buildId != 0 && m_curBlock != null && !HomeUtil.CheckFieldHouseAbleToPut(m_curBlock, (int)m_curSelectBuild.buildId, (int)m_curSelectBuild.guid)))
		{
			return;
		}
		m_hadBuildChanger = true;
		if (m_buildMode == EditMode.Set)
		{
			uint buildId = m_curSelectBuild.buildId;
			AzurWorld.HomeMgr.ReqLocateBuilding(0u, buildId, (uint)m_curBlock.blockId, m_curSelectBuild.gridId, m_curSelectBuild.rotId, (int errorCode, object rspData) =>
			{
			}, (uint)m_buildingLevel);
			DoExit();
		}
		else
		{
			if (m_buildMode != EditMode.Move && m_buildMode != EditMode.OnlyMove)
			{
				return;
			}
			if (m_isFarmland)
			{
				(m_entity as HomeCropBuild)?.ReqRelocateNxNTree();
				DoExit();
				return;
			}
			BaseHomeBuild targetEntity = m_curSelectBuild;
			AzurWorld.HomeMgr.ReqLocateBuilding(m_curSelectBuild.guid, 0u, (uint)m_curBlock.blockId, m_curSelectBuild.gridId, m_curSelectBuild.rotId, (int errorCode, object rspData) =>
			{
				targetEntity.PlaySmoke();
				AudioManager.Play("Play_SFX_System_FB_Home_Building_Drop");
			});
			DoExit();
		}
	}

	private void OnConfirmCollectTarget()
	{
		TimerMgr.instance.Once((float delta) =>
		{
			uint buildingGuid = m_curSelectBuild.guid;
			StoreManager.GetStore<HomeStore>().HomeCollectModule.ReqCollectTarget(buildingGuid, (int errCode, object rspData) =>
			{
				if (errCode == 0)
				{
					ConfirmUnLocateBuilding(buildingGuid);
				}
			});
		}, 0.034f);
	}

	private void ConfirmUnLocateBuilding(uint buildingGuid)
	{
		AzurWorld.HomeMgr.ReqUnLocateBuilding(buildingGuid, (int errC, object rsp) =>
		{
		});
		DoExit();
		SetCurSelectedEntity(null, resetLastBuild: false);
	}

	private void UnLocateBuilding()
	{
		if ((!AppConfigManager.IsPcPlatformForUI && m_isFarmland) || m_curSelectBuild == null || !IsStorableBuilding((int)m_curSelectBuild.buildId))
		{
			return;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_curSelectBuild.guid);
		if (buildData == null)
		{
			return;
		}
		if (buildData.status == WorldMapBuildStatusType.WmbstProduct)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageHomePlayerEdit_03"));
			return;
		}
		HomeBuildData storeData = m_curSelectBuild.GetStoreData();
		if (storeData.GetGroupConfig().type == 15 && storeData.crop.seedId != 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageHomePlayerEdit_04"));
			return;
		}
		if (storeData.GetGroupConfig().type == 16)
		{
			if (storeData.auto.plantPetGuid != 0L || storeData.auto.waterPetGuid != 0L || storeData.auto.harvestPetGuid != 0L)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageHomePlayerEdit_05"));
				return;
			}
			if (AppConfigManager.IsPcPlatformForUI)
			{
				HomeBuildAutoData auto = storeData.auto;
				if (auto != null && auto.seeds.Count > 0)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageHomePlayerEdit_06"));
					return;
				}
			}
		}
		if (storeData.GetGroupConfig().type == 5 && StoreManager.GetStore<HomeStore>().OnCheckHadPlayerInDormByBuildGuid(m_curSelectBuild.guid))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_home_dorm_cannotstore"));
			return;
		}
		if (storeData.GetBuildType() == WorldMapBuildType.WmbtPetCanteen)
		{
			long cur = 0L;
			long max = 0L;
			StoreManager.GetStore<HomeStore>().satietyModule.GetBuildingSatiety((int)storeData.guid, ref cur, ref max);
			if (cur > 0 || StoreManager.GetStore<HomeStore>().satietyModule.IsBuildingHasPetEating(storeData.guid))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_moduleHomeBagCropInfo_01"));
				return;
			}
		}
		if (buildData.GetGroupConfig().type == 24)
		{
			HomeStoreModule_HomeCollect homeCollectModule = StoreManager.GetStore<HomeStore>().HomeCollectModule;
			ECurrencyExceedState eCurrencyExceedState = homeCollectModule.CheckCollectCurrencyExceedState(m_curSelectBuild.guid);
			if (eCurrencyExceedState == ECurrencyExceedState.Partial || eCurrencyExceedState == ECurrencyExceedState.AllFull)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_home_elementcurrencystore_declinemove"));
				return;
			}
			if (homeCollectModule.GetCollectCommonItemRewardList(m_curSelectBuild.guid).Count > 0)
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_home_collection_16");
				pageCommonTipParams.confirmCallback = OnConfirmCollectTarget;
				GameUtil.ShowCommonTip(pageCommonTipParams);
				return;
			}
		}
		if (storeData.GetBuildType() == WorldMapBuildType.WmbtPetShow && buildData.showPetGuid != 0 && StoreManager.GetStore<PetStore>().petDic.TryGetValue(buildData.showPetGuid, out var value))
		{
			PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams2.txtContent = string.Format(TDWordsTable.GetValue("ui_home_building_unlocate_show_pet"), value.GetPetName());
			pageCommonTipParams2.confirmCallback = () =>
			{
				ReportShowPetLog();
				ConfirmUnLocateBuilding(m_curSelectBuild.guid);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams2);
			return;
		}
		if (storeData.GetBuildType() == WorldMapBuildType.WmbtTotem)
		{
			FlymsgNormalParam flymsgNormalParam = ClassManager.Get<FlymsgNormalParam>();
			flymsgNormalParam.duration = 3f;
			flymsgNormalParam.str = TDWordsTable.GetValue("ui_home_building_unlocate_totem");
			AzurWorld.FlymsgManager.ShowNormalMsg(flymsgNormalParam);
		}
		ConfirmUnLocateBuilding(m_curSelectBuild.guid);
	}

	private void ReportShowPetLog()
	{
		JsonData jsonData = new JsonData();
		jsonData.set_Item("building_id", (JsonData)m_curSelectBuild.buildId);
		jsonData.set_Item("building_guid", (JsonData)m_curSelectBuild.guid);
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_curSelectBuild.guid);
		if (buildData.showPetGuid != 0)
		{
			jsonData.set_Item("pet_id", (JsonData)StoreManager.GetStore<PetStore>().petDic.get_Item(buildData.showPetGuid).PetCfgId());
			jsonData.set_Item("pet_guid", (JsonData)buildData.showPetGuid);
		}
		jsonData.set_Item("act_type", (JsonData)4);
		GameUtil.LogEvent("home_pet_display", jsonData);
	}

	private void DoEditEntity(int buildingId)
	{
		m_buildMode = EditMode.Set;
		AzurWorld.HomeMgr.BlockModule.OnSetDefaultEditBuild((uint)buildingId);
		BaseHomeBuild defaultEditBuild = AzurWorld.HomeMgr.BlockModule.DefaultEditBuild;
		defaultEditBuild.buildId = (uint)buildingId;
		if (!m_isSetBuildLocate)
		{
			CameraManager.mainCamera.transform.GetEulerAngles(out var _, out var y, out var _);
			defaultEditBuild.SetLocate(Vector2.zero, (uint)(math.floor((y + 45f) % 360f / 90f) + 2f) % 4);
			SetCurSelectedEntity(defaultEditBuild, resetLastBuild: true);
		}
		m_isSetBuildLocate = true;
	}

	private void DoMoveEntity(BaseHomeBuild entity)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(entity.guid);
		m_buildMode = ((buildData != null && buildData.status == WorldMapBuildStatusType.WmbstNormal) ? EditMode.Move : EditMode.OnlyMove);
		SetCurSelectedEntity(entity, resetLastBuild: true);
	}

	private void DoExit()
	{
		OnClick_ClosePage();
	}

	private void ShowMobile()
	{
		m_nodePC.Value = false;
		m_nodeMobile.Value = true;
		RegisterShortCut();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnClickJump()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: true);
		NewOrResetTimer("FireJump", (float deltaTime) =>
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: false);
		}, 0.1f);
	}

	private void RegisterShortCut()
	{
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeBuildingGarbage, OnShortCut_HomeBuildingGarbage);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomePlayerEditRotate, OnShortCut_HomePlayerEditRotate);
		InputManager.AddKeyListener(EInputKeyType.EHomePlayerEditRotateCCW, OnShortCut_HomePlayerEditRotateCCW);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomePlayerBuilding, OnShortCut_HomePlayerBuilding);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
		m_homeBeltPlatformModule.TryRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.PageHomePlayerEdit);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_btnSure?.BindInputKeyToSimulateClick(EInputKeyType.EHomeEditorPlace);
			m_btnCancel?.BindInputKeyToSimulateClick(EInputKeyType.EGamepadUI_Option);
			m_btnRotate?.BindInputKeyToSimulateClick(EInputKeyType.EHomePlayerEditRotate);
			m_btnRotate?.BindInputKeyToSimulateClick(EInputKeyType.EHomePlayerEditRotateCCW);
			m_btnGarbage?.BindInputKeyToSimulateClick(EInputKeyType.EHomeBuildingGarbage);
			m_btnJump?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		}
	}

	private void UnRegisterShortCut()
	{
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeBuildingGarbage, OnShortCut_HomeBuildingGarbage);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomePlayerEditRotate, OnShortCut_HomePlayerEditRotate);
		InputManager.RemoveKeyListener(EInputKeyType.EHomePlayerEditRotateCCW, OnShortCut_HomePlayerEditRotateCCW);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomePlayerBuilding, OnShortCut_HomePlayerBuilding);
		UIPageAreaStateMachine.instance.RemoveKeyListenerDeferred(name, "Default", EInputKeyType.EGamepadUI_Option, OnEventLeave);
		m_homeBeltPlatformModule.TryUnRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.PageHomePlayerEdit);
		m_btnSure?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomeEditorPlace);
		m_btnCancel?.UnbindInputKeyToSimulateClick(EInputKeyType.EGamepadUI_Option);
		m_btnRotate?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomePlayerEditRotate);
		m_btnRotate?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomePlayerEditRotateCCW);
		m_btnGarbage?.UnbindInputKeyToSimulateClick(EInputKeyType.EHomeBuildingGarbage);
		m_btnJump?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
	}

	private void OnShortCut_HomeBuildingGarbage(bool isPress)
	{
		if (isPress && !m_isFarmland && !IsMouseLock())
		{
			UnLocateBuilding();
		}
	}

	private void OnShortCut_HomePlayerEditRotate(bool isPress)
	{
		if (isPress && !m_isFarmland && !IsMouseLock())
		{
			DoRotate();
		}
	}

	private void OnShortCut_HomePlayerEditRotateCCW(bool isPress)
	{
		if (isPress && !m_isFarmland && !IsMouseLock())
		{
			DoRotate(isCounterClockWise: true);
		}
	}

	private void OnShortCut_HomePlayerBuilding(bool isPress)
	{
		if (isPress && !IsMouseLock())
		{
			LocateHomeBuilding();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		m_homeBeltPlatformModule.OnControlSchemeChange();
		RefreshLeaveShortcut(isActive: true);
	}

	private void ShowShortCut(int id, bool isAdd)
	{
		ModuleShortcutGuideEventArgs e = new ModuleShortcutGuideEventArgs();
		e.isLuaEvent = false;
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = false;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}

	private void OnEventLeave(bool isPress)
	{
		OnClick_ClosePage();
	}

	private void RefreshLeaveShortcut(bool isActive)
	{
		ShowShortCut(3, isAdd: false);
		ShowShortCut(220, isAdd: false);
		if (isActive)
		{
			if (!InputManager.IsEnableGamePad)
			{
				ShowShortCut(3, isAdd: true);
			}
			else
			{
				ShowShortCut(220, isAdd: true);
			}
		}
	}
}

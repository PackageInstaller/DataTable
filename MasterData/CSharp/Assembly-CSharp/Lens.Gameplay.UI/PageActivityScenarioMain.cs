using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageActivityScenarioMain")]
public class PageActivityScenarioMain : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string MODULE_SCENARIO_COMMON_ENTRIES = "moduleScenarioCommonEntries";

	protected const string MODULE_ACTIVITY_FUNC_ENTRIES = "moduleActivityFuncEntries";

	protected const string ACTIVE_PTSHOP = "active_ptshop";

	protected const string OFFSET_MIN_BG = "offsetMinBg";

	protected const string OFFSET_MAX_BG = "offsetMaxBg";

	protected const string POS_ROLE = "posRole";

	protected const string SCALE_ROLE = "scaleRole";

	protected const string TOGGLE_101001 = "toggle_101001";

	protected const string TOGGLE_104001 = "toggle_104001";

	protected const string BTN_SWITCH_101001 = "btn_switch_101001";

	protected const string BTN_SWITCH_104001 = "btn_switch_104001";

	protected const string ON_ENTER_BTN_SETTLEMENT = "on_enter_btn_settlement";

	protected UIBindingBinderWrap<ModuleScenarioCommonEntries> m_moduleScenarioCommonEntries;

	protected UIBindingBinderWrap<ModuleActivityFuncEntries> m_moduleActivityFuncEntries;

	protected GameObjectBinderWrapBool m_activePtshop;

	protected RectTransformBinderWrapVector2 m_offsetMinBg;

	protected RectTransformBinderWrapVector2 m_offsetMaxBg;

	protected RectTransformBinderWrapVector3 m_posRole;

	protected RectTransformBinderWrapVector3 m_scaleRole;

	protected LToggleBinderWrapBool m_toggle101001;

	protected LToggleBinderWrapBool m_toggle104001;

	protected LButtonBinderWrap<UnityAction> m_btnSwitch101001;

	protected LButtonBinderWrap<UnityAction> m_btnSwitch104001;

	protected LButtonBinderWrap<UnityAction> m_onEnterBtnSettlement;

	protected const string ANIM_ROOT = "anim_root";

	protected const string SUPER_WIDTH_CTRL = "superWidthCtrl";

	protected const string RECT_MODULE_PTSHOP_BTN = "rect_module_ptshopBtn";

	protected const string STATE_CTRL = "stateCtrl";

	protected const string REDDOT_ROOT_101001 = "reddotRoot_101001";

	protected const string REDDOT_ROOT_104001 = "reddotRoot_104001";

	protected Animation m_animRoot;

	protected LStatusCtrl m_superWidthCtrl;

	protected RectTransform m_rectModulePtshopBtn;

	protected LUIStateController m_stateCtrl;

	protected RectTransform m_reddotRoot101001;

	protected RectTransform m_reddotRoot104001;

	public const string RegistryKey = "Scenario_Activity_Main_Daily";

	private const string AnimScenarioMainInFirst = "anim_scenario_main_in_first";

	private const string AnimScenarioMainShow = "anim_scenario_main_show";

	private ModulePTShopActButton m_modulePTShopButton;

	private bool isBacktoShow;

	private int activityID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animRoot = bind.GetComponent<Animation>("anim_root");
		m_superWidthCtrl = bind.GetComponent<LStatusCtrl>("superWidthCtrl");
		m_rectModulePtshopBtn = bind.GetComponent<RectTransform>("rect_module_ptshopBtn");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_reddotRoot101001 = bind.GetComponent<RectTransform>("reddotRoot_101001");
		m_reddotRoot104001 = bind.GetComponent<RectTransform>("reddotRoot_104001");
		m_moduleScenarioCommonEntries = new UIBindingBinderWrap<ModuleScenarioCommonEntries>("moduleScenarioCommonEntries", bind, this);
		m_moduleActivityFuncEntries = new UIBindingBinderWrap<ModuleActivityFuncEntries>("moduleActivityFuncEntries", bind, this);
		m_activePtshop = new GameObjectBinderWrapBool("active_ptshop", bind);
		m_offsetMinBg = new RectTransformBinderWrapVector2("offsetMinBg", bind);
		m_offsetMaxBg = new RectTransformBinderWrapVector2("offsetMaxBg", bind);
		m_posRole = new RectTransformBinderWrapVector3("posRole", bind);
		m_scaleRole = new RectTransformBinderWrapVector3("scaleRole", bind);
		m_toggle101001 = new LToggleBinderWrapBool("toggle_101001", bind);
		m_toggle104001 = new LToggleBinderWrapBool("toggle_104001", bind);
		m_btnSwitch101001 = new LButtonBinderWrap<UnityAction>("btn_switch_101001", bind);
		m_btnSwitch104001 = new LButtonBinderWrap<UnityAction>("btn_switch_104001", bind);
		m_onEnterBtnSettlement = new LButtonBinderWrap<UnityAction>("on_enter_btn_settlement", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleScenarioCommonEntries.Dispose();
		m_moduleActivityFuncEntries.Dispose();
	}

	public override void Created()
	{
		m_superWidthCtrl.Bind(bind);
		m_btnSwitch101001.Add = OnBtnSwitch;
		m_btnSwitch104001.Add = OnBtnSwitch;
		m_onEnterBtnSettlement.Add = OnEnterBtnSettlement;
		m_modulePTShopButton = AddModule<ModulePTShopActButton, GameObject>(this, m_rectModulePtshopBtn.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskFinished, OnTaskFinish);
		RefreshEntranceState();
		activityID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		if (!IsUnlock(activityID))
		{
			int curSelectionID = ((activityID == 60001) ? 60002 : 60001);
			if (IsUnlock(curSelectionID))
			{
				AzurWorld.scenarioManager.GlobalData.CurSelectionID = curSelectionID;
				activityID = curSelectionID;
			}
		}
		m_stateCtrl.SetToUIState(activityID.ToString());
		if (TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityID).ptShopId > 0)
		{
			m_activePtshop.Value = true;
			m_modulePTShopButton.OnRefreshData(activityID);
		}
		else
		{
			m_activePtshop.Value = false;
		}
		m_superWidthCtrl.ChangeStatus(ResolutionUtility.CheckSuperWidthScreen() ? 1 : 0);
		if (gameObject.activeInHierarchy)
		{
			if (TimeUtility.IsCrossDay("Scenario_Activity_Main_Daily"))
			{
				PlayAnimation("anim_scenario_main_in_first");
				TimeUtility.UpdateCrossDay("Scenario_Activity_Main_Daily");
			}
			else
			{
				PlayAnimation("anim_scenario_main_in_normal");
			}
		}
		if (activityID == 60001)
		{
			AudioManager.Play("Play_Music_GamePlay_Cul_101010_Interface");
		}
		else
		{
			AudioManager.Play("Play_Music_Gameplay_Cul_104001_Interface");
		}
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Open");
	}

	public override void OnClose()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioTrueEnding_{60001}");
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioTrueEnding_{60002}");
		base.OnClose();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskFinished, OnTaskFinish);
		AudioManager.Play("Stop_Music_GamePlay_Cul_101010_Interface");
		AudioManager.Play("Stop_Music_Gameplay_Cul_104001_Interface");
	}

	public override void OnShow()
	{
		base.OnShow();
		BindTrueEndingReddots();
		SetData();
		if (isBacktoShow)
		{
			PlayShowAnimation();
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Back");
		}
		else
		{
			isBacktoShow = true;
		}
		RefreshTopbar();
	}

	public override void OnHide()
	{
		base.OnHide();
		UISceneManager.SetSceneVisible();
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityID).name.value);
		RefreshTopbar();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void BindTrueEndingReddots()
	{
		BindTrueEndingReddot(60001, m_reddotRoot101001);
		BindTrueEndingReddot(60002, m_reddotRoot104001);
	}

	private void BindTrueEndingReddot(int activityId, RectTransform root)
	{
		string id = $"ScenarioTrueEnding_{activityId}";
		AzurWorld.RedDotMgr.BindRedDotRenderer(id, new RedDotRenderConfig(root, default, ERedDotRenderType.Normal, ERedDotPosition.Center));
		AzurWorld.RedDotMgr.MarkDirty(id);
	}

	private bool IsUnlock(int activityID)
	{
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(activityID, out var gameEventData) && gameEventData.HasEventData)
		{
			int guideTaskId = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityID).guideTaskId;
			if (guideTaskId == 0 || AzurWorld.TaskMgr.IsFinishTask(guideTaskId))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshEntranceState()
	{
		bool flag = IsUnlock(60001);
		bool flag2 = IsUnlock(60002);
		if (flag & flag2)
		{
			m_toggle101001.Value = true;
			m_toggle104001.Value = true;
		}
		else if (!flag && !flag2)
		{
			UIManager.Close(name);
		}
		else
		{
			m_toggle101001.Value = false;
			m_toggle104001.Value = false;
		}
	}

	private void RefreshTopbar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityID).name.value);
		if (activityID == 60001)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarIcon("Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_ScenarioMain_xiaoyu.png");
			AzurWorld.IntegrateMgr.TopBarModule.setTopBarThemeStyle(2);
		}
		else
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarIcon("Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_ScenarioMain_qiandai.png");
			AzurWorld.IntegrateMgr.TopBarModule.setTopBarThemeStyle(1);
		}
	}

	private void OnTaskFinish(ETaskEvent id, VarList args)
	{
		RefreshEntranceState();
	}

	private void OnChangeActivity()
	{
		AzurWorld.scenarioManager.GlobalData.CurSelectionID = activityID;
		m_moduleActivityFuncEntries.Value.RefreshState();
		PlayShowAnimation();
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Back");
		RefreshTopbar();
		if (activityID == 60001)
		{
			AudioManager.Play("Play_Music_GamePlay_Cul_101010_Interface");
			AudioManager.Play("Stop_Music_Gameplay_Cul_104001_Interface");
		}
		else
		{
			AudioManager.Play("Play_Music_Gameplay_Cul_104001_Interface");
			AudioManager.Play("Stop_Music_GamePlay_Cul_101010_Interface");
		}
	}

	private void OnBtnSwitch()
	{
		activityID = ((activityID == 60001) ? 60002 : 60001);
		m_stateCtrl.SetToUIState(activityID.ToString());
		OnChangeActivity();
	}

	private void PlayShowAnimation()
	{
		if (m_animRoot != null)
		{
			AnimationState animationState = m_animRoot.get_Item("anim_scenario_main_in_first");
			AnimationState animationState2 = m_animRoot.get_Item("anim_scenario_main_show");
			if (animationState != null && animationState2 != null && m_animRoot.Play("anim_scenario_main_in_first"))
			{
				animationState.time = animationState.length;
				m_animRoot.Sample();
				m_animRoot.Stop("anim_scenario_main_show");
				if (m_animRoot.Play("anim_scenario_main_show"))
				{
					return;
				}
			}
		}
		StopAnimation("anim_scenario_main_show");
		PlayAnimation("anim_scenario_main_show");
	}

	private void OnEnterBtnSettlement()
	{
		AudioManager.Play("Play_SFX_System_UI_Cul_104001_Hover_Butterfly");
	}

	private void SetData()
	{
		UISceneManager.SetSceneVisible();
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
	}
}

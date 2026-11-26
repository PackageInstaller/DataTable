using Azur.Gameplay;
using CriWare;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("PageRaisingScenarioMain")]
public class PageRaisingScenarioMain : PageRaisingScenarioMainBase<CellRaisingDayActionItem, ModuleRaisingTrainReady>
{
	protected const string IMG_LEFT_DAY = "img_leftDay";

	protected const string LIST_DAY_ACTIONS = "list_dayActions";

	protected const string BTN_SKILL = "btn_skill";

	protected const string BTN_TRAIN = "btn_train";

	protected const string BTN_REST = "btn_rest";

	protected const string MODULE_ACTOR_INFO = "module_actorInfo";

	protected const string GO_TRIAL_INFO = "go_trialInfo";

	protected const string GO_TRAIN_DAY = "go_trainDay";

	protected const string GO_ACTOR_INFO = "go_actorInfo";

	protected const string GO_DAY_ACTIONS = "go_dayActions";

	protected const string TXT_LEFT_ACTION = "txt_leftAction";

	protected const string MODULE_ACTOR_TIP = "module_actorTip";

	protected const string MODULE_TRIAL_INFO = "module_trialInfo";

	protected const string GO_TRAIN_READY = "go_trainReady";

	protected const string MODULE_TRAIN_READY = "module_trainReady";

	protected const string MODULE_TRAIN_RESULT = "module_trainResult";

	protected const string GO_TRAIN_INFO = "go_trainInfo";

	protected const string GO_VIDEO = "go_video";

	protected const string GO_TRAIN_RESULT = "go_trainResult";

	protected const string GO_MASK = "go_mask";

	protected const string GO_BUR_MASK = "go_burMask";

	protected const string MODULE_ACTOR_INFO_TRIAN_DAY = "module_ActorInfoTrianDay";

	protected const string GO_MODULE_ACTOR_INFO_TRIAN_DAY = "go_moduleActorInfoTrianDay";

	protected const string GO_BTNSKILL_ENTER = "go_btnskillEnter";

	protected const string TXT_DAY_ACTION_LEFT_DESC = "txt_dayActionLeftDesc";

	protected const string GO_DIALOG = "go_dialog";

	protected const string BTN_TRAIN_ENTER = "btn_trainEnter";

	protected const string BTN_REST_ENTER = "btn_restEnter";

	protected const string BTN_TRAIN_EXIT = "btn_trainExit";

	protected const string BTN_REST_EXIT = "btn_restExit";

	protected const string GO_BOARD = "go_board";

	protected const string TXT_TXTDAY_DESC = "txt_txtdayDesc";

	protected const string TXT_SKILL_BTNDESC = "txt_skillBtndesc";

	protected const string GO_BG_PC = "go_bgPc";

	protected const string GO_BG_MOBILE = "go_bgMobile";

	protected const string MODULE_ASSIST_PANEL = "module_assist_panel";

	protected const string BTN_CHARACTER = "btn_character";

	protected const string GO_CHARACTER = "go_character";

	protected const string MODULE_SCENARIO_MOOD_UP = "moduleScenarioMoodUp";

	protected LImageBinderWrap<string> m_imgLeftDay;

	protected LListBinderModuleWrap<CellRaisingDayActionItem> m_listDayActions;

	protected LButtonBinderWrap<UnityAction> m_btnSkill;

	protected LButtonBinderWrap<UnityAction> m_btnTrain;

	protected LButtonBinderWrap<UnityAction> m_btnRest;

	protected UIBindingBinderWrap<ModuleRaisingActorInfo> m_moduleActorInfo;

	protected GameObjectBinderWrapBool m_goTrialInfo;

	protected GameObjectBinderWrapBool m_goTrainDay;

	protected GameObjectBinderWrapBool m_goActorInfo;

	protected GameObjectBinderWrapBool m_goDayActions;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLeftAction;

	protected UIBindingBinderWrap<ModuleRaisingActorTip> m_moduleActorTip;

	protected UIBindingBinderWrap<ModuleRaisingScenarioTrialInfo> m_moduleTrialInfo;

	protected GameObjectBinderWrapBool m_goTrainReady;

	protected UIBindingBinderWrap<ModuleRaisingTrainReady> m_moduleTrainReady;

	protected UIBindingBinderWrap<ModuleRaisingResult> m_moduleTrainResult;

	protected GameObjectBinderWrapBool m_goTrainInfo;

	protected GameObjectBinderWrapBool m_goVideo;

	protected GameObjectBinderWrapBool m_goTrainResult;

	protected GameObjectBinderWrapBool m_goMask;

	protected GameObjectBinderWrapBool m_goBurMask;

	protected UIBindingBinderWrap<ModuleRaisingActorInfoTrainDay> m_moduleActorInfoTrianDay;

	protected GameObjectBinderWrapBool m_goModuleActorInfoTrianDay;

	protected GameObjectBinderWrapBool m_goBtnskillEnter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDayActionLeftDesc;

	protected GameObjectBinderWrapBool m_goDialog;

	protected LButtonBinderWrap<UnityAction> m_btnTrainEnter;

	protected LButtonBinderWrap<UnityAction> m_btnRestEnter;

	protected LButtonBinderWrap<UnityAction> m_btnTrainExit;

	protected LButtonBinderWrap<UnityAction> m_btnRestExit;

	protected GameObjectBinderWrapBool m_goBoard;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTxtdayDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillBtndesc;

	protected GameObjectBinderWrapBool m_goBgPc;

	protected GameObjectBinderWrapBool m_goBgMobile;

	protected UIBindingBinderWrap<ModuleAssistHeroDisplayPanel> m_moduleAssistPanel;

	protected LButtonBinderWrap<UnityAction> m_btnCharacter;

	protected GameObjectBinderWrapBool m_goCharacter;

	protected UIBindingBinderWrap<ModuleScenarioMoodUp> m_moduleScenarioMoodUp;

	protected const string ANIMATOR_BTN_TRAIN = "animator_btnTrain";

	protected const string AIME_ROOT = "aime_root";

	protected const string VIDEO = "video";

	protected const string BG_VIDEO = "bg_video";

	protected const string DIRECTOR = "director";

	protected const string STATUS_CTRL = "statusCtrl";

	protected Animator m_animatorBtnTrain;

	protected Animation m_aimeRoot;

	protected CriManaMovieControllerForUI m_video;

	protected LImage m_bgVideo;

	protected PlayableDirector m_director;

	protected LStatusCtrl m_statusCtrl;

	protected override ModuleRaisingTrainReady ModuleTrainReady => m_moduleTrainReady.Value;

	protected override ModuleRaisingResult ModuleTrainResult => m_moduleTrainResult.Value;

	protected override Animator AnimatorBtnTrain => m_animatorBtnTrain;

	protected override Animation AimeRoot => m_aimeRoot;

	protected override CriManaMovieControllerForUI Video => m_video;

	protected override LImage BgVideo => m_bgVideo;

	protected override PlayableDirector Director => m_director;

	protected override LStatusCtrl StatusCtrl => m_statusCtrl;

	protected override int Dialog_FirstEnter => 1;

	protected override int Dialog_Normal => 2;

	protected override int Dialog_LowStamina => 3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animatorBtnTrain = bind.GetComponent<Animator>("animator_btnTrain");
		m_aimeRoot = bind.GetComponent<Animation>("aime_root");
		m_video = bind.GetComponent<CriManaMovieControllerForUI>("video");
		m_bgVideo = bind.GetComponent<LImage>("bg_video");
		m_director = bind.GetComponent<PlayableDirector>("director");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("statusCtrl");
		m_imgLeftDay = new LImageBinderWrap<string>("img_leftDay", bind);
		m_listDayActions = new LListBinderModuleWrap<CellRaisingDayActionItem>("list_dayActions", bind, this);
		m_btnSkill = new LButtonBinderWrap<UnityAction>("btn_skill", bind);
		m_btnTrain = new LButtonBinderWrap<UnityAction>("btn_train", bind);
		m_btnRest = new LButtonBinderWrap<UnityAction>("btn_rest", bind);
		m_moduleActorInfo = new UIBindingBinderWrap<ModuleRaisingActorInfo>("module_actorInfo", bind, this);
		m_goTrialInfo = new GameObjectBinderWrapBool("go_trialInfo", bind);
		m_goTrainDay = new GameObjectBinderWrapBool("go_trainDay", bind);
		m_goActorInfo = new GameObjectBinderWrapBool("go_actorInfo", bind);
		m_goDayActions = new GameObjectBinderWrapBool("go_dayActions", bind);
		m_txtLeftAction = new LTextMeshProUGUIBinderWrap<string>("txt_leftAction", bind);
		m_moduleActorTip = new UIBindingBinderWrap<ModuleRaisingActorTip>("module_actorTip", bind, this);
		m_moduleTrialInfo = new UIBindingBinderWrap<ModuleRaisingScenarioTrialInfo>("module_trialInfo", bind, this);
		m_goTrainReady = new GameObjectBinderWrapBool("go_trainReady", bind);
		m_moduleTrainReady = new UIBindingBinderWrap<ModuleRaisingTrainReady>("module_trainReady", bind, this);
		m_moduleTrainResult = new UIBindingBinderWrap<ModuleRaisingResult>("module_trainResult", bind, this);
		m_goTrainInfo = new GameObjectBinderWrapBool("go_trainInfo", bind);
		m_goVideo = new GameObjectBinderWrapBool("go_video", bind);
		m_goTrainResult = new GameObjectBinderWrapBool("go_trainResult", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_goBurMask = new GameObjectBinderWrapBool("go_burMask", bind);
		m_moduleActorInfoTrianDay = new UIBindingBinderWrap<ModuleRaisingActorInfoTrainDay>("module_ActorInfoTrianDay", bind, this);
		m_goModuleActorInfoTrianDay = new GameObjectBinderWrapBool("go_moduleActorInfoTrianDay", bind);
		m_goBtnskillEnter = new GameObjectBinderWrapBool("go_btnskillEnter", bind);
		m_txtDayActionLeftDesc = new LTextMeshProUGUIBinderWrap<string>("txt_dayActionLeftDesc", bind);
		m_goDialog = new GameObjectBinderWrapBool("go_dialog", bind);
		m_btnTrainEnter = new LButtonBinderWrap<UnityAction>("btn_trainEnter", bind);
		m_btnRestEnter = new LButtonBinderWrap<UnityAction>("btn_restEnter", bind);
		m_btnTrainExit = new LButtonBinderWrap<UnityAction>("btn_trainExit", bind);
		m_btnRestExit = new LButtonBinderWrap<UnityAction>("btn_restExit", bind);
		m_goBoard = new GameObjectBinderWrapBool("go_board", bind);
		m_txtTxtdayDesc = new LTextMeshProUGUIBinderWrap<string>("txt_txtdayDesc", bind);
		m_txtSkillBtndesc = new LTextMeshProUGUIBinderWrap<string>("txt_skillBtndesc", bind);
		m_goBgPc = new GameObjectBinderWrapBool("go_bgPc", bind);
		m_goBgMobile = new GameObjectBinderWrapBool("go_bgMobile", bind);
		m_moduleAssistPanel = new UIBindingBinderWrap<ModuleAssistHeroDisplayPanel>("module_assist_panel", bind, this);
		m_btnCharacter = new LButtonBinderWrap<UnityAction>("btn_character", bind);
		m_goCharacter = new GameObjectBinderWrapBool("go_character", bind);
		m_moduleScenarioMoodUp = new UIBindingBinderWrap<ModuleScenarioMoodUp>("moduleScenarioMoodUp", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDayActions.Dispose();
		m_moduleActorInfo.Dispose();
		m_moduleActorTip.Dispose();
		m_moduleTrialInfo.Dispose();
		m_moduleTrainReady.Dispose();
		m_moduleTrainResult.Dispose();
		m_moduleActorInfoTrianDay.Dispose();
		m_moduleAssistPanel.Dispose();
		m_moduleScenarioMoodUp.Dispose();
	}

	protected override ref LListBinderModuleWrap<CellRaisingDayActionItem> ListDayActions()
	{
		return ref m_listDayActions;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnSkill()
	{
		return ref m_btnSkill;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnTrain()
	{
		return ref m_btnTrain;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnRest()
	{
		return ref m_btnRest;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnCharacter()
	{
		return ref m_btnCharacter;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnTrainEnter()
	{
		return ref m_btnTrainEnter;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnRestEnter()
	{
		return ref m_btnRestEnter;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnTrainExit()
	{
		return ref m_btnTrainExit;
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnRestExit()
	{
		return ref m_btnRestExit;
	}

	protected override ref GameObjectBinderWrapBool GoBoard()
	{
		return ref m_goBoard;
	}

	protected override ref GameObjectBinderWrapBool GoBgPc()
	{
		return ref m_goBgPc;
	}

	protected override ref GameObjectBinderWrapBool GoBgMobile()
	{
		return ref m_goBgMobile;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtLeftAction()
	{
		return ref m_txtLeftAction;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtDayActionLeftDesc()
	{
		return ref m_txtDayActionLeftDesc;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtDayDesc()
	{
		return ref m_txtTxtdayDesc;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtSkillBtnDesc()
	{
		return ref m_txtSkillBtndesc;
	}

	protected override ref UIBindingBinderWrap<ModuleRaisingActorTip> ModuleActorTip()
	{
		return ref m_moduleActorTip;
	}

	protected override ref UIBindingBinderWrap<ModuleAssistHeroDisplayPanel> AssistPanel()
	{
		return ref m_moduleAssistPanel;
	}

	protected override void PlayPersonalAnim()
	{
		base.PlayPersonalAnim();
		switch (Random.Range(0, 2))
		{
		case 0:
			AzurWorld.scenarioManager.ScenarioStage.Play("Personal1");
			break;
		case 1:
			AzurWorld.scenarioManager.ScenarioStage.Play("Personal3");
			break;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.scenarioManager.ScenarioStage.Play("Idle");
	}

	protected override void RefreshView_DayLeft()
	{
		m_imgLeftDay.Value = string.Format($"Scenario/tex_cul101010_trial02_word_00{dayLeft}.png");
	}
}

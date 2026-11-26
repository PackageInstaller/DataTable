using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_Scenario : ModuleGameEvent_Base
{
	protected const string ACTIVE_LOCK = "activeLock";

	protected const string ACTIVE_GO = "activeGo";

	protected const string ACTIVE_SUPER_WIDTH = "activeSuperWidth";

	protected const string TEXT_DESC = "textDesc";

	protected const string TEXT_LEFT_TIME = "text_left_time";

	protected const string CONDITION_LIST = "condition_list";

	protected const string LIST_REWARD = "listReward";

	protected const string ACTIVE_MODULE_PT_SHOP = "active_modulePTShop";

	protected const string MODULE_PT_SHOP = "modulePTShop";

	protected const string ON_CLICK_GO = "OnClick_Go";

	protected const string ON_CLICK_HELP = "OnClick_help";

	protected const string ON_CLICK_REWARD = "OnClick_reward";

	protected const string ON_CLICK_TASK = "OnClick_task";

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeGo;

	protected LToggleBinderWrapBool m_activeSuperWidth;

	protected LTextMeshProUGUIBinderWrap<string> m_textDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_textLeftTime;

	protected LListBinderModuleWrap<CellLightLockCondition> m_conditionList;

	protected LListBinderModuleWrap<CellIconBag> m_listReward;

	protected GameObjectBinderWrapBool m_activeModulePtshop;

	protected UIBindingBinderWrap<ModulePTShopActButton> m_modulePTShop;

	protected LButtonBinderWrap<UnityAction> m_onClickGo;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickTask;

	protected new const string IMG_TITLE = "img_title";

	protected new const string IMG_KV_BG = "img_kv_bg";

	protected const string REDDOT_REWARD = "reddotReward";

	protected const string REDDOT_TASK = "reddotTask";

	protected const string TRANS_GO_BTN = "transGoBtn";

	protected new LImage m_imgTitle;

	protected new LImage m_imgKvBg;

	protected RectTransform m_reddotReward;

	protected RectTransform m_reddotTask;

	protected RectTransform m_transGoBtn;

	private TimerComponent timer;

	private int actId;

	private int m_taskId;

	private int m_helpGroupId;

	private TDGameEvents m_gameEventData;

	private List<(int, string)> mShowCdtList = new List<(int, string)>();

	private List<RewardData> m_rewardDataList = new List<RewardData>();

	private bool m_reddotBind;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgTitle = bind.GetComponent<LImage>("img_title");
		m_imgKvBg = bind.GetComponent<LImage>("img_kv_bg");
		m_reddotReward = bind.GetComponent<RectTransform>("reddotReward");
		m_reddotTask = bind.GetComponent<RectTransform>("reddotTask");
		m_transGoBtn = bind.GetComponent<RectTransform>("transGoBtn");
		m_activeLock = new GameObjectBinderWrapBool("activeLock", bind);
		m_activeGo = new GameObjectBinderWrapBool("activeGo", bind);
		m_activeSuperWidth = new LToggleBinderWrapBool("activeSuperWidth", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("textDesc", bind);
		m_textLeftTime = new LTextMeshProUGUIBinderWrap<string>("text_left_time", bind);
		m_conditionList = new LListBinderModuleWrap<CellLightLockCondition>("condition_list", bind, this);
		m_listReward = new LListBinderModuleWrap<CellIconBag>("listReward", bind, this);
		m_activeModulePtshop = new GameObjectBinderWrapBool("active_modulePTShop", bind);
		m_modulePTShop = new UIBindingBinderWrap<ModulePTShopActButton>("modulePTShop", bind, this);
		m_onClickGo = new LButtonBinderWrap<UnityAction>("OnClick_Go", bind);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("OnClick_help", bind);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("OnClick_reward", bind);
		m_onClickTask = new LButtonBinderWrap<UnityAction>("OnClick_task", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_conditionList.Dispose();
		m_listReward.Dispose();
		m_modulePTShop.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_onClickGo.Add = _OnClickGo;
		m_onClickHelp.Add = _OnClickHelp;
		m_onClickReward.Add = _OnClickReward;
		m_onClickTask.Add = _OnClickTask;
		m_conditionList.SetOnAddAction(_OnConditionListAdd);
		m_listReward.SetOnAddAction(_OnRewardListAdd);
		timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioQuestReward_{actId}");
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"ScenarioSoulReward_{actId}");
		m_reddotBind = false;
		m_onClickGo.Remove = _OnClickGo;
		m_onClickHelp.Remove = _OnClickHelp;
		m_onClickReward.Remove = _OnClickReward;
		m_onClickTask.Remove = _OnClickTask;
		m_conditionList.SetOnAddAction(null);
		m_listReward.SetOnAddAction(null);
		_UnregisterGoBtnReddot();
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		this.actId = actId;
		if (!m_reddotBind)
		{
			Transform transform = bind.Get<LButton>("OnClick_task").transform;
			RedDotRenderConfig config;
			if (transform != null)
			{
				RedDotManager redDotMgr = AzurWorld.RedDotMgr;
				string id = $"ScenarioQuestReward_{actId}";
				config = new RedDotRenderConfig(transform.transform)
				{
					position = ERedDotPosition.Custom,
					externalGameObject = m_reddotTask.gameObject
				};
				redDotMgr.BindRedDotRenderer(id, config);
			}
			Transform transform2 = bind.Get<LButton>("OnClick_reward").transform;
			if (transform2 != null)
			{
				RedDotManager redDotMgr2 = AzurWorld.RedDotMgr;
				string id2 = $"ScenarioSoulReward_{actId}";
				config = new RedDotRenderConfig(transform2.transform)
				{
					position = ERedDotPosition.Custom,
					externalGameObject = m_reddotReward.gameObject
				};
				redDotMgr2.BindRedDotRenderer(id2, config);
			}
			m_reddotBind = true;
		}
		if (UIManager.IsPageInStackTop(GetParentPageName()))
		{
			AzurWorld.scenarioManager.GlobalData.CurSelectionID = actId;
		}
		timer.AddTimer("GameEvent_Scenario_Timer", OnRefreshTimer, 1f);
		m_gameEventData = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(actId);
		if (m_gameEventData == null)
		{
			return;
		}
		m_textDesc.Value = m_gameEventData.desc.value;
		m_helpGroupId = m_gameEventData.help;
		m_taskId = m_gameEventData.guideTaskId;
		m_activeSuperWidth.Value = AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen();
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData);
		if (gameEventData.IsUnlock())
		{
			m_activeLock.Value = false;
			m_rectPreUnLock?.gameObject.SetActive(value: false);
			m_activeGo.Value = true;
		}
		else
		{
			if (IsShowPreUnlock(actId))
			{
				m_preUnlock.OnRefreshData(actId);
				m_activeLock.Value = false;
				m_rectPreUnLock?.gameObject.SetActive(value: true);
			}
			else
			{
				m_activeLock.Value = true;
				m_rectPreUnLock?.gameObject.SetActive(value: false);
				_SetUpConditions();
			}
			m_activeGo.Value = false;
		}
		_SetUpRewards();
		_RefreshGoBtnReddot();
	}

	public override void UpdateReddotState(int actId)
	{
		base.UpdateReddotState(actId);
		bool ptShopReddotState = false;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
		{
			ptShopReddotState = gameEventData.GetPtShopRedState();
		}
		m_modulePTShop.Value.SetPtShopReddotState(ptShopReddotState);
	}

	public override bool SetPtShopButton(int actId, int ptShopId, int currencyId)
	{
		m_modulePTShop.Value.OnRefreshData(actId);
		return true;
	}

	private void _SetUpConditions()
	{
		mShowCdtList.Clear();
		List<List<int>> list = AzurWorld.ConditionMgr.ParseConditionStrGroup(m_gameEventData.condition);
		for (int i = 0; i < list.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(list.get_Item(i)) && i < m_gameEventData.lockJump.Count && i < m_gameEventData.lockText.Count)
			{
				mShowCdtList.Add((m_gameEventData.lockJump.get_Item(i), m_gameEventData.lockText.get_Item(i).value));
			}
		}
		m_conditionList.Count = mShowCdtList.Count;
	}

	private void _SetUpRewards()
	{
		RectTransform rectTransform = bind.Get<LList>("listReward").gameObject.transform as RectTransform;
		rectTransform.anchoredPosition = new Vector2(0f, rectTransform.anchoredPosition.y);
		m_rewardDataList = DataUtil.ParseRewardConfig(m_gameEventData.rewardShow);
		m_listReward.Count = m_rewardDataList.Count;
	}

	private void OnRefreshTimer(float t)
	{
		bind.Get<LTextMeshProUGUI>("text_left_time");
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
		{
			if (TimeUtility.NowServer > (double)gameEventData.EndTime)
			{
				bind.SetString("text_left_time", TDWordsTable.Get("ui_game_events_day_attendance_end"));
				return;
			}
			TDWordsTable.Get("ui_game_events_day_attendance_time");
			string val = TimeUtility.LeftCountdownShow(gameEventData.EndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			bind.SetString("text_left_time", val);
		}
	}

	private void _RefreshGoBtnReddot()
	{
		if (!(m_transGoBtn == null) && actId != 0)
		{
			string t = $"GameAct_Scenario_PreTask_{actId}";
			LuaShitManager.L_ReddotManager.DoAction("registerDynamicReddot", m_transGoBtn, t);
			LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Scenario_PreTask_%s", t2: true);
		}
	}

	private void _UnregisterGoBtnReddot()
	{
		if (!(m_transGoBtn == null) && actId != 0)
		{
			string t = $"GameAct_Scenario_PreTask_{actId}";
			LuaShitManager.L_ReddotManager.DoAction("unregisterDynamicReddot", m_transGoBtn, t);
		}
	}

	private void _ClearPreTaskReddot()
	{
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData) && gameEventData is GameEventData_Scenario gameEventData_Scenario)
		{
			gameEventData_Scenario.ClearScenarioPreTaskReddot();
			_RefreshGoBtnReddot();
		}
	}

	private void _OnConditionListAdd(GameObject go, int index, bool isAnim, CellLightLockCondition cell)
	{
		if (index >= 0 && index < m_conditionList.Count)
		{
			cell.UpdateView(mShowCdtList.get_Item(index).Item1, mShowCdtList.get_Item(index).Item2);
		}
	}

	private void _OnRewardListAdd(GameObject go, int index, bool isAnim, CellIconBag cell)
	{
		if (index >= 0 && index < m_rewardDataList.Count)
		{
			RewardData rewardData = m_rewardDataList.get_Item(index);
			cell.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
		}
	}

	private void _OnClickGo()
	{
		if (m_taskId == 0 || AzurWorld.TaskMgr.IsFinishTask(m_taskId))
		{
			_ClearPreTaskReddot();
			UIManager.Open<PageActivityScenarioMain>();
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("gameevents_cul_task_unlock_tips", m_gameEventData.name.value, TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_taskId).name.value);
		pageCommonTipParams.confirmCallback = _OnClickConfirm;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void _OnClickConfirm()
	{
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.GlobalData.CurSelectionID);
		if (data != null)
		{
			AzurWorld.DungeonMgr.CreateDungeon(data.taskDungeon, 1);
		}
	}

	private void _OnClickHelp()
	{
		if (m_helpGroupId != 0)
		{
			PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
			pageCommonIntroductionNewParams.groupId = m_helpGroupId;
			UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
		}
	}

	private void _OnClickReward()
	{
		UIManager.Open<PageScenarioSoulEssenceReward_New>();
	}

	private void _OnClickTask()
	{
		if (actId == 60001)
		{
			UIManager.Open<PageScenarioQuestReward>();
		}
		else
		{
			UIManager.Open<PageScenarioQuestReward_Qiandai>();
		}
	}
}

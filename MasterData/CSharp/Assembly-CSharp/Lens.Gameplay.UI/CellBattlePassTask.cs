using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellBattlePassTask : UIModule
{
	private const string TXT_PROGRESS = "txtProgress";

	private const string TXT_EXP = "txtExp";

	private const string TXT_DESC = "txtDesc";

	private const string TXT_REMAIN_TIME = "txtRemainTime";

	private const string ON_CLICK_JUMP = "onClickJump";

	private const string ON_CLICK_GET = "onClickGet";

	private const string ACTIVE_GET_BTN = "activeGetBtn";

	private const string ACTIVE_JUMP_BTN = "activeJumpBtn";

	private const string TXT_STATE = "txtState";

	private const string ACTIVE_TXT_STATE = "activeTxtState";

	private const string ACTIVE_TIME = "activeTime";

	private const string ACTIVE_NO_TIME = "activeNoTime";

	private const string COLOR_DESC = "colorDesc";

	private const string ACTIVE_PROGRESS = "activeProgress";

	private const string ACTIVE_COMPLETE = "activeComplete";

	private const string ACTIVE_FAILURE = "activeFailure";

	private const string COLOR_EXP = "colorExp";

	private const string COLOR_STATE = "colorState";

	private const string COLOR_EN = "colorEn";

	private const string ACTIVE_MASK = "activeMask";

	private const string ACTIVE_GAINABLE = "activeGainable";

	private const string ACTIVE_NORMAL = "activeNormal";

	private const string TXT_GAINABLE_TIME = "txtGainableTime";

	private const string ACTIVE_DOING = "activeDoing";

	private const string ACTIVE_TIME2 = "activeTime2";

	private const string ACTIVE_NO_TIME2 = "activeNoTime2";

	private const string ON_CLICK_ANIM_ROOT = "onClickAnimRoot";

	private const string ON_ANIM_ROOT_SELECTED = "onAnimRootSelected";

	private const string ON_ANIM_ROOT_DESELECTED = "onAnimRootDeselected";

	private LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	private LTextMeshProUGUIBinderWrap<string> m_txtExp;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	private LButtonBinderWrap<UnityAction> m_onClickJump;

	private LButtonBinderWrap<UnityAction> m_onClickGet;

	private GameObjectBinderWrapBool m_activeGetBtn;

	private GameObjectBinderWrapBool m_activeJumpBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtState;

	private GameObjectBinderWrapBool m_activeTxtState;

	private GameObjectBinderWrapBool m_activeTime;

	private GameObjectBinderWrapBool m_activeNoTime;

	private LTextMeshProUGUIBinderWrapColor m_colorDesc;

	private GameObjectBinderWrapBool m_activeProgress;

	private GameObjectBinderWrapBool m_activeComplete;

	private GameObjectBinderWrapBool m_activeFailure;

	private LTextMeshProUGUIBinderWrapColor m_colorExp;

	private LTextMeshProUGUIBinderWrapColor m_colorState;

	private LTextMeshProUGUIBinderWrapColor m_colorEn;

	private GameObjectBinderWrapBool m_activeMask;

	private GameObjectBinderWrapBool m_activeGainable;

	private GameObjectBinderWrapBool m_activeNormal;

	private LTextMeshProUGUIBinderWrap<string> m_txtGainableTime;

	private GameObjectBinderWrapBool m_activeDoing;

	private GameObjectBinderWrapBool m_activeTime2;

	private GameObjectBinderWrapBool m_activeNoTime2;

	private LButtonBinderWrap<UnityAction> m_onClickAnimRoot;

	private LButtonBinderWrap<UnityAction> m_onAnimRootSelected;

	private LButtonBinderWrap<UnityAction> m_onAnimRootDeselected;

	private const string L_GRID_ANIM_CELL_TASK = "LGridAnimCell_Task";

	private const string RECT_BTN_GET = "rect_btnGet";

	private const string RECT_BTN_JUMP = "rect_btnJump";

	private LGridAnimCell m_lgridAnimCellTask;

	private RectTransform m_rectBtnGet;

	private RectTransform m_rectBtnJump;

	private int m_cacheTaskId;

	private TDBattlePassTask m_cacheTaskCfg;

	private BattlePassTaskInfo m_cacheTaskInfo;

	private string m_cacheRedDotStr;

	private TimerComponent timerComp;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_lgridAnimCellTask = bind.GetComponent<LGridAnimCell>("LGridAnimCell_Task");
		m_rectBtnGet = bind.GetComponent<RectTransform>("rect_btnGet");
		m_rectBtnJump = bind.GetComponent<RectTransform>("rect_btnJump");
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txtProgress", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txtExp", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_onClickJump = new LButtonBinderWrap<UnityAction>("onClickJump", bind);
		m_onClickGet = new LButtonBinderWrap<UnityAction>("onClickGet", bind);
		m_activeGetBtn = new GameObjectBinderWrapBool("activeGetBtn", bind);
		m_activeJumpBtn = new GameObjectBinderWrapBool("activeJumpBtn", bind);
		m_txtState = new LTextMeshProUGUIBinderWrap<string>("txtState", bind);
		m_activeTxtState = new GameObjectBinderWrapBool("activeTxtState", bind);
		m_activeTime = new GameObjectBinderWrapBool("activeTime", bind);
		m_activeNoTime = new GameObjectBinderWrapBool("activeNoTime", bind);
		m_colorDesc = new LTextMeshProUGUIBinderWrapColor("colorDesc", bind);
		m_activeProgress = new GameObjectBinderWrapBool("activeProgress", bind);
		m_activeComplete = new GameObjectBinderWrapBool("activeComplete", bind);
		m_activeFailure = new GameObjectBinderWrapBool("activeFailure", bind);
		m_colorExp = new LTextMeshProUGUIBinderWrapColor("colorExp", bind);
		m_colorState = new LTextMeshProUGUIBinderWrapColor("colorState", bind);
		m_colorEn = new LTextMeshProUGUIBinderWrapColor("colorEn", bind);
		m_activeMask = new GameObjectBinderWrapBool("activeMask", bind);
		m_activeGainable = new GameObjectBinderWrapBool("activeGainable", bind);
		m_activeNormal = new GameObjectBinderWrapBool("activeNormal", bind);
		m_txtGainableTime = new LTextMeshProUGUIBinderWrap<string>("txtGainableTime", bind);
		m_activeDoing = new GameObjectBinderWrapBool("activeDoing", bind);
		m_activeTime2 = new GameObjectBinderWrapBool("activeTime2", bind);
		m_activeNoTime2 = new GameObjectBinderWrapBool("activeNoTime2", bind);
		m_onClickAnimRoot = new LButtonBinderWrap<UnityAction>("onClickAnimRoot", bind);
		m_onAnimRootSelected = new LButtonBinderWrap<UnityAction>("onAnimRootSelected", bind);
		m_onAnimRootDeselected = new LButtonBinderWrap<UnityAction>("onAnimRootDeselected", bind);
	}

	public override void Created()
	{
		timerComp = AddComponent<TimerComponent>();
		m_onClickJump.Add = OnClickJump;
		m_onClickGet.Add = OnClickGet;
		m_onClickAnimRoot.Add = OnGamepadClickCell;
		m_onAnimRootSelected.Add = OnGamepadSelectCell;
		m_onAnimRootDeselected.Add = OnGamepadDeselectCell;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		ClearShortKeyFlag();
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
		ClearShortKeyFlag();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void SetData(int taskId)
	{
		m_cacheTaskId = taskId;
		m_cacheTaskCfg = store.GetTaskCfg(taskId);
		m_cacheTaskInfo = store.GetTaskInfo(taskId);
		RefreshInfo();
	}

	private void RefreshInfo()
	{
		m_txtDesc.Value = m_cacheTaskCfg.desc.value;
		m_txtProgress.Value = store.GetTaskProgressStr(m_cacheTaskId);
		string exp = m_cacheTaskCfg.exp;
		List<List<int>> retList = new List<List<int>>();
		exp.ToListList(ref retList);
		if (retList.Count > 0 && retList.get_Item(0).Count > 2)
		{
			m_txtExp.Value = $"{retList.get_Item(0).get_Item(2)}";
		}
		RefreshState();
	}

	private void RefreshState()
	{
		BattlePassTaskInfo.TaskState taskState = store.GetTaskState(m_cacheTaskId);
		if (store.IsMaxLevel() && taskState != BattlePassTaskInfo.TaskState.Expired)
		{
			ShowMaxLevelState();
		}
		else
		{
			switch (taskState)
			{
			case BattlePassTaskInfo.TaskState.Finish:
				ShowRewardableState();
				break;
			case BattlePassTaskInfo.TaskState.Reward:
				ShowRewardedState();
				break;
			case BattlePassTaskInfo.TaskState.Expired:
				ShowExpiredState();
				break;
			default:
				ShowInProgressState();
				break;
			}
		}
		RefreshRemainTime();
	}

	private void ShowMaxLevelState()
	{
		m_activeGetBtn.Value = false;
		m_activeJumpBtn.Value = false;
		m_activeDoing.Value = false;
		m_activeGainable.Value = false;
		m_activeNormal.Value = true;
		m_activeMask.Value = true;
		BattlePassTaskInfo.TaskState state = m_cacheTaskInfo.state;
		if (state != BattlePassTaskInfo.TaskState.Begin && state == BattlePassTaskInfo.TaskState.Reward)
		{
			m_activeComplete.Value = true;
			m_activeFailure.Value = false;
			m_activeProgress.Value = false;
		}
		else
		{
			m_activeComplete.Value = false;
			m_activeFailure.Value = false;
			m_activeProgress.Value = true;
			m_txtProgress.Value = store.GetTaskProgressStr(m_cacheTaskId);
		}
		m_colorDesc.Value = (ColorUtility.TryParseHtmlString("#7a8189", out var color) ? color : Color.white);
		m_colorExp.Value = (ColorUtility.TryParseHtmlString("#6a7783", out color) ? color : Color.white);
		m_colorState.Value = (ColorUtility.TryParseHtmlString("#929fab", out color) ? color : Color.white);
		m_colorEn.Value = (ColorUtility.TryParseHtmlString("#c1c9d1", out color) ? color : Color.white);
		m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_levelmax_left");
	}

	private void ShowRewardableState()
	{
		m_activeGetBtn.Value = true;
		m_activeJumpBtn.Value = false;
		m_activeDoing.Value = false;
		m_activeGainable.Value = true;
		m_activeNormal.Value = false;
		m_activeComplete.Value = true;
		m_activeFailure.Value = false;
		m_activeProgress.Value = false;
		m_activeMask.Value = false;
		m_colorDesc.Value = (ColorUtility.TryParseHtmlString("#ffffff", out var color) ? color : Color.white);
		m_colorExp.Value = (ColorUtility.TryParseHtmlString("#8a6437", out color) ? color : Color.white);
		m_colorState.Value = (ColorUtility.TryParseHtmlString("#ffffff", out color) ? color : Color.white);
		m_colorEn.Value = (ColorUtility.TryParseHtmlString("#ffffff", out color) ? color : Color.white);
		m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_task_claim");
	}

	private void ShowRewardedState()
	{
		m_activeGetBtn.Value = false;
		m_activeJumpBtn.Value = false;
		m_activeDoing.Value = false;
		m_activeGainable.Value = false;
		m_activeNormal.Value = true;
		m_activeComplete.Value = true;
		m_activeFailure.Value = false;
		m_activeProgress.Value = false;
		m_activeMask.Value = true;
		m_colorDesc.Value = (ColorUtility.TryParseHtmlString("#7a8189", out var color) ? color : Color.white);
		m_colorExp.Value = (ColorUtility.TryParseHtmlString("#6a7783", out color) ? color : Color.white);
		m_colorState.Value = (ColorUtility.TryParseHtmlString("#929fab", out color) ? color : Color.white);
		m_colorEn.Value = (ColorUtility.TryParseHtmlString("#e1ebf2", out color) ? color : Color.white);
		m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_task_claimed");
	}

	private void ShowExpiredState()
	{
		m_activeGetBtn.Value = false;
		m_activeJumpBtn.Value = false;
		m_activeDoing.Value = false;
		m_activeGainable.Value = false;
		m_activeNormal.Value = true;
		m_activeComplete.Value = false;
		m_activeFailure.Value = true;
		m_activeProgress.Value = false;
		m_activeMask.Value = true;
		m_colorDesc.Value = (ColorUtility.TryParseHtmlString("#7a8189", out var color) ? color : Color.white);
		m_colorExp.Value = (ColorUtility.TryParseHtmlString("#6a7783", out color) ? color : Color.white);
		m_colorState.Value = (ColorUtility.TryParseHtmlString("#929fab", out color) ? color : Color.white);
		m_colorEn.Value = (ColorUtility.TryParseHtmlString("#c1c9d1", out color) ? color : Color.white);
		m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_task_cease");
	}

	private void ShowInProgressState()
	{
		bool flag = m_cacheTaskCfg.commonJump != 0;
		m_activeGetBtn.Value = false;
		m_activeJumpBtn.Value = flag;
		m_activeDoing.Value = !flag;
		m_activeGainable.Value = false;
		m_activeNormal.Value = true;
		m_activeComplete.Value = false;
		m_activeFailure.Value = false;
		m_activeProgress.Value = true;
		m_activeMask.Value = false;
		m_colorDesc.Value = (ColorUtility.TryParseHtmlString("#7a8189", out var color) ? color : Color.white);
		m_colorExp.Value = (ColorUtility.TryParseHtmlString("#6a7783", out color) ? color : Color.white);
		if (flag)
		{
			m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_task_goto");
			m_colorState.Value = (ColorUtility.TryParseHtmlString("#FFFFFF", out color) ? color : Color.white);
			m_colorEn.Value = (ColorUtility.TryParseHtmlString("#E1EBF2", out color) ? color : Color.white);
		}
		else
		{
			m_txtState.Value = TDWordsTable.GetValue("ui_battlepass_task_inprogress");
			m_colorState.Value = (ColorUtility.TryParseHtmlString("#929fab", out color) ? color : Color.white);
			m_colorEn.Value = (ColorUtility.TryParseHtmlString("#c1c9d1", out color) ? color : Color.white);
		}
	}

	private void OnClickJump()
	{
		int commonJump = m_cacheTaskCfg.commonJump;
		if (commonJump != 0)
		{
			AzurWorld.JumpMgr.JumpToCs(commonJump);
		}
	}

	private void OnClickGet()
	{
		if (store.IsMaxWeekExp() && store.IsWeeklyLimitTask(m_cacheTaskId))
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("tips_battlepass_exp_max");
			pageCommonTipParams.confirmCallback = () =>
			{
				store.ReqGetSingleTask(m_cacheTaskId);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			store.ReqGetSingleTask(m_cacheTaskId);
		}
	}

	private void OnLevelUpdate(EBattlePassStoreEvent id, VarList args)
	{
		if (store.IsMaxLevel())
		{
			RefreshState();
		}
	}

	private void UnRegisterRedDot()
	{
		if (m_cacheRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheRedDotStr);
			m_cacheRedDotStr = null;
		}
	}

	private void RefreshRemainTime()
	{
		if (m_cacheTaskInfo == null)
		{
			m_activeTime.Value = false;
			m_activeTime2.Value = false;
			m_activeNoTime.Value = true;
			m_activeNoTime2.Value = true;
			timerComp.ClearTimer();
			return;
		}
		bool flag = m_cacheTaskInfo.endTime != 0;
		bool flag2 = !store.IsWeeklyLimitTask(m_cacheTaskId);
		bool flag3 = flag & flag2;
		m_activeTime.Value = flag3;
		m_activeTime2.Value = flag3;
		m_activeNoTime.Value = !flag3;
		m_activeNoTime2.Value = !flag3;
		timerComp.ClearTimer();
		if (flag3)
		{
			double nowServer = TimeUtility.NowServer;
			if ((int)math.floor((double)m_cacheTaskInfo.endTime - nowServer) > 0)
			{
				timerComp.AddTimer("BattlePassTaskTimerUdpate", UpdateRemainTime, 1f);
			}
			UpdateRemainTime(0f);
		}
	}

	private void UpdateRemainTime(float delta)
	{
		if (m_cacheTaskInfo == null)
		{
			timerComp.ClearTimer();
			return;
		}
		double nowServer = TimeUtility.NowServer;
		int num = (int)math.floor((double)m_cacheTaskInfo.endTime - nowServer);
		if (num < 0)
		{
			num = 0;
		}
		string value = store.FormatTimeStr(num);
		m_txtRemainTime.Value = value;
		m_txtGainableTime.Value = value;
		if (num <= 0)
		{
			timerComp.ClearTimer();
		}
	}

	public void RefreshPlayAnim(float delay)
	{
		m_lgridAnimCellTask.SetStatus(show: false);
		m_lgridAnimCellTask.PlayAnim(delay, show: true);
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)m_rectBtnGet, "Submit", InputManager.IsEnableGamePad, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)m_rectBtnJump, "Submit", InputManager.IsEnableGamePad, LuaCallMode.Self);
	}

	private void OnGamepadSelectCell()
	{
		if (InputManager.IsEnableGamePad)
		{
			RefreshShortKeyFlag();
		}
	}

	private void OnGamepadDeselectCell()
	{
		ClearShortKeyFlag();
	}

	private void OnGamepadClickCell()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeGetBtn.Value)
			{
				OnClickGet();
			}
			else if (m_activeJumpBtn.Value)
			{
				OnClickJump();
			}
		}
	}

	private void RefreshShortKeyFlag()
	{
		ClearShortKeyFlag();
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectBtnGet, "Submit", 4, m_rectBtnGet, new Vector3(80f, 0f, 0f), 1f, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectBtnJump, "Submit", 4, m_rectBtnJump, new Vector3(80f, 0f, 0f), 1f, LuaCallMode.Self);
	}

	private void ClearShortKeyFlag()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectBtnGet, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectBtnJump, LuaCallMode.Self);
	}
}

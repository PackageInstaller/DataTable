using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelContent : UIModule, IModuleEventSystem<EModuleScenarioEvent>, IUISystem
{
	protected const string GO_BTN_CONFIRM = "go_btnConfirm";

	protected const string GO_BTN_OVER = "go_btnOver";

	protected const string GO_CHECK_RESULT = "go_checkResult";

	protected const string GO_CLICK_TIP = "go_clickTip";

	protected const string ON_CLICK_CONFIRM = "onClick_confirm";

	protected const string ON_CLICK_OVER = "onClick_over";

	protected const string LIST_OPTIONS = "list_options";

	protected const string LIST_CONTENTS = "list_contents";

	protected const string ON_CLICK_NEXT = "onClick_next";

	protected const string GO_BTN_NEXT = "go_btnNext";

	protected const string POS_SCROLL = "pos_scroll";

	protected const string MODULE_CHECK_TIP = "module_check_tip";

	protected const string TXT_CLICK_TIP = "txt_click_tip";

	protected GameObjectBinderWrapBool m_goBtnConfirm;

	protected GameObjectBinderWrapBool m_goBtnOver;

	protected GameObjectBinderWrapBool m_goCheckResult;

	protected GameObjectBinderWrapBool m_goClickTip;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickOver;

	protected LListBinderModuleWrap<CellTravelOption> m_listOptions;

	protected LListBinderModuleWrap<CellTravelContent> m_listContents;

	protected LButtonBinderWrap<UnityAction> m_onClickNext;

	protected GameObjectBinderWrapBool m_goBtnNext;

	protected LScrollViewBinderWrapFloat m_posScroll;

	protected UIBindingBinderWrap<ModuleTravelCheckTip> m_moduleCheckTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtClickTip;

	protected const string OPTION_GROUP = "optionGroup";

	protected const string EVENT_CONTENT = "eventContent";

	protected const string CHECK_RESULT = "check_result";

	protected const string LIST_PANEL_OPTIONS = "panelOptionsList";

	protected LToggleGroup m_optionGroup;

	protected LStatusCtrl m_eventContent;

	protected UIBinding m_checkResult;

	protected LList m_optionsList;

	private const string COLOR_POSITIVE = "#71a83f";

	private const string COLOR_NEGATIVE = "#FF4444";

	private const string RESTORE_ENTRANCE_TIMER = "TravelEvent.RestoreEntrance";

	private int curEventID;

	private int curStepID;

	private uint[] curOptions;

	private Predicate<GrowUpEventData> funcFindEvent;

	private List<(string, bool)> eventContentList;

	private readonly string contentSpeakFormat = "{0}{1}";

	private readonly TravelEventSnapshot _snapshot = new TravelEventSnapshot();

	private TimerComponent timer;

	private int _pendingShowLogTimerId = -1;

	private string _pendingShowLogContent;

	private bool submiting;

	private int submissionID;

	private int pendingOptionID = -1;

	private int pendingDiceTimerID = -1;

	private bool pendingDiceResult;

	private Action onSubmissionFailure;

	private int autoOption;

	private ModuleTravelCheckResult m_moduleCheckResult;

	private Action _onOptionsListLoadComplete;

	public override void BindComponent()
	{
		base.BindComponent();
		m_optionGroup = bind.GetComponent<LToggleGroup>("optionGroup");
		m_eventContent = bind.GetComponent<LStatusCtrl>("eventContent");
		m_checkResult = bind.GetComponent<UIBinding>("check_result");
		m_optionsList = bind.GetComponent<LList>("panelOptionsList");
		m_goBtnConfirm = new GameObjectBinderWrapBool("go_btnConfirm", bind);
		m_goBtnOver = new GameObjectBinderWrapBool("go_btnOver", bind);
		m_goCheckResult = new GameObjectBinderWrapBool("go_checkResult", bind);
		m_goClickTip = new GameObjectBinderWrapBool("go_clickTip", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClick_confirm", bind);
		m_onClickOver = new LButtonBinderWrap<UnityAction>("onClick_over", bind);
		m_listOptions = new LListBinderModuleWrap<CellTravelOption>("list_options", bind, this);
		m_listContents = new LListBinderModuleWrap<CellTravelContent>("list_contents", bind, this);
		m_onClickNext = new LButtonBinderWrap<UnityAction>("onClick_next", bind);
		m_goBtnNext = new GameObjectBinderWrapBool("go_btnNext", bind);
		m_posScroll = new LScrollViewBinderWrapFloat("pos_scroll", bind);
		m_moduleCheckTip = new UIBindingBinderWrap<ModuleTravelCheckTip>("module_check_tip", bind, this);
		m_txtClickTip = new LTextMeshProUGUIBinderWrap<string>("txt_click_tip", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listOptions.Dispose();
		m_listContents.Dispose();
		m_moduleCheckTip.Dispose();
	}

	public override void Created()
	{
		timer = AddComponent<TimerComponent>();
		eventContentList = new List<(string, bool)>();
		m_eventContent.Bind(bind);
		funcFindEvent = (GrowUpEventData node) => node.eventId == curEventID;
		m_txtClickTip.Value = TDWordsTable.Get("ui_cul_event_choose");
		m_onClickConfirm.Add = OnClickConfirm;
		m_onClickOver.Add = OnClickOver;
		m_onClickNext.Add = OnClickNext;
		m_listContents.SetOnAddAction(OnAddContent);
		m_listOptions.SetOnAddAction(OnAddOption);
		_onOptionsListLoadComplete = OnOptionsListLoadComplete;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTravelEvent, OnTravelEvent);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChangeForShowLog);
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			m_moduleCheckResult = AddModule<ModuleTravelCheckResult, GameObject>(this, m_checkResult.gameObject);
		}
		else
		{
			m_moduleCheckResult = AddModule<ModuleTravelCheckResult_Qiandai, GameObject>(this, m_checkResult.gameObject);
		}
	}

	public override void Destroy()
	{
		CancelSubmission();
		base.Destroy();
		CancelPendingShowLog();
		UnsubscribeOptionsListLoadComplete();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTravelEvent, OnTravelEvent);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChangeForShowLog);
	}

	private void SetOptionsListCount(int count)
	{
		if (m_optionsList == null)
		{
			m_listOptions.Count = count;
			Emit(EModuleScenarioEvent.OnTravelEventOptionsListRefreshed);
		}
		else
		{
			SubscribeOptionsListLoadComplete();
			m_listOptions.Count = count;
			GetParentPage().navigationBinding.ResetCurrentArea();
		}
	}

	private void SubscribeOptionsListLoadComplete()
	{
		if (!(m_optionsList == null) && _onOptionsListLoadComplete != null)
		{
			LList optionsList = m_optionsList;
			optionsList.onLoadCompleteHandler = (Action)Delegate.Remove(optionsList.onLoadCompleteHandler, _onOptionsListLoadComplete);
			LList optionsList2 = m_optionsList;
			optionsList2.onLoadCompleteHandler = (Action)Delegate.Combine(optionsList2.onLoadCompleteHandler, _onOptionsListLoadComplete);
		}
	}

	private void UnsubscribeOptionsListLoadComplete()
	{
		if (!(m_optionsList == null) && _onOptionsListLoadComplete != null)
		{
			LList optionsList = m_optionsList;
			optionsList.onLoadCompleteHandler = (Action)Delegate.Remove(optionsList.onLoadCompleteHandler, _onOptionsListLoadComplete);
		}
	}

	private void OnOptionsListLoadComplete()
	{
		CompleteOptionsListRefreshNotify();
	}

	private void CompleteOptionsListRefreshNotify()
	{
		UnsubscribeOptionsListLoadComplete();
		Emit(EModuleScenarioEvent.OnTravelEventOptionsListRefreshed);
	}

	private void OnClickConfirm()
	{
		if (curOptions != null && curOptions.Length != 0 && !submiting)
		{
			int num = (int)curOptions[Mathf.Clamp(m_optionGroup.selected, 0, curOptions.Length - 1)];
			TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData(num);
			if (!(data == null))
			{
				TrySubmitOption(num, data.checkDifficulty > 0);
			}
		}
	}

	public bool TrySubmitOption(int optionID, bool showDice = false, Action onFailure = null)
	{
		if (submiting || curEventID <= 0 || optionID < 0)
		{
			return false;
		}
		submiting = true;
		pendingOptionID = optionID;
		pendingDiceResult = showDice;
		onSubmissionFailure = onFailure;
		int requestID = ++submissionID;
		int eventID = curEventID;
		if (showDice)
		{
			m_eventContent.ChangeStatus(3);
			m_moduleCheckResult.SetOptionID(optionID);
			m_moduleCheckResult.FadeIn();
			pendingDiceTimerID = timer.AddTimerOnce((float t) =>
			{
				if (submiting && submissionID == requestID && curEventID == eventID)
				{
					pendingDiceTimerID = -1;
					AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEvent, VarList.Get().AddInt(eventID).AddInt(optionID)
						.AddInt(requestID));
				}
			}, 0.5f);
		}
		else
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEvent, VarList.Get().AddInt(eventID).AddInt(optionID)
				.AddInt(requestID));
		}
		return true;
	}

	private void CancelSubmission()
	{
		submissionID++;
		timer.RemoveTimer("TravelEvent.RestoreEntrance");
		if (pendingDiceTimerID >= 0)
		{
			timer.RemoveTimer(pendingDiceTimerID);
		}
		pendingDiceTimerID = -1;
		submiting = false;
		pendingOptionID = -1;
		pendingDiceResult = false;
		onSubmissionFailure = null;
	}

	private void OnClickOver()
	{
		if (!submiting)
		{
			m_moduleCheckTip.Value.FadeOut();
			m_moduleCheckResult.FadeOut();
			Emit(EModuleScenarioEvent.OnTravelEventLeavelClick);
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.OnTravelEventOverClick, VarList.Get().AddInt(curEventID));
		}
	}

	private void OnClickNext()
	{
		if (!submiting)
		{
			m_moduleCheckTip.Value.FadeOut();
			m_moduleCheckResult.FadeOut();
			TrySubmitOption(autoOption);
		}
	}

	private void OnAddOption(GameObject go, int index, bool _, CellTravelOption cell)
	{
		cell.SetNumber(index + 1);
		cell.SetOptionID((int)curOptions[index]);
	}

	private void OnAddContent(GameObject go, int index, bool _, CellTravelContent cell)
	{
		(string, bool) tuple = eventContentList.get_Item(Math.Clamp(index, 0, eventContentList.Count - 1));
		cell.SetContent(tuple.Item1, tuple.Item2);
	}

	private void OnTravelEvent(EScenarioEvent id, VarList args)
	{
		int requestEventID = args.GetInt(2);
		int num = args.GetInt(3);
		int requestID = args.GetInt(4);
		if (!submiting || requestEventID != curEventID || num != pendingOptionID || requestID != submissionID)
		{
			return;
		}
		SCActivityGrowUpEventSelectRsp sCActivityGrowUpEventSelectRsp = args.GetObject(0) as SCActivityGrowUpEventSelectRsp;
		bool flag = args.GetBool(1) && sCActivityGrowUpEventSelectRsp != null && sCActivityGrowUpEventSelectRsp.eventId == curEventID && sCActivityGrowUpEventSelectRsp.optionalId == num;
		try
		{
			if (!flag)
			{
				if (pendingDiceResult)
				{
					m_moduleCheckResult.FadeOut();
					m_eventContent.ChangeStatus(0);
					Page parentPage = GetParentPage();
					if (parentPage != null && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == parentPage.name)
					{
						parentPage.navigationBinding.ResetCurrentArea();
					}
				}
				return;
			}
			autoOption = 0;
			if (sCActivityGrowUpEventSelectRsp.optionalId == 0)
			{
				TDGameEventsCulEventstep config = TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetConfig(curEventID, curStepID);
				if (config != null)
				{
					SetStep(config.nextStep);
				}
				else
				{
					MJLog.LogError("游历事件-对话找不到：{0}-{1}", curEventID, curStepID);
				}
			}
			else
			{
				TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData((int)sCActivityGrowUpEventSelectRsp.optionalId);
				if (data != null)
				{
					if (data.checkDifficulty > 0)
					{
						if (sCActivityGrowUpEventSelectRsp.isIdentifySuccess)
						{
							SetStep(data.nextStep, TDWordsTable.Get("ui_game_events_cult_dice_s"));
						}
						else
						{
							SetStep(data.nextStepFail, TDWordsTable.Get("ui_game_events_cult_dice_l"));
						}
					}
					else
					{
						SetStep(data.nextStep);
						m_moduleCheckResult.FadeOut();
					}
				}
				else
				{
					MJLog.LogError("游历事件-选项ID找不到：{0}", sCActivityGrowUpEventSelectRsp.optionalId, ELogModule.Scenario);
				}
			}
			GetParentPage()?.navigationBinding.ResetCurrentArea();
		}
		finally
		{
			if (requestID == submissionID)
			{
				Action onFailure = onSubmissionFailure;
				submiting = false;
				pendingOptionID = -1;
				pendingDiceResult = false;
				onSubmissionFailure = null;
				if (!flag && onFailure != null)
				{
					timer.AddTimer("TravelEvent.RestoreEntrance", (float _) =>
					{
						if (requestID != submissionID || requestEventID != curEventID)
						{
							timer.RemoveTimer("TravelEvent.RestoreEntrance");
						}
						else
						{
							Page parentPage2 = GetParentPage();
							if (parentPage2 != null && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState2 && !(pageAreaState2.pageName != parentPage2.name))
							{
								timer.RemoveTimer("TravelEvent.RestoreEntrance");
								onFailure();
							}
						}
					});
				}
			}
		}
	}

	public void SetEvent(int eventID)
	{
		if (TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(eventID) != null)
		{
			CancelSubmission();
			curEventID = eventID;
			curStepID = 0;
			curOptions = null;
			autoOption = 0;
			eventContentList.Clear();
			m_listContents.Count = 0;
			SetOptionsListCount(0);
			m_eventContent.ChangeStatus(3);
			CancelPendingShowLog();
			_snapshot.Clear();
		}
	}

	public void SetStep(int stepID, string withCheckResult = null)
	{
		if (stepID == -1)
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEventFinish, VarList.Get().AddInt(curEventID));
			m_eventContent.ChangeStatus(2);
			return;
		}
		TDGameEventsCulEventstep config = TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetConfig(curEventID, stepID);
		if (config == null)
		{
			return;
		}
		GrowUpEventData growUpEventData = AzurWorld.scenarioManager.RuntimeData.eventList.Find(funcFindEvent);
		if (growUpEventData == null)
		{
			return;
		}
		curStepID = stepID;
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Dialogue_Next");
		if (config.text.value == "{showlog}")
		{
			if (_snapshot.HasAttrChangeAfter || Time.realtimeSinceStartup - _snapshot.CaptureTime >= 1f)
			{
				BuildChangeLog();
				_snapshot.CaptureFrom(AzurWorld.scenarioManager.RuntimeData);
			}
		}
		else
		{
			bool flag = !string.IsNullOrEmpty(config.character.value);
			string content = (flag ? string.Format(contentSpeakFormat, config.character.value, config.text.value) : config.text.value);
			DisplayStepContent(content, flag, growUpEventData.eventOptionIds);
		}
	}

	private void DisplayStepContent(string content, bool isDialog, uint[] options)
	{
		eventContentList.Add((content, isDialog));
		autoOption = 0;
		if (options != null && options.Length != 0)
		{
			int num = int.MaxValue;
			for (int i = 0; i < options.Length; i++)
			{
				TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData((int)options[i]);
				if (data.buttonType == 3 && data.option < num && AzurWorld.scenarioManager.ConditionChecker.Check(data.unlockCondition))
				{
					autoOption = (int)options[i];
					num = data.option;
				}
			}
			if (autoOption > 0)
			{
				curOptions = null;
				SetOptionsListCount(0);
				m_eventContent.ChangeStatus(3);
			}
			else
			{
				curOptions = options;
				SetOptionsListCount(options.Length);
				m_optionGroup.SetAllTogglesOff(sendCallback: false);
				m_eventContent.ChangeStatus(0);
			}
		}
		else
		{
			curOptions = null;
			SetOptionsListCount(0);
			m_eventContent.ChangeStatus(3);
		}
		RefreshStepContent();
	}

	private void RefreshStepContent()
	{
		m_listContents.Count = eventContentList.Count;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		Canvas.ForceUpdateCanvases();
		m_posScroll.Value = 0f;
	}

	public void CaptureSnapshot()
	{
		_snapshot.CaptureFrom(AzurWorld.scenarioManager.RuntimeData);
	}

	private void OnDataChangeForShowLog(EScenarioEvent id, VarList args)
	{
		_snapshot.HasAttrChangeAfter = true;
		if (_pendingShowLogTimerId >= 0)
		{
			CompletePendingShowLog();
		}
	}

	private void CompletePendingShowLog()
	{
	}

	private void CancelPendingShowLog()
	{
		if (_pendingShowLogTimerId >= 0)
		{
			TimerMgr.instance.Stop(_pendingShowLogTimerId);
			_pendingShowLogTimerId = -1;
		}
	}

	private void BuildChangeLog()
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		int num = runtimeData.Stamina - _snapshot.Stamina;
		if (num != 0)
		{
			string arg = TDWordsTable.Get("ui_cul_101010_trail_desc_04", (num >= 0) ? ("+" + num) : num.ToString(), runtimeData.Stamina);
			if (num > 0)
			{
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#71a83f", arg), false));
			}
			else
			{
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#FF4444", arg), false));
			}
		}
		int num2 = runtimeData.MoodLevel - _snapshot.MoodLevel;
		if (num2 != 0)
		{
			if (num2 > 0)
			{
				eventContentList.Add((TDWordsTable.Get("ui_cul_101010_trail_desc_05"), false));
			}
			else
			{
				eventContentList.Add((TDWordsTable.Get("ui_cul_101010_trail_desc_06"), false));
			}
		}
		foreach (KeyValuePair<int, int> item2 in runtimeData.attributeValue)
		{
			_snapshot.Attrs.TryGetValue(item2.Key, out var value);
			int num3 = item2.Value - value;
			if (num3 != 0)
			{
				TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(item2.Key);
				string arg2 = ((data != null) ? data.name.value : item2.Key.ToString());
				string text = ((num3 > 0) ? "+" : "");
				string arg3 = ((num3 > 0) ? "#71a83f" : "#FF4444");
				string arg4 = TDWordsTable.Get("ui_cul_101010_trail_desc_01", arg2, text + num3, item2.Value);
				eventContentList.Add(($"<color={arg3}>{arg4}</color>", false));
			}
		}
		if (runtimeData.ActivityID == 60002)
		{
			int num4 = runtimeData.Currency - _snapshot.Currency;
			if (num4 > 0)
			{
				string arg5 = TDWordsTable.Get("ui_cul_get_money", num4);
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#71a83f", arg5), false));
			}
			else if (num4 < 0)
			{
				string arg6 = TDWordsTable.Get("ui_cul_lost_money", -num4);
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#FF4444", arg6), false));
			}
			int num5 = runtimeData.GetTotalLiability() - _snapshot.Debt;
			if (num5 > 0)
			{
				string arg7 = TDWordsTable.Get("ui_cul_get_credit", num5);
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#FF4444", arg7), false));
			}
			else if (num5 < 0)
			{
				string arg8 = TDWordsTable.Get("ui_cul_lost_credit", -num5);
				eventContentList.Add((string.Format("<color={0}>{1}</color>", "#71a83f", arg8), false));
			}
		}
		for (int i = 0; i < runtimeData.statusBuffList.Count; i++)
		{
			int num6 = runtimeData.statusBuffList.get_Item(i);
			bool flag = false;
			for (int j = 0; j < _snapshot.BuffList.Count; j++)
			{
				if (_snapshot.BuffList.get_Item(j) == num6)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TDGameEventsCulStatus data2 = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(num6);
				if (!(data2 == null))
				{
					string arg9 = ((data2.isNegative == 1) ? "#FF4444" : "#71a83f");
					string empty = string.Empty;
					empty = ((runtimeData.ActivityID != 60002) ? TDWordsTable.Get("ui_cul_101010_trail_desc_02", data2.statusName.value) : TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1084", data2.statusName.value));
					eventContentList.Add(($"<color={arg9}>{empty}</color>", false));
				}
			}
		}
		foreach (KeyValuePair<int, CulAssistCharData> assistCharDatum in runtimeData.assistCharData)
		{
			int key = assistCharDatum.Key;
			CulAssistCharData value2 = assistCharDatum.Value;
			TDGameEventsCulAssist data3 = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(key);
			if (data3 == null)
			{
				continue;
			}
			if (!_snapshot.Assists.TryGetValue(key, out var value3))
			{
				if (value2.value <= 0)
				{
					continue;
				}
				TDGameEventsCulAssistlevel data4 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(key, value2.level);
				if (!(data4 == null))
				{
					if (data3.assisttype == 1)
					{
						eventContentList.Add((TDWordsTable.Get("ui_cul_get_friend", data4.name.value), false));
					}
					else
					{
						eventContentList.Add((TDWordsTable.Get("ui_cul_get_kibo", data4.name.value), false));
					}
				}
				continue;
			}
			if (data3.assisttype == 2 && value2.level != value3.level)
			{
				TDGameEventsCulAssistlevel data5 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(key, value2.level);
				if (data5 != null)
				{
					eventContentList.Add((data5.unlockdesc.value, false));
				}
			}
			if (data3.assisttype == 1 && value2.value != value3.value)
			{
				int num7 = value2.value - value3.value;
				TDGameEventsCulAssistlevel data6 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(key, value2.level);
				string arg10 = ((data6 != null) ? data6.name.value : key.ToString());
				string text2 = ((num7 > 0) ? "+" : "");
				string item = TDWordsTable.Get("ui_cul_101010_trail_desc_03", arg10, text2 + num7);
				eventContentList.Add((item, false));
			}
		}
		RefreshStepContent();
	}

	public void OnModuleEvent(UIEntity sender, EModuleScenarioEvent eve, BaseModuleEventArgs args = null)
	{
		if (eve == EModuleScenarioEvent.OnTravelEventOptionSelection && curOptions != null)
		{
			int num = (int)curOptions[Mathf.Clamp(m_optionGroup.selected, 0, curOptions.Length - 1)];
			TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData(num);
			if (data != null && data.checkDifficulty > 0)
			{
				m_moduleCheckTip.Value.FadeIn();
				m_moduleCheckTip.Value.SetOption(num);
			}
			else
			{
				m_moduleCheckTip.Value.FadeOut();
			}
			m_eventContent.ChangeStatus(1);
		}
	}

	public void ResumeFromEventInfo(int eventId, int currentStep, IReadOnlyList<GrowUpEventInfo> selected)
	{
		SetEvent(eventId);
		curStepID = currentStep;
		CaptureSnapshot();
		if (selected == null || selected.Count == 0)
		{
			MJLog.LogError("从中断事件恢复时发现了空selected option!");
			return;
		}
		int num = -1;
		int selectedIndex = 0;
		foreach (var (_, stepConfig) in TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance())
		{
			if (stepConfig.systemId == eventId && stepConfig.isFirstStep == 1)
			{
				if (!TryConsumeSelectedOption(stepConfig, selected, ref selectedIndex, out var selectedOption))
				{
					MJLog.LogError("恢复中断事件{0}时无法解析进入事件选项", eventId);
					return;
				}
				num = ResolveNextStep(eventId, stepConfig.step, selectedOption);
				break;
			}
		}
		while (num != currentStep && num != -1)
		{
			TDGameEventsCulEventstep config = TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetConfig(eventId, num);
			if (config == null)
			{
				MJLog.LogError("恢复中断事件{0}时找不到步骤配置: {1}", eventId, num);
				break;
			}
			RestoreStepContent(num);
			if (!TryConsumeSelectedOption(config, selected, ref selectedIndex, out var selectedOption2) && config.option != null && config.option.Count > 0)
			{
				MJLog.LogError("恢复中断事件{0}时步骤{1}需要选择，但未找到匹配的selected option", eventId, num);
				break;
			}
			num = ResolveNextStep(eventId, num, selectedOption2);
		}
		if (currentStep == -1)
		{
			m_eventContent.ChangeStatus(2);
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEventFinish, VarList.Get().AddInt(eventId));
		}
		else
		{
			GrowUpEventData growUpEventData = AzurWorld.scenarioManager.RuntimeData.eventList.Find(funcFindEvent);
			if (growUpEventData != null)
			{
				DisplayCurrentStep(currentStep, growUpEventData.eventOptionIds);
			}
		}
		RefreshStepContent();
	}

	private bool GetContentForStep(int stepId, out (string, bool) content)
	{
		TDGameEventsCulEventstep config = TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetConfig(curEventID, stepId);
		if (config == null || config.text.value == "{showlog}")
		{
			content = default;
			return false;
		}
		bool flag = !string.IsNullOrEmpty(config.character.value);
		string item = (flag ? $"{config.character.value}{config.text.value}" : config.text.value);
		content = (item, flag);
		return true;
	}

	private void RestoreStepContent(int stepId)
	{
		if (GetContentForStep(stepId, out var content))
		{
			eventContentList.Add(content);
		}
	}

	private void DisplayCurrentStep(int stepId, uint[] currentOptions)
	{
		if (GetContentForStep(stepId, out var content))
		{
			DisplayStepContent(content.Item1, content.Item2, currentOptions);
		}
	}

	private bool TryConsumeSelectedOption(TDGameEventsCulEventstep stepConfig, IReadOnlyList<GrowUpEventInfo> selected, ref int selectedIndex, out GrowUpEventInfo selectedOption)
	{
		selectedOption = null;
		if (selected == null || selectedIndex >= selected.Count)
		{
			return false;
		}
		int optionalId = (int)selected.get_Item(selectedIndex).optionalId;
		List<int> option = stepConfig.option;
		if (option == null)
		{
			return false;
		}
		for (int i = 0; i < option.Count; i++)
		{
			if (option.get_Item(i) == optionalId)
			{
				selectedOption = selected.get_Item(selectedIndex);
				selectedIndex++;
				return true;
			}
		}
		return false;
	}

	private int ResolveNextStep(int eventId, int fromStep, GrowUpEventInfo option = null)
	{
		if (option == null || option.optionalId == 0)
		{
			TDGameEventsCulEventstep config = TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetConfig(eventId, fromStep);
			if (!(config == null))
			{
				return config.nextStep;
			}
			return -1;
		}
		TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData((int)option.optionalId);
		if (data == null)
		{
			return -1;
		}
		if (data.checkDifficulty > 0)
		{
			if (!option.isIdentifySuccess)
			{
				return data.nextStepFail;
			}
			return data.nextStep;
		}
		return data.nextStep;
	}

	public void ResetContent()
	{
		CancelSubmission();
		m_moduleCheckTip.Value.FadeOut();
		m_moduleCheckResult.FadeOut();
		curEventID = 0;
		curStepID = 0;
		curOptions = null;
		autoOption = 0;
	}
}

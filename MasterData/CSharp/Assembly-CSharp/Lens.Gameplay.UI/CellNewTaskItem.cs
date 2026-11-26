using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellNewTaskItem : UIModule
{
	protected const string TASK_TYPE_ICON = "taskTypeIcon";

	protected const string ON_CLICK_OPEN_TASK = "on_ClickOpenTask";

	protected const string TASK_BTN_OBJ = "taskBtnObj";

	protected const string TASK_DETAIL_LIST = "taskDetailList";

	protected const string ON_CLICK_TRACE_BUTTON = "on_ClickTraceButton";

	protected const string TXT_TRACE_NAME = "txtTraceName";

	protected const string TASK_PC_BTN_OBJ = "taskPCBtnObj";

	protected const string TASK_DETAILS = "taskDetails";

	protected const string COLOR_TASK_DETAILS = "color_taskDetails";

	protected const string TXT_KEY = "txt_key";

	protected const string IMG_KEY = "img_key";

	protected LImageBinderWrap<string> m_taskTypeIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenTask;

	protected GameObjectBinderWrapBool m_taskBtnObj;

	protected LListBinderModuleWrap<CellTaskDetail> m_taskDetailList;

	protected LButtonBinderWrap<UnityAction> m_onClickTraceButton;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTraceName;

	protected GameObjectBinderWrapBool m_taskPCBtnObj;

	protected LTextMeshProUGUIBinderWrap<string> m_taskDetails;

	protected LTextMeshProUGUIBinderWrapColor m_colorTaskDetails;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKey;

	protected LImageBinderWrap<string> m_imgKey;

	protected const string KEY_IMG = "keyImg";

	protected const string KEY_BG = "keyBg";

	protected const string TRANS_SELF = "transSelf";

	protected const string TASK_DETAILS_RECT = "taskDetailsRect";

	protected const string SELF_TRANS = "selfTrans";

	protected const string SCROLL_TEXT = "ScrollText";

	protected const string TASK_DESCRIBE = "taskDescribe";

	protected const string TRANS_TARGETS = "transTargets";

	protected const string LAYOUT_ELEM = "layoutElem";

	protected const string ANIMATION = "animation";

	protected const string ANIM_TRACE_BTN = "animTraceBtn";

	protected LImage m_keyImg;

	protected LImage m_keyBg;

	protected RectTransform m_transSelf;

	protected RectTransform m_taskDetailsRect;

	protected RectTransform m_selfTrans;

	protected RectTransform m_scrollText;

	protected LTextMeshProUGUI m_taskDescribe;

	protected RectTransform m_transTargets;

	protected LayoutElement m_layoutElem;

	protected Animation m_animation;

	protected Animation m_animTraceBtn;

	private Dictionary<string, string> keyCodeImg = new Dictionary<string, string>
	{
		["LMB"] = "UI/Icon/GuideIcon/tex_guide_fight_icon_ms1",
		["MMB"] = "UI/Icon/GuideIcon/tex_guide_fight_icon_ms2",
		["RMB"] = "UI/Icon/GuideIcon/tex_guide_fight_icon_ms4",
		["Back"] = "UI/Icon/GuideIcon/tex_guide_fight_icon_ms10",
		["Forward"] = "UI/Icon/GuideIcon/tex_guide_fight_icon_ms9"
	};

	private CellNewTaskItemData m_data;

	private readonly List<CellTaskDetailData> m_detailDatas = new List<CellTaskDetailData>();

	private readonly List<int> m_traceList = new List<int>();

	private readonly Dictionary<int, CellTaskDetail> m_detailCellDic = new Dictionary<int, CellTaskDetail>();

	private int m_scrollTimerId = -1;

	private int m_detailInCbTimerId = -1;

	private int m_taskItemHideTimerId = -1;

	private Tween m_textTween;

	private string m_originText = string.Empty;

	private bool m_isPlayingHideAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_keyImg = bind.GetComponent<LImage>("keyImg");
		m_keyBg = bind.GetComponent<LImage>("keyBg");
		m_transSelf = bind.GetComponent<RectTransform>("transSelf");
		m_taskDetailsRect = bind.GetComponent<RectTransform>("taskDetailsRect");
		m_selfTrans = bind.GetComponent<RectTransform>("selfTrans");
		m_scrollText = bind.GetComponent<RectTransform>("ScrollText");
		m_taskDescribe = bind.GetComponent<LTextMeshProUGUI>("taskDescribe");
		m_transTargets = bind.GetComponent<RectTransform>("transTargets");
		m_layoutElem = bind.GetComponent<LayoutElement>("layoutElem");
		m_animation = bind.GetComponent<Animation>("animation");
		m_animTraceBtn = bind.GetComponent<Animation>("animTraceBtn");
		m_taskTypeIcon = new LImageBinderWrap<string>("taskTypeIcon", bind);
		m_onClickOpenTask = new LButtonBinderWrap<UnityAction>("on_ClickOpenTask", bind);
		m_taskBtnObj = new GameObjectBinderWrapBool("taskBtnObj", bind);
		m_taskDetailList = new LListBinderModuleWrap<CellTaskDetail>("taskDetailList", bind, this);
		m_onClickTraceButton = new LButtonBinderWrap<UnityAction>("on_ClickTraceButton", bind);
		m_txtTraceName = new LTextMeshProUGUIBinderWrap<string>("txtTraceName", bind);
		m_taskPCBtnObj = new GameObjectBinderWrapBool("taskPCBtnObj", bind);
		m_taskDetails = new LTextMeshProUGUIBinderWrap<string>("taskDetails", bind);
		m_colorTaskDetails = new LTextMeshProUGUIBinderWrapColor("color_taskDetails", bind);
		m_txtKey = new LTextMeshProUGUIBinderWrap<string>("txt_key", bind);
		m_imgKey = new LImageBinderWrap<string>("img_key", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_taskDetailList.Dispose();
	}

	public override void Created()
	{
		m_onClickOpenTask.Add = OnClickOpenTask;
		m_onClickTraceButton.Add = OnClickTraceButton;
		m_txtTraceName.Value = TDWordsTable.GetValue("ui_task_newtask_tarck");
		m_taskDetailList.SetOnAddAction(OnTaskDetailAdd);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GameSettingManager.GetSettingData(SettingType.CurTask)?.RefreshUIHandler.AddListener(RfreshKey);
		RfreshKey();
	}

	public override void OnClose()
	{
		base.OnClose();
		ResetBindData();
		Reset();
		m_detailCellDic.Clear();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		GameSettingManager.GetSettingData(SettingType.CurTask)?.RefreshUIHandler.RemoveListener(RfreshKey);
	}

	public void SetDataContent(CellNewTaskItemData data, int index)
	{
		RfreshKey();
		m_data = data ?? new CellNewTaskItemData();
		Refresh();
	}

	public void Refresh()
	{
		if (m_data == null || (m_data.taskId <= 0 && !m_data.isEndTask))
		{
			return;
		}
		RefreshTask();
		if (m_data.taskId > 0)
		{
			if (m_data.isNewTask)
			{
				PlayShowAnim(isNew: true);
				PlayDetailAnim(m_data.taskId > 0);
			}
			else if (m_isPlayingHideAnim)
			{
				PlayShowAnim(isNew: false);
			}
			else
			{
				(parent as ModuleNewTask)?.RefreshTaskCutKey();
			}
		}
	}

	public void RefreshTask()
	{
		RefreshUI(m_data.taskId);
		RefreshTimers();
	}

	public void RefreshSize()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_transTargets);
		float num = 0f - m_transTargets.offsetMin.y;
		if (m_layoutElem.transform is RectTransform { sizeDelta: var sizeDelta } rectTransform)
		{
			sizeDelta.y = num;
			rectTransform.sizeDelta = sizeDelta;
		}
		m_layoutElem.preferredHeight = num;
	}

	public void PlayDetailAnim(bool isNew, Action<bool> cb = null)
	{
		string name = (isNew ? "anim_taskitem_detail_new_in" : "anim_taskitem_detail_in");
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value.PlayAnim(name);
		}
		if (cb == null)
		{
			return;
		}
		if (isNew)
		{
			StopTimer(ref m_detailInCbTimerId);
			m_detailInCbTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				cb(obj: true);
			}, 1f, 1, "NewTaskDetailInCallback");
		}
		else
		{
			cb(obj: false);
		}
	}

	public void PlayAnim(string name)
	{
		if (!(m_animation == null) && !string.IsNullOrEmpty(name))
		{
			m_animation.Stop();
			m_animation.Play(name);
		}
	}

	public void PlayShowAnim(bool isNew)
	{
		m_isPlayingHideAnim = false;
		if (isNew && m_scrollText != null)
		{
			CanvasGroup component = m_scrollText.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}
		PlayAnim(isNew ? "anim_taskitem_new_in" : "anim_taskitem_in");
	}

	public void PlayHideAnim(Action cb = null)
	{
		m_isPlayingHideAnim = true;
		HideCutKey();
		PlayAnim("anim_taskitem_out");
		if (m_taskBtnObj.Value && m_animTraceBtn != null)
		{
			m_animTraceBtn.Stop();
			m_animTraceBtn.Play("anim_taskitem_button_out");
		}
		if (cb != null)
		{
			StopTimer(ref m_taskItemHideTimerId);
			m_taskItemHideTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				cb();
			}, 0.2f, 1, "NewTaskItemHideCallback");
		}
	}

	public void RefreshWaitBar(float deltaValue)
	{
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value.RefreshWaitBar(deltaValue);
		}
	}

	public void ResetBindData()
	{
		if (m_data != null)
		{
			m_data.isNewTask = false;
		}
	}

	public int? GetTaskType()
	{
		if (m_data == null)
		{
			return null;
		}
		if (m_data.taskId == 0)
		{
			return 1;
		}
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(m_data.taskId))
		{
			return null;
		}
		return TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_data.taskId).tabType;
	}

	public void SetSelfActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	public void ShowCutKey()
	{
		if (m_traceList.Count > 0 && m_detailCellDic.TryGetValue(m_traceList.get_Item(0), out var value))
		{
			value.ShowCutKey();
		}
	}

	public void HideCutKey()
	{
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value.HideCutKey();
		}
	}

	private void OnTaskDetailAdd(GameObject go, int index, bool isReload, CellTaskDetail cell)
	{
		m_detailCellDic.set_Item(index, cell);
		if (index < m_detailDatas.Count)
		{
			m_detailDatas.get_Item(index).active_go = true;
			cell.SetDataContent(m_detailDatas.get_Item(index), index);
		}
		else
		{
			MJLog.LogError("CellNewTaskItem detail data missing taskId={0} index={1} dataCount={2}", m_data.taskId, index, m_detailDatas.Count, ELogModule.Task);
		}
	}

	private void OnClickOpenTask()
	{
		if (AppConfigManager.IsPcPlatformForUI || m_data == null || !m_data.isNewTask)
		{
			OpenTaskPage();
		}
		else
		{
			SetTraceTask();
		}
	}

	private void OnClickTraceButton()
	{
		SetTraceTask();
	}

	private void OpenTaskPage()
	{
		if (m_data == null)
		{
			return;
		}
		int taskId = m_data.taskId;
		if (taskId > 0)
		{
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("taskId", taskId);
				if (data.tabType == 3)
				{
					UIManager.Open("pageJourney", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
				}
				else
				{
					UIManager.Open("pageTask", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
				}
			}
		}
		else if (taskId == 0)
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
			luaTable3.Set(1, 1);
			luaTable3.Set(2, 1);
			luaTable2.Set("jumpParams", luaTable3);
			UIManager.Open("pageTask", ClassManager.Get<LuaUIOptions>().SetTable(luaTable2));
		}
	}

	private void RefreshUI(int taskId)
	{
		bool flag = true;
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		int tabType = data.tabType;
		if (tabType == 3)
		{
			flag = false;
		}
		bool flag2 = AzurWorld.TaskMgr.GetTaskUIModule().IsTaskInLimitStep(taskId);
		m_taskBtnObj.Value = flag && m_data.isNewTask && !flag2;
		m_taskDetails.Value = data.name.value;
		m_originText = m_taskDetails.Value ?? string.Empty;
		if (TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().HasKey(tabType))
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(tabType);
			if (ColorUtility.TryParseHtmlString(NormalizeHtmlColor(data2.detailcolor), out var color))
			{
				m_colorTaskDetails.Value = color;
			}
			if (data2.mapIcon != null && data2.mapIcon.Length != 0)
			{
				m_taskTypeIcon.Value = data2.mapIcon[0];
			}
		}
		if (m_data.isNewTask)
		{
			RefreshNewTaskDetailList(taskId);
		}
		else
		{
			RefreshDetailList(taskId);
		}
	}

	private void RefreshTimers()
	{
		Reset();
		if (m_taskBtnObj.Value)
		{
			AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: true);
			VarList varList = VarList.Get();
			varList.AddBool(value: false);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.HasNewTaskComein, varList);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ETaskToMap, OnShortCutEventTaskToMap);
		}
		if (string.IsNullOrEmpty(m_originText))
		{
			return;
		}
		m_taskDetails.Value = m_originText;
		m_taskDetailsRect.localPosition = Vector3.zero;
		if (!NeedScrollText(m_originText))
		{
			return;
		}
		m_taskDetails.Value = TruncateText(m_originText);
		m_scrollTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			m_taskDetails.Value = m_originText;
			m_textTween?.Kill();
			m_textTween = m_taskDetailsRect.DOLocalMoveX(-200f, 5f).SetEase(Ease.Linear).OnComplete(() =>
			{
				m_taskDetailsRect.localPosition = Vector3.zero;
				m_taskDetails.Value = TruncateText(m_originText);
			});
		}, 15f, -1, "NewTaskScroll");
	}

	private void RefreshNewTaskDetailList(int taskId)
	{
		m_detailDatas.Clear();
		m_traceList.Clear();
		List<TaskInfoData> executeNodeInfoParam = AzurWorld.TaskMgr.GetExecuteNodeInfoParam(taskId);
		bool flag = !AzurWorld.TaskMgr.GetTaskUIModule().IsTaskInLimitStep(taskId);
		if (executeNodeInfoParam != null && executeNodeInfoParam.Count > 0)
		{
			for (int i = 0; i < executeNodeInfoParam.Count; i++)
			{
				TaskInfoData taskInfoData = executeNodeInfoParam.get_Item(i);
				if (!taskInfoData.isComplate)
				{
					AzurWorld.TaskMgr.GetTaskNodeCommonData(taskId, taskInfoData.nodeId, taskInfoData.index);
					string taskNodeTargetText = AzurWorld.TaskMgr.GetTaskUIModule().GetTaskNodeTargetText(taskInfoData, showProgress: true);
					m_detailDatas.Add(new CellTaskDetailData
					{
						taskDetails = taskNodeTargetText,
						activeWaitBar = (flag && i == executeNodeInfoParam.Count - 1),
						activeDetails = true,
						active_go = true,
						isSecondary = taskInfoData.isUnneed
					});
				}
			}
		}
		m_detailCellDic.Clear();
		m_taskDetailList.Count = m_detailDatas.Count;
	}

	private void RefreshDetailList(int taskId)
	{
		bool flag = true;
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId) && TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).tabType == 3)
		{
			flag = false;
		}
		List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId);
		m_detailDatas.Clear();
		m_traceList.Clear();
		if (taskTraceInfos != null)
		{
			for (int i = 0; i < taskTraceInfos.Count; i++)
			{
				TaskInfoData taskInfoData = taskTraceInfos.get_Item(i).GetTaskInfoData();
				string traceSceneText = taskTraceInfos.get_Item(i).GetTraceSceneText();
				string text = ((taskTraceInfos.get_Item(i).limitText != null) ? taskTraceInfos.get_Item(i).limitText.value : string.Empty);
				bool flag2 = !string.IsNullOrEmpty(traceSceneText);
				string taskNodeTargetText = AzurWorld.TaskMgr.GetTaskUIModule().GetTaskNodeTargetText(taskInfoData, showProgress: true);
				m_detailDatas.Add(new CellTaskDetailData
				{
					taskDetails = taskNodeTargetText,
					taskTrace = traceSceneText,
					traceLimit = text,
					active_go = true,
					activeTraceLimit = !string.IsNullOrEmpty(text),
					taskBtnObj = (flag & flag2),
					refreshParentSizeCb = RefreshSize,
					isSecondary = taskInfoData.isUnneed
				});
				if (flag & flag2)
				{
					m_traceList.Add(i);
				}
			}
		}
		int count = m_detailDatas.Count;
		if (count > 0)
		{
			bool flag3 = count > 1;
			for (int j = 0; j < count; j++)
			{
				if (!m_detailDatas.get_Item(j).taskBtnObj || m_detailDatas.get_Item(0).taskTrace != m_detailDatas.get_Item(j).taskTrace)
				{
					flag3 = false;
					break;
				}
			}
			if (flag3)
			{
				string taskTrace = m_detailDatas.get_Item(0).taskTrace;
				_ = taskTraceInfos.get_Item(0).NodeId;
				_ = taskTraceInfos.get_Item(0).Index;
				for (int k = 0; k < count; k++)
				{
					m_detailDatas.get_Item(k).taskBtnObj = false;
					m_detailDatas.get_Item(k).taskTrace = null;
				}
				m_detailDatas.Add(new CellTaskDetailData
				{
					taskBtnObj = flag,
					activeDetails = false,
					taskTrace = taskTrace,
					active_go = true
				});
				m_traceList.Clear();
				m_traceList.Add(m_detailDatas.Count - 1);
			}
			else
			{
				for (int l = 0; l < count; l++)
				{
					if (m_detailDatas.get_Item(l).taskBtnObj)
					{
						_ = taskTraceInfos.get_Item(l).NodeId;
						_ = taskTraceInfos.get_Item(l).Index;
					}
				}
			}
		}
		if (m_detailDatas.Count == 0 && BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			m_detailDatas.Add(new CellTaskDetailData
			{
				taskDetails = TDWordsTable.GetValue("ui_fight_task_notice"),
				taskBtnObj = false,
				active_go = true,
				activeDetails = true
			});
		}
		m_detailCellDic.Clear();
		m_taskDetailList.Count = m_detailDatas.Count;
	}

	private void SetTraceTask()
	{
		if (m_data == null)
		{
			return;
		}
		StoreManager.GetStore<TaskStore>().SetTraceTask(m_data.taskId, (int errorCode, object obj) =>
		{
			if (errorCode == 0)
			{
				AzurWorld.TaskMgr.SetTaskIsNew(m_data.taskId, isNew: false);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETaskToMap, OnShortCutEventTaskToMap);
				ModuleNewTask moduleNewTask = parent as ModuleNewTask;
				moduleNewTask?.SetAnimState(isStop: false);
				moduleNewTask?.ClearTask();
				int newTaskId2;
				if (AzurWorld.TaskMgr.GetTaskUIModule().GetCahceNewTaskCache(out var newTaskId))
				{
					moduleNewTask?.CheckNewFinishTask(newTaskId);
				}
				else if (AzurWorld.TaskMgr.GetTaskUIModule().IsFristNewTask(out newTaskId2))
				{
					moduleNewTask?.CheckNewFinishTask(newTaskId2);
				}
				else
				{
					AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: false);
				}
				VarList varList = VarList.Get();
				varList.AddBool(value: false);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.HasNewTaskComein, varList);
			}
		});
	}

	private void OnShortCutEventTaskToMap(bool isPress)
	{
		if (m_data.isNewTask)
		{
			SetTraceTask();
		}
	}

	private void Reset()
	{
		StopTimer(ref m_scrollTimerId);
		StopTimer(ref m_detailInCbTimerId);
		StopTimer(ref m_taskItemHideTimerId);
		m_textTween?.Kill();
		m_textTween = null;
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETaskToMap, OnShortCutEventTaskToMap);
	}

	private bool NeedScrollText(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return text.Length > 10;
		}
		return false;
	}

	private string TruncateText(string text)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= 9)
		{
			return text ?? string.Empty;
		}
		return text.Substring(0, 9) + "...";
	}

	private static string NormalizeHtmlColor(string color)
	{
		if (string.IsNullOrEmpty(color))
		{
			return "#FFFFFF";
		}
		if (!color.StartsWith("#", StringComparison.Ordinal))
		{
			return "#" + color;
		}
		return color;
	}

	private static void StopTimer(ref int timerId)
	{
		if (timerId > 0)
		{
			TimerMgr.instance.Stop(timerId);
			timerId = -1;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RfreshKey();
	}

	private void RfreshKey()
	{
		if (SettingKeyMap.TryGet(SettingType.CurTask, out var info))
		{
			InputAction action = InputManager.GetAction(info.Action);
			int index = info.Index;
			string keyDisplayName = InputManager.GetKeyDisplayName(action, index);
			m_txtKey.Value = (keyCodeImg.ContainsKey(keyDisplayName) ? "" : keyDisplayName);
			m_keyImg.enabled = keyCodeImg.ContainsKey(keyDisplayName);
			m_keyBg.enabled = !keyCodeImg.ContainsKey(keyDisplayName);
			if (keyCodeImg.TryGetValue(keyDisplayName, out var value))
			{
				m_imgKey.Value = value;
			}
		}
		m_taskPCBtnObj.Value = AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad;
	}

	public void ForceShowItem()
	{
		foreach (KeyValuePair<int, CellTaskDetail> item in m_detailCellDic)
		{
			if (item.Value != null)
			{
				item.Value.ForceShow();
			}
		}
	}
}

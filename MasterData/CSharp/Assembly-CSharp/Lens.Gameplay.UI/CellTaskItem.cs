using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellTaskItem : UIModule, ITaskAnimationHandler
{
	private interface ITaskAnimChainNode
	{
		void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback);
	}

	private sealed class TaskTraceStartAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			if (oldData != null && oldData.taskId > 0 && newData != null && newData.taskId > 0 && oldData.taskId != newData.taskId)
			{
				_ = newData.isExplicitTraceTaskSelection;
			}
			else
				_ = 0;
			Action refreshNewTaskAndFinish = () =>
			{
				item.LogTaskTraceStartVisibilityDiagnosis("Finish", newData.taskId, newData.nodeId);
				item.RefreshAllSkipDefaultAnim(newData);
				animFinishCallback?.Invoke();
			};
			if (newData != null && newData.taskId > 0)
			{
				newData.UpdateCurrentState();
				SampleAnimationFirstFrame(item.m_animation, "anim_tasknode_new_refresh");
				item.RefreshAllSkipDefaultAnim(newData);
			}
			item.SetTipText(TDWordsTable.GetData("ui_task_main_newtask").words.value);
			Action func = () =>
			{
				item.LogTaskTraceStartClipDiagnosis("SecondPlay", "anim_taskitem_update_out");
				AnimPlay root2 = new AnimPlay(item.m_animation, "anim_taskitem_update_out", 0.4f, refreshNewTaskAndFinish);
				item.m_animChainPlayer.PlayAnimChain(root2, stopAnimFirst: false);
				item.LogTaskTraceStartClipDiagnosis("AfterSecondPlay", "anim_taskitem_update_out");
			};
			item.LogTaskTraceStartClipDiagnosis("FirstPlay", "anim_tasknode_new_refresh");
			AnimPlay root = new AnimPlay(item.m_animation, "anim_tasknode_new_refresh", 0.5f, func);
			item.m_startedTaskTraceStartData = newData;
			item.m_animChainPlayer.PlayAnimChain(root);
			item.LogTaskTraceStartClipDiagnosis("AfterFirstPlay", "anim_tasknode_new_refresh");
		}
	}

	private sealed class TaskTraceEndAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			item.RefreshAllSkipDefaultAnim(oldData);
			AnimPlayList root = new AnimPlayList(item.BuildDetailAnimList("anim_taskitem_detail_complete"), 0.1f, animFinishCallback);
			item.PlayDetailAnimList(root);
		}
	}

	private sealed class TaskTraceChangeAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			bool skipNextTaskTraceChangeDetailExit = item.m_skipNextTaskTraceChangeDetailExit;
			item.m_skipNextTaskTraceChangeDetailExit = false;
			bool flag = oldData?.detailDatas != null && oldData.detailDatas.Count > 0;
			bool flag2 = oldData != null && item.m_taskData.taskId == oldData.taskId && item.m_taskData.nodeId > 0 && item.m_taskData.nodeId != oldData.nodeId;
			bool shouldRestoreOldData = flag && !skipNextTaskTraceChangeDetailExit && !flag2;
			if (!flag)
			{
				(newData?.detailDatas?.Count).GetValueOrDefault();
			}
			if (shouldRestoreOldData)
			{
				item.RefreshAllSkipDefaultAnim(oldData);
			}
			item.SetTipText(TDWordsTable.GetData("ui_task_main_newtask").words.value);
			Action refreshNewTaskEvent3 = () =>
			{
				AnimPlay root2 = new AnimPlay(item.m_animation, "anim_taskitem_update_out", 0.4f, animFinishCallback);
				item.m_animChainPlayer.PlayAnimChain(root2, stopAnimFirst: false);
			};
			Action refreshNewTaskEvent4 = () =>
			{
				newData?.UpdateCurrentState();
				if (newData != null)
				{
					AzurWorld.TaskMgr.GetTaskUIModule().SaveTaskItemUIRefreshData(newData, item.m_isMainTask);
				}
				int valueOrDefault = (newData?.detailDatas?.Count).GetValueOrDefault();
				if ((valueOrDefault == 0) & shouldRestoreOldData)
				{
					item.RefreshAllSkipDefaultAnim(oldData);
					animFinishCallback?.Invoke();
				}
				else
				{
					if (valueOrDefault > 0)
					{
						SampleAnimationFirstFrame(item.m_animation, "anim_tasknode_new_refresh");
					}
					item.RefreshAllSkipDefaultAnim(newData);
					if (valueOrDefault > 0 && item.parent is ITaskHudModule taskHudModule)
					{
						taskHudModule.RefreshTaskCutKey();
					}
					if (newData.detailDatas.Count > 0)
					{
						AnimPlay root2 = new AnimPlay(item.m_animation, "anim_tasknode_new_refresh", 0.5f, refreshNewTaskEvent3);
						item.m_animChainPlayer.PlayAnimChain(root2, stopAnimFirst: false);
					}
					else
					{
						animFinishCallback?.Invoke();
					}
				}
			};
			Action action = () =>
			{
				AnimPlay root2 = new AnimPlay(item.m_animation, "anim_task_total_complete", 0.2f, refreshNewTaskEvent4);
				if (item.m_animation != null)
				{
					item.m_animation.get_Item("anim_task_total_complete");
				}
				SampleAnimationFirstFrame(item.m_animation, "anim_task_total_complete");
				item.m_animChainPlayer.PlayAnimChain(root2, stopAnimFirst: false);
			};
			List<(Animation, string)> list = item.BuildDetailAnimList("anim_taskitem_detail_complete");
			if (skipNextTaskTraceChangeDetailExit || list.Count == 0)
			{
				action();
				return;
			}
			AnimPlayList root = new AnimPlayList(list, 0.1f, action);
			item.PlayDetailAnimList(root);
		}
	}

	private sealed class TaskNodeStartAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			newData?.UpdateCurrentState();
			item.RefreshAllSkipDefaultAnim(newData);
			item.SetTipText(TDWordsTable.GetData("ui_task_main_refresh").words.value);
			AnimPlayList root = new AnimPlayList(func: () =>
			{
				AnimPlay root2 = new AnimPlay(item.m_animation, "anim_taskitem_update_out", 0.4f, animFinishCallback);
				item.m_animChainPlayer.PlayAnimChain(root2, stopAnimFirst: false);
			}, animations: item.BuildDetailAnimList("anim_taskitem_detail_new_in"), delay: 0.1f);
			item.PlayDetailAnimList(root);
		}
	}

	private sealed class TaskNodeEndAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			item.RefreshAllSkipDefaultAnim(oldData);
			List<(Animation, string)> list = item.BuildDetailAnimList("anim_taskitem_detail_complete");
			item.m_currentAnimPlayedFullDetailExit = list.Count > 0;
			AnimPlayList root = new AnimPlayList(list, 0.4f, animFinishCallback);
			item.PlayDetailAnimList(root);
		}
	}

	private sealed class TaskNodeChangeAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			bool skipNextTaskNodeChangeDetailExit = item.m_skipNextTaskNodeChangeDetailExit;
			item.m_skipNextTaskNodeChangeDetailExit = false;
			bool flag = oldData?.detailDatas == null || oldData.detailDatas.Count == 0;
			(oldData?.detailDatas?.Count).GetValueOrDefault();
			(newData?.detailDatas?.Count).GetValueOrDefault();
			bool flag2 = oldData != null && item.m_taskData.taskId == oldData.taskId && item.m_taskData.nodeId == oldData.nodeId;
			bool flag3 = flag2 && item.BuildDetailAnimList("anim_taskitem_detail_complete").Count > 0;
			if (flag && (skipNextTaskNodeChangeDetailExit || !flag3))
			{
				newData?.UpdateCurrentState();
				if ((newData?.detailDatas?.Count).GetValueOrDefault() > 0)
				{
					SampleAnimationFirstFrame(item.m_animation, "anim_tasknode_new_refresh");
					item.RefreshAllSkipDefaultAnim(newData);
					if (item.parent is ITaskHudModule taskHudModule)
					{
						taskHudModule.RefreshTaskCutKey();
					}
					item.SetTipText(TDWordsTable.GetData("ui_task_main_refresh").words.value);
					AnimPlayList animPlayList = new AnimPlayList(BuildSingleAnimList(item.m_animation, "anim_tasknode_new_refresh"), 0.2f, null);
					animPlayList.SetNext(BuildSingleAnimList(item.m_animation, "anim_taskitem_update_out"), 0.4f, animFinishCallback);
					item.m_animChainPlayer.PlayAnimList(animPlayList);
				}
				else
				{
					if (flag2)
					{
						item.RefreshAllSkipDefaultAnim(newData);
					}
					animFinishCallback?.Invoke();
				}
				return;
			}
			item.RefreshAllSkipDefaultAnim(oldData);
			int newDetailCountForAnim = (newData?.detailDatas?.Count).GetValueOrDefault();
			Action func = () =>
			{
				bool flag4 = true;
				if (newData != null && newDetailCountForAnim > 0)
				{
					TaskItemUIRefreshData taskItemUIRefreshData = new TaskItemUIRefreshData
					{
						taskId = newData.taskId,
						nodeId = newData.nodeId,
						isEndTask = newData.isEndTask
					};
					bool flag5 = taskItemUIRefreshData.UpdateCurrentState();
					int num = taskItemUIRefreshData.detailDatas?.Count ?? 0;
					if (!flag5 || num == 0)
					{
						flag4 = false;
					}
				}
				if (flag4)
				{
					newData?.UpdateCurrentState();
				}
				(newData?.detailDatas?.Count).GetValueOrDefault();
				_ = newDetailCountForAnim;
				_ = 0;
				if (newDetailCountForAnim > 0)
				{
					SampleAnimationFirstFrame(item.m_animation, "anim_tasknode_new_refresh");
				}
				item.RefreshAllSkipDefaultAnim(newData);
				if (newDetailCountForAnim > 0 && item.parent is ITaskHudModule taskHudModule2)
				{
					taskHudModule2.RefreshTaskCutKey();
				}
				if (newDetailCountForAnim > 0)
				{
					item.SetTipText(TDWordsTable.GetData("ui_task_main_refresh").words.value);
				}
				else
				{
					animFinishCallback?.Invoke();
				}
			};
			List<(Animation, string)> list = item.BuildDetailAnimList("anim_taskitem_detail_complete");
			item.m_currentAnimPlayedFullDetailExit = list.Count > 0;
			AnimPlayList animPlayList2 = new AnimPlayList(list, 0.1f, func);
			if (newDetailCountForAnim > 0)
			{
				animPlayList2.SetNext(BuildSingleAnimList(item.m_animation, "anim_tasknode_new_refresh"), 0.2f).SetNext(BuildSingleAnimList(item.m_animation, "anim_taskitem_update_out"), 0.4f, animFinishCallback);
			}
			item.PlayDetailAnimList(animPlayList2);
		}
	}

	private sealed class TaskTargetChangeAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			List<int> removedIndices = GetRemovedDetailIndices(oldData, newData);
			item.RefreshAllSkipDefaultAnim(oldData);
			bool keepOldDetail = newData != null && newData.taskId > 0 && oldData != null && newData.taskId == oldData.taskId && newData.nodeId == oldData.nodeId && (newData.detailDatas == null || newData.detailDatas.Count == 0) && oldData.detailDatas != null && oldData.detailDatas.Count > 0;
			int valueOrDefault = (newData?.detailDatas?.Count).GetValueOrDefault();
			TaskItemUIRefreshData taskItemUIRefreshData = newData;
			bool isWaitingForNodeChange = taskItemUIRefreshData != null && taskItemUIRefreshData.playTaskUpdateAnim && newData.taskId > 0 && oldData != null && newData.taskId == oldData.taskId && newData.nodeId == oldData.nodeId && oldData.detailDatas != null && oldData.detailDatas.Count > 0;
			bool shouldPlayUpdateOut = !isWaitingForNodeChange && !keepOldDetail && valueOrDefault > 0;
			Action action = () =>
			{
				if ((isWaitingForNodeChange | keepOldDetail) && !shouldPlayUpdateOut)
				{
					if (TryGetPendingNodeChange(item, oldData, out var _))
					{
						animFinishCallback?.Invoke();
					}
					else
					{
						item.RefreshAllSkipDefaultAnim(oldData);
						animFinishCallback?.Invoke();
					}
				}
				else if (!keepOldDetail && removedIndices.Count == 0 && item.IsAnimDetailSnapshotSuperseded(newData))
				{
					item.RefreshAllSkipDefaultAnim(newData);
					item.HideSupersededAnimDetails();
					animFinishCallback?.Invoke();
				}
				else
				{
					item.RefreshAllSkipDefaultAnim(keepOldDetail ? oldData : newData);
					animFinishCallback?.Invoke();
				}
			};
			List<(Animation, string)> list = item.BuildDetailAnimListByIndices(removedIndices, "anim_taskitem_detail_complete");
			int count = item.BuildDetailAnimList("anim_taskitem_detail_complete").Count;
			item.m_currentAnimPlayedFullDetailExit = list.Count > 0 && list.Count == count;
			if (list.Count == 0)
			{
				action();
				if (item.IsPlaying() && shouldPlayUpdateOut)
				{
					AnimPlayList root = new AnimPlayList(BuildSingleAnimList(item.m_animation, "anim_taskitem_update_out"), 0.4f, animFinishCallback);
					item.m_animChainPlayer.PlayAnimList(root);
				}
			}
			else
			{
				AnimPlayList animPlayList = new AnimPlayList(list, 0.1f, action);
				if (shouldPlayUpdateOut)
				{
					animPlayList.SetNext(BuildSingleAnimList(item.m_animation, "anim_taskitem_update_out"), 0.4f, animFinishCallback);
				}
				item.PlayDetailAnimList(animPlayList);
			}
		}
	}

	private sealed class TaskOnlyRefreshAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			item.RefreshAllSkipDefaultAnim(newData);
			animFinishCallback?.Invoke();
		}
	}

	private sealed class TaskDefaultPlayAnimNode : ITaskAnimChainNode
	{
		public void Execute(CellTaskItem item, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, Action animFinishCallback)
		{
			item.m_lastAnimRefreshData = newData;
			item.RefreshAll(newData);
			AnimPlay root = new AnimPlay(func: () =>
			{
				item.SaveLastAnimRefreshData();
				animFinishCallback?.Invoke();
			}, anim: item.m_animation, name: "anim_taskitem_new_in", delay: 0.4f);
			item.m_animChainPlayer.PlayAnimChain(root);
		}
	}

	protected const string TASK_DETAILS = "taskDetails";

	protected const string TASK_TYPE_ICON = "taskTypeIcon";

	protected const string ON_CLICK_OPEN_TASK = "on_ClickOpenTask";

	protected const string TASK_DETAIL_LIST = "taskDetailList";

	protected const string COLOR_TASK_DETAILS = "color_taskDetails";

	protected const string TXT_TASKTIP = "txt_tasktip";

	protected LTextMeshProUGUIBinderWrap<string> m_taskDetails;

	protected LImageBinderWrap<string> m_taskTypeIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenTask;

	protected LListBinderModuleWrap<CellTaskDetail> m_taskDetailList;

	protected LTextMeshProUGUIBinderWrapColor m_colorTaskDetails;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTasktip;

	protected const string TASK_DETAIL_LIST_TRANS = "taskDetailListTrans";

	protected const string UPDATE_ANIMATION = "updateAnimation";

	protected const string CELL_TASK_DONE = "cellTaskDone";

	protected const string ANIM_CHAIN_PLAYER = "animChainPlayer";

	protected const string TRANS_GAMEPAD_KEY = "transGamepadKey";

	protected const string ALPHA_TEXT_DETAILS_BOX = "alpha_textDetailsBox";

	protected const string TASK_NODE_CANVAS_GROUP_PATH = "bg/taskNode";

	protected const string TRANS_SELF = "transSelf";

	protected const string OBJTASK_DETAILS = "objtaskDetails";

	protected const string SELF_TRANS = "selfTrans";

	protected const string SCROLL_TEXT = "ScrollText";

	protected const string TASK_DESCRIBE = "taskDescribe";

	protected const string TRANS_TARGETS = "transTargets";

	protected const string ANIMATION = "animation";

	protected const string FX = "fx";

	protected const string SELECTED = "selected";

	protected RectTransform m_taskDetailListTrans;

	protected Animation m_updateAnimation;

	protected RectTransform m_cellTaskDone;

	protected LAnimationChainPlayer m_animChainPlayer;

	protected RectTransform m_transGamepadKey;

	protected CanvasGroup m_alphaTextDetailsBox;

	protected RectTransform m_transSelf;

	protected RectTransform m_objtaskDetails;

	protected RectTransform m_selfTrans;

	protected RectTransform m_scrollText;

	protected LTextMeshProUGUI m_taskDescribe;

	protected RectTransform m_transTargets;

	protected Animation m_animation;

	protected RectTransform m_fx;

	protected RectTransform m_selected;

	protected CanvasGroup m_alphaTaskNode;

	private CellTaskItemData m_taskData = new CellTaskItemData();

	private readonly List<CellTaskDetailData> m_detailDatas = new List<CellTaskDetailData>();

	private readonly List<int> m_traceList = new List<int>();

	private readonly Dictionary<int, CellTaskDetail> m_detailCellDic = new Dictionary<int, CellTaskDetail>();

	private bool m_isMainTask;

	private string m_originText = string.Empty;

	private Tween m_textTween;

	private int m_scrollTimerId = -1;

	private bool timeDirty;

	private bool m_directRefreshPending;

	private int oldNodeId = -1;

	private bool m_challengeOccupied;

	private bool m_challengeAnimPending;

	private int m_sizeRefreshBatchDepth;

	private bool m_sizeRefreshPending;

	private bool m_detailTextMeshRefreshPending;

	public float TraceBeforeOutDelay = 0.5f;

	public float NodeBeforeOutDelay = 0.5f;

	private const float waitForTargetEndDelay = 0.1f;

	private const float waitForNewTaskDelay = 0.2f;

	private const float waitForNewTaskTipDelay = 0.5f;

	private const float waitForUpdateTipTaskDelay = 0.2f;

	private const float waitForEndRefresh = 0.4f;

	private bool m_skipRefreshAnimState;

	private TaskItemUIRefreshData m_lastAnimRefreshData;

	private bool isPlaying;

	private bool m_skipNextTaskTraceChangeDetailExit;

	private bool m_skipNextTaskNodeChangeDetailExit;

	private bool m_currentAnimPlayedFullDetailExit;

	private bool m_needsVisibleRefreshAfterHiddenCompletion;

	private bool m_taskAnimationSuppressedForPageHide;

	private bool m_needsTaskNodeStablePoseRestore;

	private TaskChangeStateType m_currentTaskAnimStateType;

	private TaskItemUIRefreshData m_startedTaskTraceStartData;

	private const int TaskTraceStartDiagnosisTaskId = 106009;

	private const int InitialPlayerTaskDiagnosisTaskId = 106001;

	private AudioSourceWrap m_PlayingWrap;

	private static readonly Dictionary<TaskChangeStateType, ITaskAnimChainNode> s_taskAnimChainNodes = new Dictionary<TaskChangeStateType, ITaskAnimChainNode>
	{
		{
			TaskChangeStateType.TaskTraceStart,
			new TaskTraceStartAnimNode()
		},
		{
			TaskChangeStateType.TaskTraceEnd,
			new TaskTraceEndAnimNode()
		},
		{
			TaskChangeStateType.TaskTraceChange,
			new TaskTraceChangeAnimNode()
		},
		{
			TaskChangeStateType.TaskNodeStart,
			new TaskNodeStartAnimNode()
		},
		{
			TaskChangeStateType.TaskNodeEnd,
			new TaskNodeEndAnimNode()
		},
		{
			TaskChangeStateType.TaskNodeChange,
			new TaskNodeChangeAnimNode()
		},
		{
			TaskChangeStateType.TaskTargetChange,
			new TaskTargetChangeAnimNode()
		},
		{
			TaskChangeStateType.TaskOnlyRfresh,
			new TaskOnlyRefreshAnimNode()
		},
		{
			TaskChangeStateType.TaskDefaultPlay,
			new TaskDefaultPlayAnimNode()
		}
	};

	internal bool IsBatchingSizeRefresh => m_sizeRefreshBatchDepth > 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_taskDetailListTrans = bind.GetComponent<RectTransform>("taskDetailListTrans");
		m_updateAnimation = bind.GetComponent<Animation>("updateAnimation");
		m_cellTaskDone = bind.GetComponent<RectTransform>("cellTaskDone");
		m_animChainPlayer = bind.GetComponent<LAnimationChainPlayer>("animChainPlayer");
		m_transGamepadKey = bind.GetComponent<RectTransform>("transGamepadKey");
		m_alphaTextDetailsBox = bind.GetComponent<CanvasGroup>("alpha_textDetailsBox");
		m_transSelf = bind.GetComponent<RectTransform>("transSelf");
		m_objtaskDetails = bind.GetComponent<RectTransform>("objtaskDetails");
		m_selfTrans = bind.GetComponent<RectTransform>("selfTrans");
		m_scrollText = bind.GetComponent<RectTransform>("ScrollText");
		m_taskDescribe = bind.GetComponent<LTextMeshProUGUI>("taskDescribe");
		m_transTargets = bind.GetComponent<RectTransform>("transTargets");
		m_animation = bind.GetComponent<Animation>("animation");
		m_fx = bind.GetComponent<RectTransform>("fx");
		m_selected = bind.GetComponent<RectTransform>("selected");
		m_taskDetails = new LTextMeshProUGUIBinderWrap<string>("taskDetails", bind);
		m_taskTypeIcon = new LImageBinderWrap<string>("taskTypeIcon", bind);
		m_onClickOpenTask = new LButtonBinderWrap<UnityAction>("on_ClickOpenTask", bind);
		m_taskDetailList = new LListBinderModuleWrap<CellTaskDetail>("taskDetailList", bind, this);
		m_colorTaskDetails = new LTextMeshProUGUIBinderWrapColor("color_taskDetails", bind);
		m_txtTasktip = new LTextMeshProUGUIBinderWrap<string>("txt_tasktip", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_taskDetailList.Dispose();
	}

	public override void Created()
	{
		TraceBeforeOutDelay = TDGameTable.GetData("TASKITEM_DELAY_FOR_OUT").floatVal;
		NodeBeforeOutDelay = TDGameTable.GetData("TASKITEM_REFRESH_DELAY_FOR_OUT").floatVal;
		m_onClickOpenTask.Add = OnClickOpenTask;
		m_taskDetailList.SetOnAddAction(OnTaskDetailAdd);
		m_taskDetailList.SetOnDeleteAction((GameObject _, int _, bool _, CellTaskDetail _) =>
		{
		});
		ConfigureTaskAnimationChainPlayer();
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Middle") ?? 0;
		AzurWorld.LeftHudFocusMgr?.InitFocusKey(this, anchorType, m_transGamepadKey, new Vector2(20f, 0f), 0.75f);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnRefreshDayTimeArrow);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.ForceUpdateTaskDetail, OnTaskDetailRefresh);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnRefreshDayTimeArrow);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.ForceUpdateTaskDetail, OnTaskDetailRefresh);
		Reset();
		m_challengeOccupied = false;
		m_challengeAnimPending = false;
		m_directRefreshPending = false;
	}

	public override void Destroy()
	{
		m_animChainPlayer?.ClearOnInterrupted();
		AzurWorld.LeftHudFocusMgr?.ClearAllKey(this);
		base.Destroy();
	}

	private void ConfigureTaskAnimationChainPlayer()
	{
		if (!(m_animChainPlayer == null))
		{
			m_animChainPlayer.SetOnInterrupted(OnAnimChainInterrupted);
		}
	}

	public void DefineIsMainTask(bool isMain)
	{
		m_isMainTask = isMain;
	}

	public void InitData(CellTaskItemData data)
	{
		m_taskData = data ?? new CellTaskItemData();
	}

	public void InitUIRefreshData(TaskItemUIRefreshData data)
	{
		SyncTaskDataFromUIRefreshData(data);
	}

	private void SyncTaskDataFromUIRefreshData(TaskItemUIRefreshData data)
	{
		if (!m_challengeOccupied)
		{
			bool flag = data != null && m_taskData.taskId == data.taskId && m_taskData.nodeId == data.nodeId;
			if (!((m_taskData.taskChangeReason == TaskChangeStateType.TaskTargetChange) & flag))
			{
				m_taskData.taskId = data.taskId;
				m_taskData.nodeId = data.nodeId;
				m_taskData.isEndTask = data.isEndTask;
				m_taskData.taskChangeReason = data.taskChangeReason;
				m_taskData.taskTraceChangeType = data.taskTraceChangeType;
				m_taskData.taskTraceChangeState = data.taskTraceChangeState;
			}
		}
	}

	public List<Animation> GetOldAnimations(Dictionary<int, TaskTargetChangeType> index2TaskDetailState, TaskAnimType type)
	{
		if (type != TaskAnimType.Target)
		{
			return GetTitleAnimations();
		}
		return GetDetailOldAnimations(index2TaskDetailState);
	}

	public (List<Animation>, int refreshNodeId) GetNewAnimations(int taskId, int nodeId, TaskAnimType type, TaskAnimState state, TaskChangeStateType changeState)
	{
		if (type == TaskAnimType.Target)
		{
			return GetDetailNewAnimations();
		}
		TaskItemUIRefreshData taskItemUIRefreshData = AzurWorld.TaskMgr.GetTaskUIModule().BuildTaskItemUIRefreshData(taskId, changeState, type, state, m_isMainTask);
		bool num = changeState == TaskChangeStateType.TaskTraceStart && m_taskData.taskId <= 0;
		InitData(new CellTaskItemData
		{
			index2Details = new Dictionary<int, TaskTargetChangeType>()
		});
		InitUIRefreshData(taskItemUIRefreshData);
		if (num && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId > 0 && (taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0)
		{
			taskItemUIRefreshData.UpdateCurrentState();
			RefreshAllSkipDefaultAnim(taskItemUIRefreshData);
		}
		List<Animation> titleNewAnimations = GetTitleNewAnimations();
		if (taskId > 0 && nodeId > 0)
		{
			SetSelfActive(isActive: true);
		}
		return (titleNewAnimations, refreshNodeId: AzurWorld.TaskMgr.GetExcuteNode(taskId));
	}

	public void RegisterAnimEvent()
	{
		if (m_taskData.taskTraceChangeType == TaskAnimType.Target)
		{
			CellTaskDetailAddEvent();
		}
		else
		{
			CellTaskAddEvent();
		}
	}

	public void UnregisterAnimEvent()
	{
		if (m_taskData.taskTraceChangeType == TaskAnimType.Target)
		{
			CellTaskDetailRemoveEvent();
		}
		else
		{
			CellTaskRemoveEvent();
		}
	}

	public void OnAnimationEnd(int taskId, int nodeId, int taskTraceChangeType, TaskChangeStateType taskChangeReason)
	{
		CellTaskAnimationEndCallBackName(taskId, nodeId, taskTraceChangeType, taskChangeReason);
	}

	private List<Animation> GetTitleAnimations()
	{
		List<Animation> list = new List<Animation>();
		if (m_animation != null)
		{
			list.Add(m_animation);
		}
		return list;
	}

	private List<Animation> GetTitleNewAnimations()
	{
		RefreshAll();
		return GetTitleAnimations();
	}

	private List<Animation> GetDetailOldAnimations(Dictionary<int, TaskTargetChangeType> index2Details)
	{
		List<Animation> list = new List<Animation>();
		Dictionary<int, TaskTargetChangeType> dictionary = index2Details ?? new Dictionary<int, TaskTargetChangeType>();
		if (m_taskData.taskChangeReason == TaskChangeStateType.TaskTargetChange)
		{
			List<CellTaskDetail> list2 = m_detailCellDic.Values.ToList();
			for (int i = 0; i < m_detailDatas.Count; i++)
			{
				if (!dictionary.TryGetValue(m_detailDatas.get_Item(i).index, out var value) || value != TaskTargetChangeType.TargetCompleted)
				{
					continue;
				}
				Animation animation = null;
				foreach (CellTaskDetail item in list2)
				{
					if (item.GetIndex() == m_detailDatas.get_Item(i).index)
					{
						animation = item.GetAnimationComponent();
						break;
					}
				}
				if (animation != null && !list.Contains(animation))
				{
					list.Add(animation);
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, CellTaskDetail> item2 in m_detailCellDic)
			{
				if (IsValidDetailCellIndex(item2.Key))
				{
					Animation animationComponent = item2.Value.GetAnimationComponent();
					if (animationComponent != null)
					{
						list.Add(animationComponent);
					}
				}
			}
		}
		return list;
	}

	private (List<Animation>, int refreshNodeId) GetDetailNewAnimations()
	{
		int item = RefreshAll();
		List<Animation> list = new List<Animation>();
		foreach (KeyValuePair<int, CellTaskDetail> item2 in m_detailCellDic)
		{
			if (IsValidDetailCellIndex(item2.Key))
			{
				Animation animationComponent = item2.Value.GetAnimationComponent();
				if (animationComponent != null)
				{
					list.Add(animationComponent);
				}
			}
		}
		return (list, refreshNodeId: item);
	}

	public void CellTaskRemoveEvent()
	{
	}

	public void CellTaskAddEvent()
	{
	}

	public void CellTaskDetailRemoveEvent()
	{
	}

	public void CellTaskDetailAddEvent()
	{
	}

	public void CellTaskAnimationEndCallBackName(int taskId, int nodeId, int taskTraceChangeType, TaskChangeStateType taskChangeReason)
	{
		if (!m_isMainTask && taskTraceChangeType == 1 && taskChangeReason == TaskChangeStateType.TaskTraceEnd)
		{
			if (m_fx != null)
			{
				m_fx.gameObject.SetActive(value: false);
			}
			SetTaskEnd();
			if (parent is ITaskHudModule taskHudModule)
			{
				taskHudModule.RefreshTaskCutKey();
			}
			RefreshAnimationAlpha();
			return;
		}
		if (m_fx != null)
		{
			m_fx.gameObject.SetActive(value: false);
		}
		if (taskTraceChangeType == 2 && taskChangeReason == TaskChangeStateType.TaskTargetChange)
		{
			int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(m_taskData.taskId);
			if (m_taskData.taskId == taskId && m_taskData.nodeId == nodeId && excuteNode == m_taskData.nodeId)
			{
				RefreshAll();
			}
			else
			{
				m_detailCellDic.Clear();
				m_detailDatas.Clear();
				m_taskDetailList.Count = 0;
				if (m_taskData.taskId > 0 && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(m_taskData.taskId) && TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_taskData.taskId).type == 9)
				{
					AzurWorld.TaskMgr.RefreshTaskTraceInfo();
					AzurWorld.TaskMgr.GetTaskUIModule().RefreshModuleTask();
					AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
				}
			}
		}
		else
		{
			if (parent is ITaskHudModule taskHudModule2)
			{
				taskHudModule2.RefreshTaskCutKey();
			}
			CellRefreshAnimState();
		}
		int excuteNode2 = AzurWorld.TaskMgr.GetExcuteNode(m_taskData.taskId);
		if (oldNodeId != excuteNode2)
		{
			timeDirty = false;
		}
		if (timeDirty)
		{
			timeDirty = false;
			TaskItemUIRefreshData taskItemUIRefreshData = AzurWorld.TaskMgr.GetTaskUIModule().GetTaskItemUIRefreshData(m_isMainTask);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.UpdateCurrentState())
			{
				RefreshDirectData(taskItemUIRefreshData);
			}
		}
		RefreshAnimationAlpha();
	}

	private void RefreshAnimationAlpha()
	{
		if (!(m_scrollText == null))
		{
			CanvasGroup component = m_scrollText.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}
	}

	public void CellRefreshAnimState()
	{
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value.PlayAnim("anim_taskitem_detail_new_in");
		}
		if (m_alphaTextDetailsBox != null)
		{
			m_alphaTextDetailsBox.alpha = 1f;
		}
	}

	public int RefreshAll(TaskItemUIRefreshData refreshData)
	{
		return RefreshAllInternal(refreshData);
	}

	public int RefreshAll()
	{
		return RefreshAllInternal(AzurWorld.TaskMgr.GetTaskUIModule().GetTaskItemUIRefreshData(m_isMainTask));
	}

	private int RefreshAllInternal(TaskItemUIRefreshData refreshData)
	{
		m_traceList.Clear();
		InitUIRefreshData(refreshData);
		int taskId = refreshData?.taskId ?? (-1);
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (refreshData == null || refreshData.isEndTask)
		{
			if (ShouldKeepEndedNonMainTaskHidden())
			{
				SetSelfActive(isActive: false);
				return excuteNode;
			}
			RefreshLimitDetail(refreshData);
		}
		else
		{
			RefreshTask(refreshData);
			if (!m_skipRefreshAnimState && parent is ITaskHudModule taskHudModule)
			{
				taskHudModule.RefreshTaskCutKey();
			}
		}
		if (!ShouldSkipRefreshAllAnimState() && !m_skipRefreshAnimState)
		{
			CellRefreshAnimState();
		}
		return excuteNode;
	}

	private bool ShouldKeepEndedNonMainTaskHidden()
	{
		if (!m_isMainTask && m_taskData.taskId <= 0 && AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskInstance();
		}
		return false;
	}

	private bool ShouldSkipRefreshAllAnimState()
	{
		if (m_taskData.taskTraceChangeType == TaskAnimType.Target)
		{
			if (m_taskData.taskTraceChangeState != TaskAnimState.OnlyEnter && m_taskData.taskTraceChangeState != TaskAnimState.OnlyExit)
			{
				return m_taskData.taskTraceChangeState == TaskAnimState.ExitThenEnter;
			}
			return true;
		}
		return false;
	}

	public void RefreshTask()
	{
		RefreshTask(AzurWorld.TaskMgr.GetTaskUIModule().GetTaskItemUIRefreshData(m_isMainTask));
	}

	private void RefreshTask(TaskItemUIRefreshData refreshData)
	{
		RefreshUI(refreshData);
		RefreshTimers();
	}

	public void RefreshTaskSize()
	{
		BeginSizeRefreshBatch();
		m_sizeRefreshPending = true;
		try
		{
			foreach (CellTaskDetail value in m_detailCellDic.Values)
			{
				value.Refresh();
			}
		}
		finally
		{
			EndSizeRefreshBatch();
		}
	}

	public void RefreshSize()
	{
		if (IsBatchingSizeRefresh)
		{
			m_sizeRefreshPending = true;
			return;
		}
		m_sizeRefreshPending = false;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_transSelf);
		OnRefreshSize();
		FlushPendingDetailTextMeshRefresh();
	}

	private void BeginSizeRefreshBatch()
	{
		m_sizeRefreshBatchDepth++;
	}

	private void EndSizeRefreshBatch()
	{
		m_sizeRefreshBatchDepth--;
		if (m_sizeRefreshBatchDepth == 0)
		{
			FlushQueuedSizeRefresh();
		}
	}

	internal void QueueDetailTextMeshRefresh()
	{
		m_detailTextMeshRefreshPending = true;
	}

	internal void FlushPendingDetailTextMeshRefresh()
	{
		if (!m_detailTextMeshRefreshPending || IsBatchingSizeRefresh || parent is ModuleTask { IsBatchingLayoutRefresh: not false })
		{
			return;
		}
		m_detailTextMeshRefreshPending = false;
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value?.RefreshTextMeshAfterLayout();
		}
	}

	private void QueueSizeRefresh()
	{
		if (!IsBatchingSizeRefresh)
		{
			RefreshSize();
		}
		else
		{
			m_sizeRefreshPending = true;
		}
	}

	private void FlushQueuedSizeRefresh()
	{
		if (!IsBatchingSizeRefresh)
		{
			if (m_sizeRefreshPending)
			{
				RefreshSize();
			}
			else
			{
				FlushPendingDetailTextMeshRefresh();
			}
		}
	}

	public bool HasCutKey()
	{
		return m_traceList.Count > 0;
	}

	public void GetCellTaskDetails(out List<CellTaskDetail> selectables)
	{
		selectables = m_detailCellDic.Values.ToList();
	}

	public void SetGamepadKey(bool isShow)
	{
		AzurWorld.LeftHudFocusMgr?.SetFocusKey(this, isShow);
	}

	private bool CheckClickAvaliable()
	{
		return m_taskData.taskId > 0;
	}

	private void LogTaskCutKeyBlockedByNewTask(bool requested)
	{
		if (requested && m_taskData.taskId > 0)
		{
			AzurWorld.TaskMgr.GetTaskUIModule().GetIsNewTaskRunnning();
		}
	}

	public void SetCutKey(bool isShowCutKey)
	{
		LogTaskCutKeyBlockedByNewTask(isShowCutKey);
		if (m_traceList.Count <= 0)
		{
			List<CellTaskDetail> list = m_detailCellDic.Values.ToList();
			if (list.Count <= 0)
			{
				return;
			}
			list.get_Item(0).HideCutKey();
			m_selected.gameObject.SetActive(value: false);
			if (!isShowCutKey)
			{
				return;
			}
			m_selected.gameObject.SetActive(value: true);
			if (!AppConfigManager.IsMobilePlatformForUI && list.get_Item(0).CanShowCutKey())
			{
				if (CheckClickAvaliable() && !AzurWorld.TaskMgr.GetTaskUIModule().GetIsNewTaskRunnning())
				{
					list.get_Item(0).ShowCutKey();
				}
			}
			else
			{
				_ = AppConfigManager.IsMobilePlatformForUI;
			}
		}
		else
		{
			if (!m_detailCellDic.TryGetValue(m_traceList.get_Item(0), out var value))
			{
				return;
			}
			value.HideCutKey();
			m_selected.gameObject.SetActive(value: false);
			if (isShowCutKey)
			{
				m_selected.gameObject.SetActive(value: true);
				if (!AppConfigManager.IsMobilePlatformForUI && CheckClickAvaliable() && !AzurWorld.TaskMgr.GetTaskUIModule().GetIsNewTaskRunnning())
				{
					value.ShowCutKey();
				}
			}
		}
	}

	public void HideCutKey()
	{
		m_selected.gameObject.SetActive(value: false);
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			value.HideCutKey();
		}
	}

	public int? GetTaskType()
	{
		if (m_taskData.taskId == 0)
		{
			return 1;
		}
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(m_taskData.taskId))
		{
			return null;
		}
		return TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_taskData.taskId).tabType;
	}

	public void SetTaskEnd()
	{
		if (!m_challengeOccupied && !m_isMainTask)
		{
			m_taskData.taskId = -1;
			m_taskData.nodeId = -1;
			m_taskData.taskTraceChangeType = TaskAnimType.None;
			m_taskData.taskTraceChangeState = TaskAnimState.None;
			m_taskData.isEndTask = true;
			m_taskData.index2Details.Clear();
			m_traceList.Clear();
			SetSelfActive(isActive: false);
		}
	}

	public void SetSelfActive(bool isActive)
	{
		if (isActive)
		{
			_ = m_isMainTask;
		}
		if (!isActive)
		{
			HideCutKey();
		}
		if (m_selfTrans != null)
		{
			m_selfTrans.gameObject.SetActive(isActive);
		}
	}

	private string GetTaskDetailsComponentText()
	{
		if (!(m_taskDetails.bindData.obj is LTextMeshProUGUI lTextMeshProUGUI))
		{
			return null;
		}
		return lTextMeshProUGUI.text;
	}

	public void RefreshChallengeTargetUI(string title, List<string> targetTexts, bool playAnimation)
	{
		m_challengeOccupied = true;
		m_taskDetails.Value = title ?? string.Empty;
		m_originText = m_taskDetails.Value;
		m_detailDatas.Clear();
		m_detailCellDic.Clear();
		for (int i = 0; i < targetTexts.Count; i++)
		{
			m_detailDatas.Add(new CellTaskDetailData
			{
				activeDetails = true,
				taskDetails = targetTexts.get_Item(i),
				taskTrace = string.Empty,
				taskBtnObj = false,
				activeTraceLimit = false,
				refreshParentSizeCb = QueueSizeRefresh
			});
		}
		m_challengeAnimPending = playAnimation;
		BeginSizeRefreshBatch();
		try
		{
			m_taskDetailList.Count = m_detailDatas.Count;
			TryCompleteChallengeDetailAnimation();
		}
		finally
		{
			EndSizeRefreshBatch();
		}
	}

	private void TryCompleteChallengeDetailAnimation()
	{
		if (!m_challengeAnimPending)
		{
			return;
		}
		for (int i = 0; i < m_detailDatas.Count; i++)
		{
			if (!m_detailCellDic.TryGetValue(i, out var value) || value == null)
			{
				return;
			}
		}
		m_challengeAnimPending = false;
	}

	public void HideChallengeTemporary()
	{
		SetSelfActive(isActive: false);
	}

	public void ReleaseChallengeOccupation()
	{
		m_challengeOccupied = false;
		m_challengeAnimPending = false;
	}

	public bool IsSelfActive()
	{
		if (m_selfTrans != null)
		{
			return m_selfTrans.gameObject.activeSelf;
		}
		return false;
	}

	public int GetCurrentTaskId()
	{
		return m_taskData.taskId;
	}

	public int GetCurrentNodeId()
	{
		return m_taskData.nodeId;
	}

	public void OnClickTask()
	{
		if (m_taskData.taskId <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_task_main_notask"));
		}
		else
		{
			PageTask.OpenTaskJumpTarget(m_taskData.taskId, null, isScreenShortcutTrigger: true);
		}
	}

	private void OnRefreshDayTimeArrow(EWorldEvent id, VarList args)
	{
		if (!IsTaskItemAnimFinished())
		{
			oldNodeId = m_taskData.nodeId;
			timeDirty = true;
			m_directRefreshPending = true;
			return;
		}
		if (ShouldSkipDirectRefreshForPendingTaskAnim("DayTimeArrow"))
		{
			m_directRefreshPending = true;
			return;
		}
		TaskItemUIRefreshData directRefreshTaskData = GetDirectRefreshTaskData();
		if (directRefreshTaskData.UpdateCurrentState())
		{
			RefreshDirectData(directRefreshTaskData);
		}
	}

	private void OnTaskDetailRefresh(ETaskEvent id, VarList args)
	{
		if (!IsTaskItemAnimFinished())
		{
			m_directRefreshPending = true;
			return;
		}
		if (ShouldSkipDirectRefreshForPendingTaskAnim("ForceUpdateTaskDetail"))
		{
			m_directRefreshPending = true;
			return;
		}
		TaskItemUIRefreshData directRefreshTaskData = GetDirectRefreshTaskData();
		if (directRefreshTaskData != null && directRefreshTaskData.UpdateCurrentState())
		{
			if (IsIncompleteDirectTaskRefreshData(directRefreshTaskData))
			{
				m_directRefreshPending = true;
				return;
			}
			m_directRefreshPending = false;
			RefreshDirectData(directRefreshTaskData);
		}
	}

	private void TryConsumePendingDirectRefresh()
	{
		bool flag = IsTaskItemAnimFinished();
		if (!m_directRefreshPending || !flag)
		{
			return;
		}
		m_directRefreshPending = false;
		TaskItemUIRefreshData directRefreshTaskData = GetDirectRefreshTaskData();
		if (directRefreshTaskData != null && directRefreshTaskData.UpdateCurrentState())
		{
			if (IsIncompleteDirectTaskRefreshData(directRefreshTaskData))
			{
				m_directRefreshPending = true;
			}
			else
			{
				RefreshDirectData(directRefreshTaskData);
			}
		}
	}

	private void RefreshDirectData(TaskItemUIRefreshData taskData)
	{
		bool flag = taskData != null && taskData.taskId <= 0 && taskData.isEndTask;
		bool flag2 = HasPendingTaskAnimationData();
		if (flag && ((m_taskData.taskId > 0) | flag2))
		{
			return;
		}
		if (flag && !m_isMainTask && m_taskData.taskId <= 0)
		{
			SetSelfActive(isActive: false);
			return;
		}
		int valueOrDefault = (taskData?.detailDatas?.Count).GetValueOrDefault();
		if (taskData != null && taskData.taskId > 0 && taskData.taskId == m_taskData.taskId && taskData.nodeId == m_taskData.nodeId && valueOrDefault == 0 && m_detailDatas.Count > 0)
		{
			return;
		}
		bool skipRefreshAnimState = m_skipRefreshAnimState;
		m_skipRefreshAnimState = true;
		try
		{
			RefreshAllInternal(taskData);
		}
		finally
		{
			m_skipRefreshAnimState = skipRefreshAnimState;
		}
	}

	private bool IsIncompleteDirectTaskRefreshData(TaskItemUIRefreshData taskData)
	{
		if (taskData == null || taskData.taskId <= 0)
		{
			return false;
		}
		List<CellTaskDetailData> detailDatas = taskData.detailDatas;
		if (detailDatas == null || detailDatas.Count == 0)
		{
			return !m_isMainTask;
		}
		if (!m_isMainTask)
		{
			return taskData.isEndTask;
		}
		return false;
	}

	private TaskItemUIRefreshData GetDirectRefreshTaskData()
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		TaskItemUIRefreshData taskItemUIRefreshData = taskUIModule.GetTaskItemUIRefreshData(m_isMainTask);
		if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0)
		{
			return taskItemUIRefreshData;
		}
		bool isDungeonModule = taskUIModule.IsDungeonTaskHudPresentationActive() || (m_isMainTask && AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene());
		List<int> moduleTaskHudList = taskUIModule.GetModuleTaskHudList(isDungeonModule);
		int num = ((!m_isMainTask) ? 1 : 0);
		if (moduleTaskHudList == null || moduleTaskHudList.Count <= num || moduleTaskHudList.get_Item(num) <= 0)
		{
			return taskItemUIRefreshData;
		}
		int taskId = moduleTaskHudList.get_Item(num);
		return taskUIModule.BuildTaskItemUIRefreshData(taskId, TaskChangeStateType.TaskOnlyRfresh, TaskAnimType.None, TaskAnimState.None, m_isMainTask);
	}

	private bool ShouldSkipDirectRefreshForPendingTaskAnim(string reason)
	{
		if (m_taskData.taskId <= 0)
		{
			return false;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> list = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		if (list != null && list.Count > 1)
		{
			return true;
		}
		List<TraceTaskModuleChangeData> list2 = taskUIModule.TaskShowChangeResult();
		if (list2 == null || list2.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			TraceTaskModuleChangeData traceTaskModuleChangeData = list2.get_Item(i);
			if (traceTaskModuleChangeData.taskId == m_taskData.taskId && traceTaskModuleChangeData.type != TaskChangeStateType.None)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasPendingTaskAnimationData()
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> list = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.isValid)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickOpenTask()
	{
		if (parent is ITaskHudModule taskHudModule && taskHudModule.GetSelectedTaskItem() != this)
		{
			int taskIdForSelection = GetTaskIdForSelection();
			AzurWorld.TaskMgr.GetTaskUIModule().SetCurrentSelectedTaskId(taskIdForSelection);
			taskHudModule.RefreshTaskCutKey();
			if (taskIdForSelection != m_taskData.taskId)
			{
				return;
			}
		}
		OnClickTask();
	}

	private int GetTaskIdForSelection()
	{
		List<int> showTraceTaskHudList = AzurWorld.TaskMgr.GetShowTraceTaskHudList();
		int num = ((!m_isMainTask) ? 1 : 0);
		if (showTraceTaskHudList != null && num < showTraceTaskHudList.Count && showTraceTaskHudList.get_Item(num) > 0)
		{
			return showTraceTaskHudList.get_Item(num);
		}
		return m_taskData.taskId;
	}

	private void OnTaskDetailAdd(GameObject go, int index, bool isReload, CellTaskDetail cell)
	{
		m_detailCellDic.set_Item(index, cell);
		if (index < m_detailDatas.Count)
		{
			cell.SetDataContent(m_detailDatas.get_Item(index), index, m_challengeAnimPending);
		}
		TryCompleteChallengeDetailAnimation();
	}

	private void RefreshUI(TaskItemUIRefreshData refreshData)
	{
		if (!m_challengeOccupied && refreshData != null && !refreshData.isEndTask && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(refreshData.taskId))
		{
			ApplyTaskItemBaseUI(refreshData);
			RefreshDetailList(refreshData);
		}
	}

	private void RefreshTimers()
	{
		Reset();
		if (string.IsNullOrEmpty(m_originText))
		{
			return;
		}
		m_taskDetails.Value = m_originText;
		if (m_objtaskDetails == null)
		{
			return;
		}
		m_objtaskDetails.localPosition = Vector3.zero;
		if (!NeedScrollText(m_originText))
		{
			return;
		}
		m_taskDetails.Value = TruncateText(m_originText);
		m_scrollTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			m_taskDetails.Value = m_originText;
			m_textTween?.Kill();
			m_textTween = m_objtaskDetails.DOLocalMoveX(-200f, 5f).SetEase(Ease.Linear).OnComplete(() =>
			{
				m_objtaskDetails.localPosition = Vector3.zero;
				m_taskDetails.Value = TruncateText(m_originText);
			});
		}, 15f, -1, "CellTaskItemScroll");
	}

	private void RefreshLimitDetail(TaskItemUIRefreshData refreshData)
	{
		if (!m_challengeOccupied)
		{
			ApplyTaskItemRefreshData(refreshData);
		}
	}

	private void RefreshDetailList(TaskItemUIRefreshData refreshData)
	{
		int taskId = refreshData?.taskId ?? (-1);
		if (!ShouldKeepDetailsForPendingEmptyRefresh(taskId, refreshData))
		{
			ApplyTaskItemRefreshData(refreshData);
			if (m_detailDatas.Count == 0)
			{
				m_detailCellDic.Clear();
			}
		}
	}

	private void ApplyTaskItemRefreshData(TaskItemUIRefreshData refreshData)
	{
		ApplyTaskItemBaseUI(refreshData);
		ApplyTaskItemDetailData(refreshData);
	}

	private void ApplyTaskItemBaseUI(TaskItemUIRefreshData refreshData)
	{
		if (refreshData != null && refreshData.isValid)
		{
			m_taskDetails.Value = refreshData.taskTitle;
			m_originText = m_taskDetails.Value ?? string.Empty;
			if (refreshData.hasTitleColor)
			{
				m_colorTaskDetails.Value = refreshData.titleColor;
			}
			if (refreshData.hasTaskTypeIcon)
			{
				m_taskTypeIcon.Value = refreshData.taskTypeIcon;
			}
		}
	}

	private void ApplyTaskItemDetailData(TaskItemUIRefreshData refreshData)
	{
		if (refreshData == null || !refreshData.isValid)
		{
			return;
		}
		m_detailDatas.Clear();
		for (int i = 0; i < refreshData.detailDatas.Count; i++)
		{
			CellTaskDetailData cellTaskDetailData = CloneDetailData(refreshData.detailDatas.get_Item(i));
			cellTaskDetailData.refreshParentSizeCb = QueueSizeRefresh;
			m_detailDatas.Add(cellTaskDetailData);
		}
		m_traceList.Clear();
		m_traceList.AddRange(refreshData.traceList);
		BeginSizeRefreshBatch();
		try
		{
			foreach (KeyValuePair<int, CellTaskDetail> item in m_detailCellDic)
			{
				if (item.Value != null && item.Key >= 0 && item.Key < m_detailDatas.Count)
				{
					item.Value.SetDataContent(m_detailDatas.get_Item(item.Key), item.Key);
				}
			}
			m_taskDetailList.Count = m_detailDatas.Count;
			PruneOrphanDetailCells();
		}
		finally
		{
			EndSizeRefreshBatch();
		}
	}

	private void PruneOrphanDetailCells()
	{
		if (m_detailCellDic.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CellTaskDetail> item in m_detailCellDic)
		{
			if (item.Key < 0 || item.Key >= m_detailDatas.Count)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_detailCellDic.Remove(list.get_Item(i));
		}
	}

	private bool ShouldKeepDetailsForPendingEmptyRefresh(int taskId, TaskItemUIRefreshData refreshData)
	{
		if (taskId <= 0 || taskId != m_taskData.taskId || m_taskData.nodeId <= 0 || m_detailDatas.Count <= 0)
		{
			return false;
		}
		if (AzurWorld.TaskMgr.GetExcuteNode(taskId) != m_taskData.nodeId)
		{
			return false;
		}
		if (refreshData != null && refreshData.hasUseForDetailTraceInfo)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < m_detailDatas.Count; i++)
		{
			if (m_detailDatas.get_Item(i).active_go && m_detailDatas.get_Item(i).index >= 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	private bool IsValidDetailCellIndex(int index)
	{
		if (index >= 0 && index < m_detailDatas.Count)
		{
			return m_detailDatas.get_Item(index).active_go;
		}
		return false;
	}

	private static CellTaskDetailData CloneDetailData(CellTaskDetailData data)
	{
		if (data == null)
		{
			return new CellTaskDetailData();
		}
		return new CellTaskDetailData
		{
			index = data.index,
			active_go = data.active_go,
			activeDetails = data.activeDetails,
			hideDetailsParent = data.hideDetailsParent,
			taskDetails = data.taskDetails,
			taskTrace = data.taskTrace,
			jumpId = data.jumpId,
			traceLimit = data.traceLimit,
			taskBtnObj = data.taskBtnObj,
			isNoTaskPlaceholder = data.isNoTaskPlaceholder,
			activeTraceLimit = data.activeTraceLimit,
			isSecondary = data.isSecondary,
			activeWaitBar = data.activeWaitBar,
			refreshParentSizeCb = data.refreshParentSizeCb
		};
	}

	private void OpenBigMap(int taskId, int nodeId, int index)
	{
		AzurWorld.TaskMgr.OpenMapByTaskId(taskId, nodeId, index, null, forceShowTask: true);
	}

	private void OnRefreshSize()
	{
		if (parent is ITaskHudModule taskHudModule)
		{
			taskHudModule.CheckLayoutSize();
		}
	}

	private int ClearCache(TaskItemUIRefreshData newData)
	{
		if (m_isMainTask)
		{
			return AzurWorld.TaskMgr.GetTaskUIModule().ClearMainQueueCache(newData);
		}
		return AzurWorld.TaskMgr.GetTaskUIModule().ClearSubQueueCache(newData);
	}

	public void ClearDetailsTemp()
	{
		m_taskDetailList.Count = 0;
	}

	public void SetTipText(string txt)
	{
		GameObject gameObject = null;
		bool flag = false;
		if (m_txtTasktip.bindData.obj is Component { transform: var transform })
		{
			while (transform != null && transform.name != "moduleTaskUpdate")
			{
				transform = transform.parent;
			}
			if (transform != null && !transform.gameObject.activeSelf)
			{
				gameObject = transform.gameObject;
				gameObject.SetActive(value: true);
				flag = true;
			}
		}
		try
		{
			m_txtTasktip.Value = txt;
		}
		finally
		{
			if (flag && gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	private bool HideTaskUpdateTipVisual()
	{
		if (!(m_txtTasktip.bindData.obj is Component { transform: var transform }))
		{
			return false;
		}
		while (transform != null && transform.name != "moduleTaskUpdate")
		{
			transform = transform.parent;
		}
		if (transform == null)
		{
			return false;
		}
		bool activeSelf = transform.gameObject.activeSelf;
		transform.gameObject.SetActive(value: false);
		return activeSelf;
	}

	private bool RestoreTaskAnimationVisualAfterHidden()
	{
		TryRestorePendingTaskNodeStablePose(force: true);
		RestoreTaskNodeCanvasGroupAlpha();
		RefreshAnimationAlpha();
		if (m_alphaTextDetailsBox != null)
		{
			m_alphaTextDetailsBox.alpha = 1f;
		}
		return HideTaskUpdateTipVisual();
	}

	private float RestoreTaskNodeCanvasGroupAlpha()
	{
		if (m_alphaTaskNode == null)
		{
			Transform transform = ((m_animation != null) ? m_animation.transform : m_transSelf);
			Transform transform2 = ((transform != null) ? transform.Find("bg/taskNode") : null);
			if (transform2 != null)
			{
				m_alphaTaskNode = transform2.GetComponent<CanvasGroup>();
			}
		}
		if (m_alphaTaskNode == null)
		{
			return -1f;
		}
		float alpha = m_alphaTaskNode.alpha;
		m_alphaTaskNode.alpha = 1f;
		return alpha;
	}

	private void Reset()
	{
		if (m_scrollTimerId > 0)
		{
			TimerMgr.instance.Stop(m_scrollTimerId);
			m_scrollTimerId = -1;
		}
		m_textTween?.Kill();
		m_textTween = null;
	}

	private static bool NeedScrollText(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return text.Length > 10;
		}
		return false;
	}

	private static string TruncateText(string text)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= 9)
		{
			return text ?? string.Empty;
		}
		return text.Substring(0, 9) + "...";
	}

	public void PlayAnimState(bool isMain, bool DefaultPlay = false)
	{
		ConfigureTaskAnimationChainPlayer();
		TryRestorePendingTaskNodeStablePose();
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		TaskItemUIRefreshData pendingRealTaskTraceStartData = GetPendingRealTaskTraceStartData(taskUIModule, isMain);
		if (pendingRealTaskTraceStartData != null)
		{
			LogTaskTraceStartVisibilityDiagnosis("Enter", pendingRealTaskTraceStartData.taskId, pendingRealTaskTraceStartData.nodeId);
		}
		bool flag = (isMain ? (taskUIModule.GetActiveMainTaskQueue().Count > 1) : (taskUIModule.GetActiveSubTaskQueue().Count > 1));
		if (DefaultPlay && !flag)
		{
			PlayDefaultAnim(isMain);
			return;
		}
		if (IsPlaying())
		{
			if (!IsTaskItemAnimFinished())
			{
				if (pendingRealTaskTraceStartData != null)
				{
					LogTaskTraceStartVisibilityDiagnosis("BlockedPlaying", pendingRealTaskTraceStartData.taskId, pendingRealTaskTraceStartData.nodeId);
				}
				return;
			}
			isPlaying = false;
			if (TryApplyLatestTaskDataWithoutAnimation(taskUIModule, isMain))
			{
				return;
			}
		}
		if (m_needsVisibleRefreshAfterHiddenCompletion & flag)
		{
			if (TryApplyLatestTaskDataWithoutAnimation(taskUIModule, isMain))
			{
				return;
			}
			m_needsVisibleRefreshAfterHiddenCompletion = false;
		}
		if (m_taskAnimationSuppressedForPageHide || (m_animChainPlayer != null && (!m_animChainPlayer.isActiveAndEnabled || !m_animChainPlayer.gameObject.activeInHierarchy)))
		{
			if (pendingRealTaskTraceStartData != null)
			{
				LogTaskTraceStartVisibilityDiagnosis("Hidden", pendingRealTaskTraceStartData.taskId, pendingRealTaskTraceStartData.nodeId);
			}
			TryApplyLatestTaskDataWithoutAnimation(taskUIModule, isMain);
			return;
		}
		bool resolvedByPendingTaskTraceStart = false;
		bool flag2 = TrySettleStartedTaskTraceStart(taskUIModule, isMain);
		bool waitForCompleteData = false;
		TaskChangeStateType taskChangeStateType;
		if (!flag2 && TryResolvePendingTaskTraceStart(taskUIModule, isMain, out var newData, out var oldData, out waitForCompleteData))
		{
			taskChangeStateType = TaskChangeStateType.TaskTraceStart;
			resolvedByPendingTaskTraceStart = true;
		}
		else
		{
			if (waitForCompleteData)
			{
				return;
			}
			taskChangeStateType = ((!isMain) ? taskUIModule.GetSubTaskChangeStateType(out newData, out oldData) : taskUIModule.GetMainTaskChangeStateType(out newData, out oldData));
		}
		if (taskChangeStateType == TaskChangeStateType.TaskTraceStart)
		{
			LogTaskTraceStartDiagnosis(taskUIModule, isMain, oldData, newData, resolvedByPendingTaskTraceStart);
			if (newData != null)
			{
				LogTaskTraceStartVisibilityDiagnosis("Select", newData.taskId, newData.nodeId);
			}
		}
		if (taskChangeStateType == TaskChangeStateType.TaskTraceChange)
		{
			LogTaskTraceChangeDiagnosis(taskUIModule, isMain, oldData, newData);
		}
		int num;
		int num2;
		if (oldData != null && oldData.taskId > 0 && oldData.nodeId > 0 && m_taskData.taskId == oldData.taskId)
		{
			num = ((m_taskData.nodeId == oldData.nodeId) ? 1 : 0);
			if (num != 0 && newData != null && newData.taskId > 0 && newData.nodeId > 0 && (newData.taskId != oldData.taskId || newData.nodeId != oldData.nodeId))
			{
				num2 = ((taskChangeStateType == TaskChangeStateType.TaskTraceChange || taskChangeStateType == TaskChangeStateType.TaskNodeChange) ? 1 : 0);
				goto IL_022e;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_022e;
		IL_022e:
		bool flag3 = (byte)num2 != 0;
		bool flag4 = num != 0 && taskChangeStateType == TaskChangeStateType.TaskTargetChange && (oldData?.detailDatas?.Count).GetValueOrDefault() > (newData?.detailDatas?.Count).GetValueOrDefault();
		bool flag5 = (newData != null && newData.isRealTaskTraceStart && taskChangeStateType == TaskChangeStateType.TaskTraceStart) | flag3 | flag4;
		if (ShouldKeepPlayingInitialTaskTraceStart(newData))
		{
			return;
		}
		_ = newData?.isInitialTaskLoad;
		if (newData != null && newData.isInitialTaskLoad && !flag5)
		{
			RefreshInitialLoadDataWithoutAnimation(isMain, newData);
			return;
		}
		if (AzurWorld.TaskMgr.IsTaskNodeTaskBarAnimDisabled(newData?.taskId ?? (-1), newData?.nodeId ?? (-1)) && taskChangeStateType != TaskChangeStateType.None)
		{
			taskChangeStateType = TaskChangeStateType.TaskOnlyRfresh;
		}
		TaskItemUIRefreshData taskItemUIRefreshData = taskUIModule.GetTaskItemUIRefreshData(isMain);
		bool flag6 = taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && newData != null && taskItemUIRefreshData.taskId == newData.taskId && taskItemUIRefreshData.nodeId == newData.nodeId && m_taskData.taskId == newData.taskId && m_taskData.nodeId == newData.nodeId;
		if ((taskChangeStateType == TaskChangeStateType.TaskOnlyRfresh && !flag) & flag6)
		{
			if (m_needsVisibleRefreshAfterHiddenCompletion)
			{
				m_needsVisibleRefreshAfterHiddenCompletion = false;
				RefreshAllSkipDefaultAnim(newData);
				RestoreTaskAnimationVisualAfterHidden();
				NotifyParentTaskAnimationFinished();
			}
			else if (IsTaskItemAnimFinished())
			{
				NotifyParentTaskAnimationFinished();
			}
		}
		else
		{
			if (!s_taskAnimChainNodes.TryGetValue(taskChangeStateType, out var value))
			{
				return;
			}
			if (taskChangeStateType == TaskChangeStateType.TaskTraceStart && newData != null && newData.isRealTaskTraceStart)
			{
				taskUIModule.TryConsumeRealTaskTraceStart(newData.taskId);
			}
			if (m_animChainPlayer == null)
			{
				RefreshAllSkipDefaultAnim(newData);
				CreateDefaultAnimFinishCallback(newData, taskChangeStateType)?.Invoke();
				return;
			}
			if (taskChangeStateType == TaskChangeStateType.TaskNodeChange || taskChangeStateType == TaskChangeStateType.TaskNodeEnd)
			{
				AzurWorld.TaskMgr.GetTaskUIModule().PlayTaskStateAudio(TaskUILogicModule.TaskAudioType.NodeChange);
			}
			PrepareTaskItemAnimStart(isMain, taskChangeStateType, newData);
			if (taskChangeStateType != TaskChangeStateType.TaskTraceChange)
			{
				m_skipNextTaskTraceChangeDetailExit = false;
			}
			if (taskChangeStateType != TaskChangeStateType.TaskNodeChange)
			{
				m_skipNextTaskNodeChangeDetailExit = false;
			}
			ExecuteTaskAnimChainNode(value, oldData, newData, taskChangeStateType);
		}
	}

	private static bool TryResolvePendingTaskTraceStart(TaskUILogicModule module, bool isMain, out TaskItemUIRefreshData newData, out TaskItemUIRefreshData oldData, out bool waitForCompleteData)
	{
		newData = null;
		oldData = module.GetTaskItemUIRefreshData(isMain);
		waitForCompleteData = false;
		List<TaskItemUIRefreshData> list = (isMain ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		if (list == null || (oldData != null && oldData.taskId > 0))
		{
			return false;
		}
		int latestQueuedTaskId = GetLatestQueuedTaskId(list);
		if (latestQueuedTaskId <= 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(i);
			if (taskItemUIRefreshData == null || taskItemUIRefreshData.taskChangeReason != TaskChangeStateType.TaskTraceStart || taskItemUIRefreshData.taskId != latestQueuedTaskId)
			{
				continue;
			}
			for (int j = i; j < list.Count; j++)
			{
				TaskItemUIRefreshData taskItemUIRefreshData2 = list.get_Item(j);
				if (taskItemUIRefreshData2 != null && taskItemUIRefreshData2.taskId == taskItemUIRefreshData.taskId && taskItemUIRefreshData2.nodeId > 0)
				{
					List<CellTaskDetailData> detailDatas = taskItemUIRefreshData2.detailDatas;
					if (detailDatas != null && detailDatas.Count != 0)
					{
						newData = taskItemUIRefreshData2;
						newData.isRealTaskTraceStart |= taskItemUIRefreshData.isRealTaskTraceStart;
						newData.isInitialTaskLoad |= taskItemUIRefreshData.isInitialTaskLoad;
						_ = taskItemUIRefreshData.taskId;
						_ = 106009;
						return true;
					}
				}
			}
			bool num = taskItemUIRefreshData.nodeId < 0 && taskItemUIRefreshData.isEndTask && taskItemUIRefreshData.isInitialTaskLoad && !taskItemUIRefreshData.isRealTaskTraceStart;
			bool flag = IsPresentableLockedMainTask(taskItemUIRefreshData, isMain);
			bool flag2 = !isMain && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId > 0 && !taskItemUIRefreshData.isInitialTaskLoad;
			if (num | flag | flag2)
			{
				taskItemUIRefreshData.UpdateCurrentState();
				newData = taskItemUIRefreshData;
				return true;
			}
			waitForCompleteData = true;
			return false;
		}
		return false;
	}

	private static bool IsPresentableLockedMainTask(TaskItemUIRefreshData data, bool isMain)
	{
		if (isMain && data != null && data.taskId > 0 && data.nodeId < 0 && data.isEndTask && data.isValid)
		{
			List<CellTaskDetailData> detailDatas = data.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0 && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(data.taskId))
			{
				TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(data.taskId);
				if (data2 != null)
				{
					return data2.type == 1;
				}
				return false;
			}
		}
		return false;
	}

	private static int GetLatestQueuedTaskId(List<TaskItemUIRefreshData> taskQueue)
	{
		if (taskQueue == null)
		{
			return -1;
		}
		for (int num = taskQueue.Count - 1; num >= 0; num--)
		{
			if (taskQueue.get_Item(num) != null)
			{
				return taskQueue.get_Item(num).taskId;
			}
		}
		return -1;
	}

	private bool TryApplyLatestTaskDataWithoutAnimation(TaskUILogicModule module, bool isMain)
	{
		List<TaskItemUIRefreshData> list = (isMain ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		if (list == null || list.Count <= 1)
		{
			return false;
		}
		bool flag = false;
		if (!isMain)
		{
			for (int i = 0; i < list.Count; i++)
			{
				TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(i);
				if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskTraceStart && taskItemUIRefreshData.isRealTaskTraceStart)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return false;
		}
		TaskItemUIRefreshData taskItemUIRefreshData2 = list.get_Item(list.Count - 1);
		bool flag2 = IsStartedTaskTraceStart(taskItemUIRefreshData2);
		if (!isMain && !flag2 && taskItemUIRefreshData2 != null && taskItemUIRefreshData2.taskChangeReason == TaskChangeStateType.TaskTraceStart && taskItemUIRefreshData2.isRealTaskTraceStart)
		{
			return false;
		}
		bool num = taskItemUIRefreshData2 != null && taskItemUIRefreshData2.taskId > 0 && taskItemUIRefreshData2.nodeId > 0 && (taskItemUIRefreshData2.detailDatas?.Count ?? 0) > 0;
		bool flag3 = IsPresentableLockedMainTask(taskItemUIRefreshData2, isMain);
		if (!num && !flag3)
		{
			if (!isMain && !m_challengeOccupied && taskItemUIRefreshData2 != null && taskItemUIRefreshData2.taskId <= 0)
			{
				SetTaskEnd();
				m_lastAnimRefreshData = taskItemUIRefreshData2;
				m_needsVisibleRefreshAfterHiddenCompletion = false;
				SaveLastAnimRefreshData();
				ClearCache(taskItemUIRefreshData2);
				isPlaying = false;
				m_currentAnimPlayedFullDetailExit = false;
				m_skipNextTaskTraceChangeDetailExit = false;
				m_skipNextTaskNodeChangeDetailExit = false;
				NotifyParentTaskAnimationFinished();
				return true;
			}
			return false;
		}
		TaskItemUIRefreshData taskItemUIRefreshData3 = module.BuildTaskItemUIRefreshData(taskItemUIRefreshData2.taskId, taskItemUIRefreshData2.isEndTask);
		TaskItemUIRefreshData taskItemUIRefreshData4 = ((taskItemUIRefreshData3 != null && taskItemUIRefreshData3.isValid && taskItemUIRefreshData3.taskId == taskItemUIRefreshData2.taskId && taskItemUIRefreshData3.nodeId == taskItemUIRefreshData2.nodeId && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) > 0) ? taskItemUIRefreshData3 : taskItemUIRefreshData2);
		if (taskItemUIRefreshData2.isExplicitTraceTaskSelection)
		{
			taskItemUIRefreshData2.isExplicitTraceTaskSelection = false;
			if (taskItemUIRefreshData4 != null && taskItemUIRefreshData4 != taskItemUIRefreshData2)
			{
				taskItemUIRefreshData4.isExplicitTraceTaskSelection = false;
			}
		}
		if (flag2)
		{
			taskItemUIRefreshData2.isRealTaskTraceStart = false;
			taskItemUIRefreshData2.isExplicitTraceTaskSelection = false;
			taskItemUIRefreshData4.isRealTaskTraceStart = false;
			taskItemUIRefreshData4.isExplicitTraceTaskSelection = false;
		}
		RefreshAllSkipDefaultAnim(taskItemUIRefreshData4);
		RestoreTaskAnimationVisualAfterHidden();
		m_needsVisibleRefreshAfterHiddenCompletion = false;
		SaveLastAnimRefreshData();
		ClearCache(taskItemUIRefreshData2);
		isPlaying = false;
		m_currentAnimPlayedFullDetailExit = false;
		m_skipNextTaskTraceChangeDetailExit = false;
		m_skipNextTaskNodeChangeDetailExit = false;
		m_startedTaskTraceStartData = null;
		NotifyParentTaskAnimationFinished();
		return true;
	}

	private bool IsStartedTaskTraceStart(TaskItemUIRefreshData data)
	{
		if (m_startedTaskTraceStartData != null && data != null && data.taskId == m_startedTaskTraceStartData.taskId)
		{
			return data.nodeId == m_startedTaskTraceStartData.nodeId;
		}
		return false;
	}

	private bool TrySettleStartedTaskTraceStart(TaskUILogicModule module, bool isMain)
	{
		if (m_startedTaskTraceStartData == null)
		{
			return false;
		}
		List<TaskItemUIRefreshData> list = (isMain ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		if (list == null || !list.Contains(m_startedTaskTraceStartData))
		{
			return false;
		}
		_ = list.Count;
		m_startedTaskTraceStartData.isRealTaskTraceStart = false;
		m_startedTaskTraceStartData.isExplicitTraceTaskSelection = false;
		m_lastAnimRefreshData = m_startedTaskTraceStartData;
		SaveLastAnimRefreshData();
		ClearCache(m_startedTaskTraceStartData);
		_ = m_startedTaskTraceStartData.taskId;
		_ = 106009;
		m_startedTaskTraceStartData = null;
		return true;
	}

	private static string GetAnimationClipNames(TaskChangeStateType stateType, TaskItemUIRefreshData newData = null)
	{
		switch (stateType)
		{
		case TaskChangeStateType.TaskTraceStart:
			return "【新的追踪任务进来】 anim_tasknode_new_refresh --> anim_taskitem_update_out --> 完成";
		case TaskChangeStateType.TaskTraceEnd:
			return "【追踪任务结束】 anim_taskitem_detail_complete --> 完成";
		case TaskChangeStateType.TaskTraceChange:
			return "【追踪任务改变了】 anim_taskitem_detail_complete --> anim_task_total_complete --> anim_tasknode_new_refresh --> anim_taskitem_update_out --> 完成";
		case TaskChangeStateType.TaskNodeStart:
			return "【节点开始】 anim_taskitem_detail_new_in --> anim_taskitem_update_out --> 完成";
		case TaskChangeStateType.TaskNodeEnd:
			return "【节点结束】 anim_taskitem_detail_complete --> 完成";
		case TaskChangeStateType.TaskNodeChange:
			return "【节点变化】 anim_taskitem_detail_complete --> anim_tasknode_new_refresh --> anim_taskitem_update_out --> 完成";
		case TaskChangeStateType.TaskTargetChange:
			if (newData != null && newData.playTaskUpdateAnim)
			{
				return "【目标完成】 anim_taskitem_detail_complete --> 完成";
			}
			return "【目标变化】 anim_taskitem_detail_complete --> anim_taskitem_update_out --> 完成";
		case TaskChangeStateType.TaskOnlyRfresh:
			return "仅刷新数据，无动画、无延迟";
		case TaskChangeStateType.TaskDefaultPlay:
			return "【播放默认任务动效】 anim_taskitem_new_in --> 完成";
		default:
			return "<none>";
		}
	}

	private void LogTaskTraceStartDiagnosis(TaskUILogicModule module, bool isMain, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, bool resolvedByPendingTaskTraceStart)
	{
		if (newData == null || newData.taskId != 106009)
		{
			return;
		}
		List<TaskItemUIRefreshData> list = (isMain ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i);
			}
		}
	}

	private void LogTaskTraceChangeDiagnosis(TaskUILogicModule module, bool isMain, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData)
	{
		List<TaskItemUIRefreshData> list = (isMain ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		if (list != null && list.Count > 0)
		{
			list.get_Item(0);
		}
		if (list != null && list.Count > 0)
		{
			list.get_Item(list.Count - 1);
		}
		module.GetTaskItemUIRefreshData(isMain);
	}

	private void LogTaskTraceChangeInterruptDiagnosis(bool interruptedWhileHidden)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> list = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		if (list != null && list.Count > 0)
		{
			list.get_Item(0);
		}
		if (list != null && list.Count > 0)
		{
			list.get_Item(list.Count - 1);
		}
		taskUIModule.GetTaskItemUIRefreshData(m_isMainTask);
	}

	private TaskItemUIRefreshData GetPendingRealTaskTraceStartData(TaskUILogicModule module, bool isMain)
	{
		if ((module == null) | isMain)
		{
			return null;
		}
		List<TaskItemUIRefreshData> activeSubTaskQueue = module.GetActiveSubTaskQueue();
		for (int i = 0; i < activeSubTaskQueue.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = activeSubTaskQueue.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskTraceStart && taskItemUIRefreshData.isRealTaskTraceStart)
			{
				return taskItemUIRefreshData;
			}
		}
		return null;
	}

	private void LogTaskTraceStartVisibilityDiagnosis(string stage, int taskId, int nodeId)
	{
	}

	private void LogTaskTraceStartClipDiagnosis(string stage, string clipName)
	{
		AnimationState animationState = ((m_animation != null && !string.IsNullOrEmpty(clipName)) ? m_animation.get_Item(clipName) : null);
		if (animationState?.clip != null)
		{
			_ = animationState.clip.name;
		}
		if (m_txtTasktip.bindData.obj is Component component)
		{
			_ = component.gameObject.activeSelf;
			_ = component.gameObject.activeInHierarchy;
		}
	}

	private void ExecuteTaskAnimChainNode(ITaskAnimChainNode node, TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData, TaskChangeStateType stateType)
	{
		if (stateType == TaskChangeStateType.TaskTraceStart && newData != null)
		{
			LogTaskTraceStartVisibilityDiagnosis("Execute", newData.taskId, newData.nodeId);
			LogTaskTraceStartClipDiagnosis("Execute", "anim_tasknode_new_refresh");
		}
		node.Execute(this, oldData, newData, CreateDefaultAnimFinishCallback(newData, stateType));
	}

	public bool IsPlaying()
	{
		return isPlaying;
	}

	private bool ShouldKeepPlayingInitialTaskTraceStart(TaskItemUIRefreshData newData)
	{
		if (!isPlaying || m_currentTaskAnimStateType != TaskChangeStateType.TaskTraceStart || newData == null || !newData.isValid || newData.taskId != m_taskData.taskId || newData.nodeId != m_taskData.nodeId)
		{
			return false;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		return (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue())?.Contains(newData) ?? false;
	}

	private void OnAnimChainInterrupted()
	{
		bool flag = m_animChainPlayer != null && (!m_animChainPlayer.isActiveAndEnabled || !m_animChainPlayer.gameObject.activeInHierarchy);
		if (m_currentTaskAnimStateType == TaskChangeStateType.TaskTraceChange)
		{
			LogTaskTraceChangeInterruptDiagnosis(flag);
		}
		if (flag)
		{
			m_needsVisibleRefreshAfterHiddenCompletion = true;
			if (DoesTaskAnimationUseNodeRefresh(m_currentTaskAnimStateType))
			{
				m_needsTaskNodeStablePoseRestore = true;
			}
		}
		else
		{
			if (DoesTaskAnimationUseNodeRefresh(m_currentTaskAnimStateType))
			{
				RestoreTaskAnimationVisualAfterHidden();
			}
			isPlaying = false;
		}
	}

	public TaskItemUIRefreshData GetLatestTaskRefreshData(bool isMain)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> list = null;
		list = ((!isMain) ? taskUIModule.GetActiveSubTaskQueue() : taskUIModule.GetActiveMainTaskQueue());
		if (list.Count <= 0)
		{
			return null;
		}
		List<TaskItemUIRefreshData> list2 = list;
		return list2.get_Item(list2.Count - 1);
	}

	public void StopTaskItemAnim()
	{
		m_animChainPlayer?.StopPlay();
		isPlaying = false;
	}

	public void SetTaskAnimationSuppressedForPageHide(bool suppressed)
	{
		m_taskAnimationSuppressedForPageHide = suppressed;
		if (suppressed && !(m_animChainPlayer == null) && m_animChainPlayer.IsPlaying())
		{
			m_animChainPlayer.StopPlay();
			m_needsVisibleRefreshAfterHiddenCompletion = true;
			if (DoesTaskAnimationUseNodeRefresh(m_currentTaskAnimStateType))
			{
				m_needsTaskNodeStablePoseRestore = true;
			}
		}
	}

	public void RefreshInitialPresentationWithoutAnimation(TaskItemUIRefreshData refreshData)
	{
		if (refreshData != null)
		{
			StopTaskItemAnim();
			RestoreTaskAnimationVisualAfterHidden();
			if (refreshData.taskId > 0)
			{
				refreshData.UpdateCurrentState();
			}
			RefreshAllSkipDefaultAnim(refreshData);
			SaveLastAnimRefreshData();
			TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
			List<TaskItemUIRefreshData> list = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
			list.Clear();
			list.Add(refreshData);
			m_currentAnimPlayedFullDetailExit = false;
			m_skipNextTaskTraceChangeDetailExit = false;
			m_skipNextTaskNodeChangeDetailExit = false;
			NotifyParentTaskAnimationFinished();
		}
	}

	public void PrepareTaskTraceStartPresentation(TaskItemUIRefreshData refreshData)
	{
		if (refreshData != null && refreshData.isValid && refreshData.taskId > 0 && refreshData.nodeId > 0)
		{
			List<CellTaskDetailData> detailDatas = refreshData.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				refreshData.UpdateCurrentState();
				RefreshAllSkipDefaultAnim(refreshData);
			}
		}
	}

	public void PlayInitialPlayerTaskTraceStart(TaskItemUIRefreshData refreshData)
	{
		if (refreshData == null || !refreshData.isValid || refreshData.taskId != 106001 || refreshData.nodeId != 5)
		{
			return;
		}
		ConfigureTaskAnimationChainPlayer();
		StopTaskItemAnim();
		RestoreTaskAnimationVisualAfterHidden();
		if (refreshData.UpdateCurrentState())
		{
			List<TaskItemUIRefreshData> activeMainTaskQueue = AzurWorld.TaskMgr.GetTaskUIModule().GetActiveMainTaskQueue();
			activeMainTaskQueue.Clear();
			activeMainTaskQueue.Add(refreshData);
			if (!s_taskAnimChainNodes.TryGetValue(TaskChangeStateType.TaskTraceStart, out var value))
			{
				RefreshAllSkipDefaultAnim(refreshData);
				CreateDefaultAnimFinishCallback(refreshData, TaskChangeStateType.TaskTraceStart)?.Invoke();
			}
			else
			{
				PrepareTaskItemStartPresentationForAnimation();
				ExecuteTaskAnimChainNode(value, null, refreshData, TaskChangeStateType.TaskTraceStart);
			}
		}
	}

	private void PrepareTaskItemStartPresentationForAnimation()
	{
		m_skipNextTaskTraceChangeDetailExit = false;
		m_skipNextTaskNodeChangeDetailExit = false;
		SetSelfActive(isActive: true);
		PrepareTaskItemAnimStart(m_isMainTask, TaskChangeStateType.TaskTraceStart, null);
	}

	private void PrepareTaskItemAnimStart(bool isMain, TaskChangeStateType stateType, TaskItemUIRefreshData newData)
	{
		bool num = m_animChainPlayer != null && m_animChainPlayer.IsPlaying();
		m_animChainPlayer?.StopPlay();
		if (num && DoesTaskAnimationUseNodeRefresh(m_currentTaskAnimStateType))
		{
			m_needsTaskNodeStablePoseRestore = true;
		}
		isPlaying = true;
		m_currentTaskAnimStateType = stateType;
		m_currentAnimPlayedFullDetailExit = false;
		m_startedTaskTraceStartData = null;
	}

	public bool IsTaskItemAnimFinished()
	{
		if (!(m_animChainPlayer == null))
		{
			return !m_animChainPlayer.IsPlaying();
		}
		return true;
	}

	private void PlayDefaultAnim(bool isMain)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		TaskItemUIRefreshData taskItemUIRefreshData = ((!isMain) ? taskUIModule.GetFirstSubTaskData() : taskUIModule.GetFirstMainTaskData());
		if (taskItemUIRefreshData == null)
		{
			return;
		}
		bool flag = taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskTraceStart && (taskItemUIRefreshData.isRealTaskTraceStart || (!taskItemUIRefreshData.isInitialTaskLoad && !taskItemUIRefreshData.isExplicitTraceTaskSelection));
		if (taskItemUIRefreshData.isInitialTaskLoad && !flag)
		{
			RefreshInitialLoadDataWithoutAnimation(isMain, taskItemUIRefreshData);
			return;
		}
		TaskChangeStateType taskChangeStateType = (flag ? TaskChangeStateType.TaskTraceStart : TaskChangeStateType.TaskDefaultPlay);
		if (s_taskAnimChainNodes.TryGetValue(taskChangeStateType, out var value))
		{
			if (m_animChainPlayer == null)
			{
				RefreshAllSkipDefaultAnim(taskItemUIRefreshData);
				NotifyParentTaskAnimationFinished();
			}
			else
			{
				PrepareTaskItemAnimStart(isMain, taskChangeStateType, taskItemUIRefreshData);
				ExecuteTaskAnimChainNode(value, null, taskItemUIRefreshData, taskChangeStateType);
			}
		}
	}

	private bool RefreshInitialLoadDataWithoutAnimation(bool isMain, TaskItemUIRefreshData resolvedData)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> list = (isMain ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		TaskItemUIRefreshData taskItemUIRefreshData = null;
		int num = resolvedData?.taskId ?? (-1);
		if (list != null)
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				TaskItemUIRefreshData taskItemUIRefreshData2 = list.get_Item(num2);
				if (taskItemUIRefreshData2 != null && taskItemUIRefreshData2.isInitialTaskLoad && taskItemUIRefreshData2.taskId == num)
				{
					taskItemUIRefreshData = taskItemUIRefreshData2;
					break;
				}
			}
		}
		if (taskItemUIRefreshData == null)
		{
			return false;
		}
		bool flag = taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId < 0 && taskItemUIRefreshData.isEndTask && taskItemUIRefreshData.isInitialTaskLoad && !taskItemUIRefreshData.isRealTaskTraceStart;
		if (taskItemUIRefreshData.taskId > 0 && !flag)
		{
			if (taskItemUIRefreshData.nodeId > 0)
			{
				List<CellTaskDetailData> detailDatas = taskItemUIRefreshData.detailDatas;
				if (detailDatas != null && detailDatas.Count != 0)
				{
					goto IL_0197;
				}
			}
			if (resolvedData == null || resolvedData.taskId != taskItemUIRefreshData.taskId || resolvedData.nodeId != taskItemUIRefreshData.nodeId || resolvedData.nodeId <= 0 || (resolvedData.detailDatas?.Count ?? 0) <= 0)
			{
				return false;
			}
			int num3 = list.IndexOf(resolvedData);
			for (int num4 = list.Count - 1; num4 > num3; num4--)
			{
				TaskItemUIRefreshData taskItemUIRefreshData3 = list.get_Item(num4);
				if (taskItemUIRefreshData3 != null && taskItemUIRefreshData3.isInitialTaskLoad && taskItemUIRefreshData3.taskId == resolvedData.taskId && taskItemUIRefreshData3.nodeId == resolvedData.nodeId && taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskTargetChange)
				{
					List<CellTaskDetailData> detailDatas2 = taskItemUIRefreshData3.detailDatas;
					if (detailDatas2 == null || detailDatas2.Count == 0)
					{
						list.RemoveAt(num4);
					}
				}
			}
			taskItemUIRefreshData = resolvedData;
		}
		goto IL_0197;
		IL_0197:
		StopTaskItemAnim();
		RestoreTaskAnimationVisualAfterHidden();
		if (taskItemUIRefreshData.taskId > 0)
		{
			TaskItemUIRefreshData taskItemUIRefreshData4 = new TaskItemUIRefreshData
			{
				taskId = taskItemUIRefreshData.taskId,
				nodeId = taskItemUIRefreshData.nodeId,
				isEndTask = taskItemUIRefreshData.isEndTask
			};
			if (taskItemUIRefreshData4.UpdateCurrentState() && (taskItemUIRefreshData.nodeId <= 0 || taskItemUIRefreshData.isEndTask || taskItemUIRefreshData4.taskId != taskItemUIRefreshData.taskId || taskItemUIRefreshData4.nodeId != taskItemUIRefreshData.nodeId || (taskItemUIRefreshData.detailDatas?.Count ?? 0) <= 0 || (taskItemUIRefreshData4.detailDatas?.Count ?? 0) != 0))
			{
				taskItemUIRefreshData.UpdateCurrentState();
			}
		}
		RefreshAllSkipDefaultAnim(taskItemUIRefreshData);
		SaveLastAnimRefreshData();
		if (ClearCache(taskItemUIRefreshData) > 1)
		{
			PlayAnimState(isMain);
		}
		else
		{
			NotifyParentTaskAnimationFinished();
		}
		return true;
	}

	private Action CreateDefaultAnimFinishCallback(TaskItemUIRefreshData newData, TaskChangeStateType completedStateType)
	{
		return () =>
		{
			TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
			_ = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue())?.Count;
			if (m_animChainPlayer != null && (!m_animChainPlayer.isActiveAndEnabled || !m_animChainPlayer.gameObject.activeInHierarchy))
			{
				m_needsVisibleRefreshAfterHiddenCompletion = true;
			}
			SaveLastAnimRefreshData();
			int num = ClearCache(newData);
			TaskItemUIRefreshData taskItemUIRefreshData = newData;
			if (taskItemUIRefreshData != null)
			{
				_ = taskItemUIRefreshData.taskId == 106009;
			}
			else
				_ = 0;
			bool currentAnimPlayedFullDetailExit = m_currentAnimPlayedFullDetailExit;
			if (completedStateType == TaskChangeStateType.TaskTraceStart || completedStateType == TaskChangeStateType.TaskOnlyRfresh)
			{
				newData.isRealTaskTraceStart = false;
				newData.isExplicitTraceTaskSelection = false;
				m_startedTaskTraceStartData = null;
			}
			m_currentAnimPlayedFullDetailExit = false;
			StopTaskItemAnim();
			PreparePendingTaskTraceChange(completedStateType, currentAnimPlayedFullDetailExit, newData, taskUIModule, num);
			PreparePendingTaskNodeChange(completedStateType, currentAnimPlayedFullDetailExit, newData, taskUIModule, num);
			if (completedStateType != TaskChangeStateType.TaskTraceStart || num <= 1 || !TryCoalesceTaskTraceStartUpdates(newData, taskUIModule))
			{
				if (num > 1)
				{
					PlayAnimState(m_isMainTask);
				}
				else
				{
					NotifyParentTaskAnimationFinished();
				}
			}
		};
	}

	private void PreparePendingTaskTraceChange(TaskChangeStateType completedStateType, bool completedAnimPlayedFullDetailExit, TaskItemUIRefreshData completedData, TaskUILogicModule module, int restCache)
	{
		m_skipNextTaskTraceChangeDetailExit = false;
		if (restCache > 1 && completedData != null && completedData.taskId > 0 && completedAnimPlayedFullDetailExit)
		{
			List<TaskItemUIRefreshData> list = (m_isMainTask ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
			TaskItemUIRefreshData taskItemUIRefreshData = ((list != null && list.Count > 1) ? list.get_Item(list.Count - 1) : null);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.taskId != completedData.taskId)
			{
				m_skipNextTaskTraceChangeDetailExit = true;
			}
		}
	}

	private void PreparePendingTaskNodeChange(TaskChangeStateType completedStateType, bool completedAnimPlayedFullDetailExit, TaskItemUIRefreshData completedData, TaskUILogicModule module, int restCache)
	{
		m_skipNextTaskNodeChangeDetailExit = ((completedStateType == TaskChangeStateType.TaskTargetChange) & completedAnimPlayedFullDetailExit) && completedData != null && completedData.taskId > 0 && completedData.nodeId > 0;
		if (m_skipNextTaskNodeChangeDetailExit)
		{
			List<TaskItemUIRefreshData> list = (m_isMainTask ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
			if (list != null && list.Count > 1)
			{
				list.get_Item(list.Count - 1);
			}
		}
	}

	private bool TryCoalesceTaskTraceStartUpdates(TaskItemUIRefreshData completedData, TaskUILogicModule module)
	{
		if (completedData == null || completedData.taskChangeReason != TaskChangeStateType.TaskTraceStart)
		{
			return false;
		}
		List<TaskItemUIRefreshData> list = (m_isMainTask ? module.GetActiveMainTaskQueue() : module.GetActiveSubTaskQueue());
		TaskItemUIRefreshData taskItemUIRefreshData = ((list != null && list.Count > 1) ? list.get_Item(list.Count - 1) : null);
		if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.taskId == completedData.taskId && taskItemUIRefreshData.nodeId == completedData.nodeId && taskItemUIRefreshData.nodeId > 0)
		{
			List<CellTaskDetailData> detailDatas = taskItemUIRefreshData.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				taskItemUIRefreshData.UpdateCurrentState();
				RefreshAllSkipDefaultAnim(taskItemUIRefreshData);
				SaveLastAnimRefreshData();
				ClearCache(taskItemUIRefreshData);
				NotifyParentTaskAnimationFinished();
				return true;
			}
		}
		return false;
	}

	private void NotifyParentTaskAnimationFinished()
	{
		TryConsumePendingDirectRefresh();
		if (parent is ITaskHudModule taskHudModule)
		{
			taskHudModule.OnTaskItemAnimationFinished();
		}
	}

	private void SaveLastAnimRefreshData()
	{
		AzurWorld.TaskMgr.GetTaskUIModule().SaveTaskItemUIRefreshData(m_lastAnimRefreshData, m_isMainTask);
	}

	private void RefreshAllSkipDefaultAnim(TaskItemUIRefreshData refreshData)
	{
		int valueOrDefault = (refreshData?.detailDatas?.Count).GetValueOrDefault();
		if (refreshData == null || refreshData.taskId <= 0 || refreshData.taskId != m_taskData.taskId || refreshData.nodeId != m_taskData.nodeId || valueOrDefault != 0 || m_detailDatas.Count <= 0)
		{
			m_lastAnimRefreshData = refreshData;
			m_skipRefreshAnimState = true;
			RefreshAll(refreshData);
			m_skipRefreshAnimState = false;
		}
	}

	private bool IsAnimDetailSnapshotSuperseded(TaskItemUIRefreshData refreshData)
	{
		if (refreshData == null || refreshData.taskId <= 0)
		{
			return false;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule == null)
		{
			return false;
		}
		List<TaskItemUIRefreshData> list = (m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		if (list == null)
		{
			return false;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(num);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0)
			{
				bool num2 = taskItemUIRefreshData.taskId != refreshData.taskId || taskItemUIRefreshData.nodeId != refreshData.nodeId;
				bool flag = taskItemUIRefreshData.isValid && ((taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0 || (taskItemUIRefreshData.nodeId < 0 && taskItemUIRefreshData.isEndTask));
				return num2 & flag;
			}
		}
		return false;
	}

	private void HideSupersededAnimDetails()
	{
		m_taskDetailList.Count = 0;
		m_detailCellDic.Clear();
	}

	private List<(Animation animation, string animName)> BuildDetailAnimList(string animName)
	{
		List<(Animation, string)> list = new List<(Animation, string)>();
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			Animation animationComponent = value.GetAnimationComponent();
			if (animationComponent != null)
			{
				list.Add((animationComponent, animName));
			}
		}
		return list;
	}

	private static List<(Animation animation, string animName)> BuildSingleAnimList(Animation animation, string animName)
	{
		return new List<(Animation, string)> { (animation, animName) };
	}

	private void PlayDetailAnimList(AnimPlayList root)
	{
		if (root?.anim2Name != null)
		{
			for (int i = 0; i < root.anim2Name.Count; i++)
			{
				(Animation, string) tuple = root.anim2Name.get_Item(i);
				if (tuple.Item1 != null)
				{
					tuple.Item1.get_Item(tuple.Item2);
				}
				if (tuple.Item1 != null && !string.IsNullOrEmpty(tuple.Item2))
				{
					tuple.Item1.IsPlaying(tuple.Item2);
				}
				else
					_ = 0;
				SampleAnimationFirstFrame(tuple.Item1, tuple.Item2);
			}
		}
		m_animChainPlayer.PlayAnimList(root);
	}

	private static void SampleAnimationFirstFrame(Animation animation, string animName)
	{
		if (!(animation == null) && !string.IsNullOrEmpty(animName))
		{
			AnimationState animationState = animation.get_Item(animName);
			if (!(animationState == null))
			{
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.normalizedTime = 0f;
				animation.Sample();
				animationState.enabled = false;
			}
		}
	}

	private bool SampleAnimationLastFrame(Animation animation, string animName)
	{
		if (animation == null || string.IsNullOrEmpty(animName))
		{
			return false;
		}
		AnimationState animationState = animation.get_Item(animName);
		if (animationState == null)
		{
			return false;
		}
		animation.IsPlaying(animName);
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.normalizedTime = 1f;
		animation.Sample();
		animationState.enabled = false;
		return true;
	}

	private static bool DoesTaskAnimationUseNodeRefresh(TaskChangeStateType stateType)
	{
		if (stateType != TaskChangeStateType.TaskTraceStart && stateType != TaskChangeStateType.TaskTraceChange && stateType != TaskChangeStateType.TaskNodeChange)
		{
			return stateType == TaskChangeStateType.TaskTargetChange;
		}
		return true;
	}

	private void TryRestorePendingTaskNodeStablePose(bool force = false)
	{
		if (!force && !m_needsTaskNodeStablePoseRestore)
		{
			return;
		}
		int num;
		int num2;
		if (m_animation != null && m_animation.isActiveAndEnabled)
		{
			num = (m_animation.gameObject.activeInHierarchy ? 1 : 0);
			if (num != 0)
			{
				num2 = (SampleAnimationLastFrame(m_animation, "anim_task_total_complete") ? 1 : 0);
				goto IL_0051;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0051;
		IL_0051:
		bool flag = (byte)num2 != 0;
		bool flag2 = num != 0 && SampleAnimationLastFrame(m_animation, "anim_tasknode_new_refresh");
		if (num != 0)
		{
			SampleAnimationLastFrame(m_animation, "anim_taskitem_update_out");
		}
		bool num3 = flag | flag2;
		HideTaskUpdateTipVisual();
		RefreshAnimationAlpha();
		if (num3)
		{
			m_needsTaskNodeStablePoseRestore = false;
		}
		if (m_alphaTextDetailsBox != null)
		{
			m_alphaTextDetailsBox.alpha = 1f;
		}
	}

	private List<(Animation animation, string animName)> BuildDetailAnimListByIndices(IEnumerable<int> indices, string animName)
	{
		HashSet<int> hashSet = ((indices is HashSet<int> hashSet2) ? hashSet2 : new HashSet<int>(indices));
		List<(Animation, string)> list = new List<(Animation, string)>();
		foreach (CellTaskDetail value in m_detailCellDic.Values)
		{
			if (hashSet.Contains(value.GetIndex()))
			{
				Animation animationComponent = value.GetAnimationComponent();
				if (animationComponent != null)
				{
					list.Add((animationComponent, animName));
				}
			}
		}
		return list;
	}

	private static List<int> GetRemovedDetailIndices(TaskItemUIRefreshData oldData, TaskItemUIRefreshData newData)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (newData?.detailDatas != null)
		{
			for (int i = 0; i < newData.detailDatas.Count; i++)
			{
				hashSet.Add(newData.detailDatas.get_Item(i).index);
			}
		}
		List<int> list = new List<int>();
		if (oldData?.detailDatas != null)
		{
			for (int j = 0; j < oldData.detailDatas.Count; j++)
			{
				int index = oldData.detailDatas.get_Item(j).index;
				if (!hashSet.Contains(index))
				{
					list.Add(index);
				}
			}
		}
		return list;
	}

	private static bool TryGetPendingNodeChange(CellTaskItem item, TaskItemUIRefreshData oldData, out TaskItemUIRefreshData pendingData)
	{
		pendingData = null;
		if (item == null || oldData == null || oldData.taskId <= 0 || oldData.nodeId <= 0)
		{
			return false;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule == null)
		{
			return false;
		}
		List<TaskItemUIRefreshData> list = (item.m_isMainTask ? taskUIModule.GetActiveMainTaskQueue() : taskUIModule.GetActiveSubTaskQueue());
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId == oldData.taskId && taskItemUIRefreshData.nodeId > 0 && taskItemUIRefreshData.nodeId != oldData.nodeId && taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskNodeChange)
			{
				pendingData = taskItemUIRefreshData;
				return true;
			}
		}
		return false;
	}
}

#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.common;

namespace CSnap.Client;

public class ActivityManyDaysTaskWindowController : AWindowController
{
	private enum LanguageID
	{
		Day = 8365
	}

	private enum UIState
	{
		Lock = -1,
		AtsDoing,
		AtsComplete,
		AtsReceive
	}

	private MonoActivityManyDaysTaskWindowController monoData;

	private ModelTask _modelTask;

	private ModelActivity _modelActivity;

	private ManyDaysTaskAccumItem _manyDaysTaskAccumItem;

	private int _actId;

	private ActivityTable _actUIInfo;

	private int _curTaskGroupId;

	private int _fixedTaskId;

	private List<int> _taskGroup = new List<int>();

	private List<int> _taskList = new List<int>();

	private List<ActivityDaysTaskTabItemCell> _taskGroupItem = new List<ActivityDaysTaskTabItemCell>();

	private uint _timerId;

	private int _curTab = -1;

	private UIState _uiState;

	private List<string> _carouselList = new List<string>();

	private int _carouselIndex;

	private const int AutoPageTime = 5;

	private bool _isCarouselDarg;

	private int _timeCarouselCount;

	public float _swipeThreshold = 50f;

	private Vector2 _startPosition;

	protected override void OnOpen()
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_manyDaysTaskAccumItem == null)
		{
			_manyDaysTaskAccumItem = monoData.transManyDaysTaskAccumItem.GetComponent<ManyDaysTaskAccumItem>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_curTab = activityParamData.param;
			_actUIInfo = _modelActivity.GetActTableInfo(_actId);
			_modelActivity.Req_LookActivityRedPoint(activityParamData.actId);
		}
		if (_actUIInfo != null)
		{
			Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
			Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
			Signals.Get<UpdateActDaysTaskSkipSignal>().AddListener(OnUpdateActDaysTaskSkipSignal);
			Signals.Get<MatchRoomWindowSignal>().AddListener(OnMatchRoom);
			UIButton btnRewardShow = monoData.btnRewardShow;
			btnRewardShow.onPointerDown = (Action<PointerEventData>)Delegate.Combine(btnRewardShow.onPointerDown, new Action<PointerEventData>(onBtnRewardShowPointerDown));
			UIButton btnRewardShow2 = monoData.btnRewardShow;
			btnRewardShow2.onPointerUp = (Action<PointerEventData>)Delegate.Combine(btnRewardShow2.onPointerUp, new Action<PointerEventData>(onBtnRewardShowPointerUp));
			RefreshTitle();
			RefreshTaskGroup();
			RefreshAccumItem();
			RefreshRewardShow();
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
			OnRefreshTime();
		}
	}

	protected override void OnClose()
	{
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<UpdateActDaysTaskSkipSignal>().RemoveListener(OnUpdateActDaysTaskSkipSignal);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnMatchRoom);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		UIButton btnRewardShow = monoData.btnRewardShow;
		btnRewardShow.onPointerDown = (Action<PointerEventData>)Delegate.Remove(btnRewardShow.onPointerDown, new Action<PointerEventData>(onBtnRewardShowPointerDown));
		UIButton btnRewardShow2 = monoData.btnRewardShow;
		btnRewardShow2.onPointerUp = (Action<PointerEventData>)Delegate.Remove(btnRewardShow2.onPointerUp, new Action<PointerEventData>(onBtnRewardShowPointerUp));
		ClearTaskGroup();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void OnRefreshTime()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
		OnRefreshLock();
	}

	private void OnRefreshLock()
	{
		if (_uiState == UIState.Lock)
		{
			PbConfigManager.GetTables().TbActivityTaskGroup.Get(_curTaskGroupId);
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long taskGroupOpenTime = GetTaskGroupOpenTime(_curTaskGroupId);
			long num = 0L;
			if (taskGroupOpenTime > serverTimeStampMs)
			{
				num = taskGroupOpenTime - serverTimeStampMs;
			}
			string text = UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num));
			monoData.txtLockTime.SetText(text);
		}
	}

	private void OnMatchRoom()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController");
	}

	private void RefreshTitle()
	{
		monoData.txtTitle.SetTBText(_actUIInfo.TitleId);
		monoData.ComTitleBar.SetTitle(_actUIInfo.TitleId);
	}

	private void RefreshTaskGroup()
	{
		ClearTaskGroup();
		int num = -1;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).OpenType == 1)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(i));
			}
		}
		if (_curTab >= 0)
		{
			num = _curTab;
			_curTab = -1;
		}
		if (num == -1)
		{
			for (int j = 0; j < _taskGroup.Count; j++)
			{
				int num2 = _taskGroup.get_Item(j);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num2);
				if (_modelTask.GetTaskGroupRedDot(num2) > 0)
				{
					num = j;
					break;
				}
			}
		}
		if (num == -1)
		{
			for (int k = 0; k < _taskGroup.Count; k++)
			{
				int num3 = _taskGroup.get_Item(k);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num3);
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				long taskGroupOpenTime = GetTaskGroupOpenTime(num3);
				if (serverTimeStampMs < taskGroupOpenTime)
				{
					break;
				}
				List<int> taskListByTaskGroupId = _modelTask.GetTaskListByTaskGroupId(num3);
				bool flag = true;
				for (int l = 0; l < taskListByTaskGroupId.Count; l++)
				{
					if (_modelTask.TryGetTaskInfo(taskListByTaskGroupId.get_Item(l), out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
					{
						flag = false;
						break;
					}
				}
				num = k;
				if (!flag)
				{
					break;
				}
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		for (int m = 0; m < _taskGroup.Count; m++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(_taskGroup.get_Item(m));
			GameObject gameObject = monoData.listTaskGroup.AddListItem();
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.Day), out var value);
			_taskGroupItem.Add(gameObject.GetComponent<ActivityDaysTaskTabItemCell>().InitCell(_taskGroup, m).SetName(string.Format(value, activityTaskGroup.Params.get_Item(0))));
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().Dispatch(num);
	}

	private void ClearTaskGroup()
	{
		_taskGroup.Clear();
		for (int i = 0; i < _taskGroupItem.Count; i++)
		{
			_taskGroupItem.get_Item(i).DisposeCell();
		}
		_taskGroupItem.Clear();
		monoData.listTaskGroup.Clear();
	}

	private void SetTaskGroupId(int groupId)
	{
		_curTaskGroupId = groupId;
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroupId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _curTaskGroupId);
			return;
		}
		_fixedTaskId = _taskList.get_Item(0);
		_taskList.RemoveAt(0);
		RefreshTask();
	}

	private void RefreshTask()
	{
		RefreshFixedTask();
		RefreshTaskList();
	}

	private void RefreshFixedTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_fixedTaskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _fixedTaskId);
			return;
		}
		if (!_modelTask.TryGetTaskInfo(_fixedTaskId, out var taskinfo))
		{
			_uiState = UIState.Lock;
		}
		else
		{
			_uiState = (UIState)taskinfo.state;
		}
		UIUtils.SetActive(monoData.btnTaskHint.gameObject, taskUIInfo.table.Taskexplain > 0);
		monoData.txtFixedTaskDes.SetText(taskUIInfo.content);
		ComItem component = monoData.transFixedComItem.GetComponent<ComItem>();
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			if (PbConfigManager.GetTables().TbItemsBase.Get(reward.Key).Type != 114)
			{
				component.ShowItemView(reward.Key, reward.Value, hideName: true);
			}
		}
		int num = taskUIInfo.targets.get_Item(0);
		int num2 = ((_uiState != UIState.Lock) ? taskinfo.progress : 0);
		monoData.txtFixedTaskProgress.SetText($"{num2}/{num}");
		monoData.imgTaskBar2.fillAmount = (float)num2 / (float)num;
		UIUtils.SetActive(monoData.goNotReach, _uiState == UIState.AtsDoing || _uiState == UIState.Lock);
		UIUtils.SetActive(monoData.btnReceive.gameObject, _uiState == UIState.AtsComplete);
		UIUtils.SetActive(monoData.goReceived, _uiState == UIState.AtsReceive);
		UIUtils.SetActive(monoData.goLock, _uiState == UIState.Lock);
		switch (_uiState)
		{
		case UIState.AtsReceive:
			component.SetState(ComItem.ItemState.Received);
			break;
		default:
			component.SetState(ComItem.ItemState.Normal);
			break;
		case UIState.Lock:
		case UIState.AtsDoing:
		case UIState.AtsComplete:
			break;
		}
		OnRefreshLock();
	}

	private void RefreshTaskList()
	{
		monoData.scrollTaskList.Clear();
		_taskList.Sort(_modelTask.NormalTaskSort);
		monoData.scrollTaskList.UpdateScrollView(_taskList);
		monoData.scrollTaskList.ScrollToBegin();
	}

	private void RefreshAccumItem()
	{
		_manyDaysTaskAccumItem.RefreshItem(_actId);
	}

	private void RefreshRewardShow()
	{
	}

	private void GetRewardShow(out int itemId, out int itemCount)
	{
		itemId = 0;
		itemCount = 0;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		List<int> list = null;
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).OpenType == 2)
			{
				list = _modelTask.GetTaskListByTaskGroupId(taskGroupListByActId.get_Item(i));
				break;
			}
		}
		if (list == null)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			int taskId = list.get_Item(j);
			if (_modelTask.TryGetTaskTBInfo(taskId, out var taskUIInfo) && taskUIInfo.MRewardShow.Length != 0)
			{
				itemId = taskUIInfo.MRewardShow[0][0];
				itemCount = taskUIInfo.MRewardShow[0][1];
			}
		}
	}

	private void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		SetTaskGroupId(_taskGroup.get_Item(index));
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (_fixedTaskId == taskId)
		{
			RefreshFixedTask();
			return;
		}
		for (int i = 0; i < _taskList.Count; i++)
		{
			if (_taskList.get_Item(i) == taskId)
			{
				RefreshTask();
				break;
			}
		}
	}

	private void OnUpdateActDaysTaskSkipSignal()
	{
		for (int i = 0; i < _taskGroup.Count; i++)
		{
			if (_taskGroup.get_Item(i) == _curTaskGroupId)
			{
				_curTab = i;
				break;
			}
		}
	}

	private long GetTaskGroupOpenTime(int taskGroupId)
	{
		if (_modelActivity.GetActTableInfo(_actId) == null)
		{
			return 0L;
		}
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupId);
		if (activityTaskGroup == null)
		{
			return 0L;
		}
		long actStartTime = _modelActivity.GetActStartTime(_actId);
		if (activityTaskGroup.Params.Count == 0)
		{
			return 0L;
		}
		return Util.GetNextServerRefreshUtc((actStartTime + (activityTaskGroup.Params.get_Item(0) - 1) * 24 * 60 * 60 * 1000) / 1000) * 1000 - 86400000;
	}

	private void OnFixedBtnReceive()
	{
		if (_fixedTaskId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_fixedTaskId);
		}
	}

	private void OnBtnTaskHintClick()
	{
		if (!_modelTask.TryGetTaskTBInfo(_fixedTaskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _fixedTaskId);
			return;
		}
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(monoData.btnTaskHint.transform));
		Signals.Get<ShowSimpleTipsWithObtainSignal>().Dispatch(711uL, (ulong)taskUIInfo.table.Taskexplain, taskUIInfo.table.ObtainId);
	}

	private void RefreshCarouselIndex(int diff)
	{
		_carouselIndex += diff;
		if (_carouselIndex > _carouselList.Count - 1)
		{
			_carouselIndex -= _carouselList.Count;
		}
		if (_carouselIndex < 0)
		{
			_carouselIndex += _carouselList.Count;
		}
		_carouselIndex = Mathf.Clamp(_carouselIndex, 0, _carouselList.Count - 1);
		RefreshCarouselCell();
	}

	private void RefreshCarouselCell()
	{
		if (_carouselList.Count >= _carouselIndex + 1)
		{
			UIUtils.SetImageAsync(_carouselList.get_Item(_carouselIndex), monoData.rawimgRewardShow);
		}
	}

	private void OnCarouselRefreshTime()
	{
		if (_carouselList.Count <= 1)
		{
			return;
		}
		if (_isCarouselDarg)
		{
			_timeCarouselCount = 0;
			return;
		}
		_timeCarouselCount++;
		if (_timeCarouselCount >= 5)
		{
			_timeCarouselCount = 0;
			RefreshCarouselIndex(1);
		}
	}

	private void onBtnRewardShowPointerUp(PointerEventData eventData)
	{
		_isCarouselDarg = false;
		_timeCarouselCount = 0;
		if (_carouselList.Count <= 0)
		{
			return;
		}
		float num = eventData.position.x - _startPosition.x;
		if (Mathf.Abs(num) < _swipeThreshold)
		{
			num = eventData.position.y - _startPosition.y;
			Mathf.Abs(num);
			_ = _swipeThreshold;
		}
		else if (_carouselList.Count > 1)
		{
			if (num < 0f)
			{
				RefreshCarouselIndex(1);
			}
			else
			{
				RefreshCarouselIndex(-1);
			}
		}
	}

	private void onBtnRewardShowPointerDown(PointerEventData eventData)
	{
		_startPosition = eventData.position;
		_isCarouselDarg = true;
		_timeCarouselCount = 0;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityManyDaysTaskWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnReceive.onClick.AddListener(OnFixedBtnReceive);
		monoData.btnTaskHint.onClick.AddListener(OnBtnTaskHintClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnReceive.onClick.RemoveListener(OnFixedBtnReceive);
		monoData.btnTaskHint.onClick.RemoveListener(OnBtnTaskHintClick);
	}
}

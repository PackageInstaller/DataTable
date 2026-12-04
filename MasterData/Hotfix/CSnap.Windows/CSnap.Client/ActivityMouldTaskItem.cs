#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldTaskItem : ActivityMouldBase
{
	private enum LanguageID
	{
		Daily = 8006,
		Challenge = 439,
		Store = 245
	}

	private MonoActivityMouldTaskItem _monoData;

	private ModelTask _modelTask;

	private List<int> _taskGroup = new List<int>();

	private List<int> _taskList = new List<int>();

	private List<ActivityTaskGroupCellItem> _taskGroupItem = new List<ActivityTaskGroupCellItem>();

	private int _curTaskTab = -1;

	private int _curTaskGroupId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldTaskItem>();
		}
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		_monoData.scrollTaskList.Clear();
		ClearTaskGroup();
		_monoData.listTaskGroup.Clear();
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
	}

	public override void __RefreshUI()
	{
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
		if (activityMould != null)
		{
			int num = 0;
			if (FuncIndex == 0)
			{
				num = activityMould.Func1IntParam;
			}
			else if (FuncIndex == 1)
			{
				num = activityMould.Func2IntParam;
			}
			RectTransform component = GetComponent<RectTransform>();
			component.offsetMax = new Vector2(component.offsetMax.x, -num);
		}
		RefreshTaskGroup();
	}

	private void RefreshTaskGroup()
	{
		ClearTaskGroup();
		int num = -1;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (taskGroupListByActId.Count == 0)
		{
			return;
		}
		if (taskGroupListByActId.Count == 1)
		{
			UIUtils.SetActive(_monoData.listTaskGroup.gameObject, flag: false);
			_curTaskGroupId = taskGroupListByActId.First();
			RefreshTaskList();
			return;
		}
		UIUtils.SetActive(_monoData.listTaskGroup.gameObject, flag: true);
		_modelActivity.GetActStartDay(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.OpenType == 1 && activityTaskGroup.Params.Count > 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(i));
				GameObject gameObject = _monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Daily)));
				break;
			}
		}
		for (int j = 0; j < taskGroupListByActId.Count; j++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(j)).OpenType == 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(j));
				GameObject gameObject2 = _monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject2.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Challenge)));
			}
		}
		if (_curTaskTab >= 0)
		{
			num = _curTaskTab;
			_curTaskTab = -1;
		}
		if (num == -1)
		{
			for (int k = 0; k < _taskGroup.Count; k++)
			{
				int num2 = _taskGroup.get_Item(k);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num2);
				if (_modelTask.GetTaskGroupRedDot(num2) > 0)
				{
					num = k;
					break;
				}
			}
		}
		if (num == -1)
		{
			for (int l = 0; l < _taskGroup.Count; l++)
			{
				int num3 = _taskGroup.get_Item(l);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num3);
				List<int> taskListByTaskGroupId = _modelTask.GetTaskListByTaskGroupId(num3);
				bool flag = true;
				for (int m = 0; m < taskListByTaskGroupId.Count; m++)
				{
					if (_modelTask.TryGetTaskInfo(taskListByTaskGroupId.get_Item(m), out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					num = l;
					break;
				}
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		for (int n = 0; n < _taskGroup.Count; n++)
		{
			_taskGroupItem.get_Item(n).InitCell(_taskGroup, n);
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
		_monoData.listTaskGroup.IdleAll();
	}

	private void RefreshTaskList()
	{
		if (_modelActivity.GetActState(_actId) != ACTIVITY_STATE.Running)
		{
			RefreshTaskEmpty(isEmpty: true);
			return;
		}
		RefreshTaskEmpty(isEmpty: false);
		_monoData.scrollTaskList.Clear();
		_monoData.scrollTaskList.InitScrollView();
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroupId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _curTaskGroupId);
			return;
		}
		_taskList.Sort(_modelTask.NormalTaskSort);
		List<ActivityMouldTaskParam> list = new List<ActivityMouldTaskParam>();
		for (int i = 0; i < _taskList.Count; i++)
		{
			ActivityMouldTaskParam activityMouldTaskParam = new ActivityMouldTaskParam(_curTaskGroupId, _taskList.get_Item(i));
			activityMouldTaskParam.actId = _actId;
			activityMouldTaskParam.FuncIndex = FuncIndex;
			list.Add(activityMouldTaskParam);
		}
		_monoData.scrollTaskList.UpdateScrollView(list);
		_monoData.scrollTaskList.ScrollToBegin();
	}

	private void RefreshTaskEmpty(bool isEmpty)
	{
		UIUtils.SetActive(_monoData.scrollTaskList.gameObject, !isEmpty);
		UIUtils.SetActive(_monoData.goEmpty, isEmpty);
	}

	private void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		_curTaskGroupId = _taskGroup.get_Item(index);
		RefreshTaskList();
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		for (int i = 0; i < _taskList.Count; i++)
		{
			if (_taskList.get_Item(i) == taskId)
			{
				RefreshTaskList();
				break;
			}
		}
	}
}

using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityDaysTaskTabItemCell : AUIItemView
{
	private MonoActivityDaysTaskTabItem _monoData;

	private ModelTask _modelTask;

	private List<int> _taskList = new List<int>();

	private UIButton _btnOclick;

	private int _curTaskGroup;

	private bool _isSelect;

	private int _index;

	public ActivityDaysTaskTabItemCell InitCell(List<int> taskGroup, int index)
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoActivityDaysTaskTabItem>();
		}
		_index = index;
		_curTaskGroup = taskGroup.get_Item(_index);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdateTaskSignal);
		if (_btnOclick == null)
		{
			_btnOclick = gameObject.GetComponent<UIButton>();
		}
		_btnOclick.onClick.AddListener(OnBtnClick);
		RefreshUI();
		return this;
	}

	public void DisposeCell()
	{
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdateTaskSignal);
		_btnOclick.onClick.RemoveListener(OnBtnClick);
	}

	public void RefreshUI()
	{
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroup);
		UIUtils.SetActive(_monoData.goImage, _index > 0);
		RefreshState();
	}

	public void OnBtnClick()
	{
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().Dispatch(_index);
	}

	public void RefreshSelect()
	{
		_btnOclick.interactable = !_isSelect;
		if (_isSelect)
		{
			_modelTask.DirtyNewDot(_curTaskGroup);
		}
		RefreshState();
	}

	public void RefreshState()
	{
		UIUtils.SetActive(_monoData.goNewDot, flag: false);
		UIUtils.SetActive(_monoData.goRedDot, flag: false);
		UIUtils.SetActive(_monoData.goCheck, flag: false);
		UIUtils.SetActive(_monoData.goLock, flag: true);
		if (!_modelTask.IsActTaskGroupFuncOpen(_curTaskGroup))
		{
			return;
		}
		UIUtils.SetActive(_monoData.goLock, flag: false);
		bool flag = true;
		for (int i = 0; i < _taskList.Count; i++)
		{
			if (_modelTask.TryGetTaskInfo(_taskList.get_Item(i), out var taskinfo))
			{
				if (taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
				{
					flag = false;
					break;
				}
				continue;
			}
			flag = false;
			break;
		}
		UIUtils.SetActive(_monoData.goCheck, flag);
		if (!flag)
		{
			int taskGroupNewDot = _modelTask.GetTaskGroupNewDot(_curTaskGroup);
			UIUtils.SetActive(_monoData.goNewDot, taskGroupNewDot > 0);
			if (taskGroupNewDot <= 0)
			{
				int taskGroupRedDot = _modelTask.GetTaskGroupRedDot(_curTaskGroup);
				UIUtils.SetActive(_monoData.goRedDot, taskGroupRedDot > 0);
			}
		}
	}

	public void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		bool flag = _index == index;
		if (flag != _isSelect)
		{
			_isSelect = flag;
			RefreshSelect();
		}
	}

	public void OnUpdateTaskSignal(int _)
	{
		RefreshState();
	}

	public ActivityDaysTaskTabItemCell SetName(string str)
	{
		_monoData.txtName.SetText(str);
		return this;
	}
}

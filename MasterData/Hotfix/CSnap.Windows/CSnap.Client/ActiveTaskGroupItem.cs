using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ActiveTaskGroupItem : AUIItemView
{
	private MonoActiveTaskGroupItem _monoData;

	private ModelTask _modelTask;

	private UIButton _btnOnclick;

	private List<int> _taskList = new List<int>();

	private int _curTaskGroup;

	private int _index;

	private bool _isSelect;

	public ActiveTaskGroupItem InitCell(List<int> taskGroup, int index)
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActiveTaskGroupItem>();
		}
		if (_btnOnclick == null)
		{
			_btnOnclick = GetComponent<UIButton>();
		}
		_index = index;
		_curTaskGroup = taskGroup.get_Item(_index);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		_btnOnclick.onClick.AddListener(OnBtnClick);
		RefreshUI();
		return this;
	}

	public void DisposeCell()
	{
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		_btnOnclick.onClick.RemoveListener(OnBtnClick);
	}

	public void RefreshUI()
	{
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroup);
		RefreshState();
	}

	public void RefreshSelect()
	{
		_btnOnclick.interactable = !_isSelect;
		RefreshState();
	}

	public void RefreshState()
	{
		if (!_isSelect)
		{
			int taskGroupRedDot = _modelTask.GetTaskGroupRedDot(_curTaskGroup);
			UIUtils.SetActive(_monoData.goRedDot, taskGroupRedDot > 0);
		}
		else
		{
			UIUtils.SetActive(_monoData.goRedDot, flag: false);
		}
	}

	public void OnBtnClick()
	{
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().Dispatch(_index);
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

	public void OnUpdatTaskSignal(int _)
	{
		RefreshState();
	}

	public ActiveTaskGroupItem SetName(ulong str)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActiveTaskGroupItem>();
		}
		_monoData.txtTabName.SetText(str);
		_monoData.txtTabNameNoSel.SetText(str);
		return this;
	}
}

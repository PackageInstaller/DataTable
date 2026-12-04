using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ActivityTaskGroupCellItem : AUIItemView
{
	private MonoActivityTaskGroupCellItem _monoData;

	private ModelTask _modelTask;

	private UIButton _btnOnclick;

	private int _curTaskGroup;

	private int _index;

	private bool _isSelect;

	private bool _isLock;

	public ActivityTaskGroupCellItem InitCell(List<int> taskGroup, int index, bool isHaveProduct = false)
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityTaskGroupCellItem>();
		}
		if (_btnOnclick == null)
		{
			_btnOnclick = GetComponent<UIButton>();
		}
		_index = index;
		if (isHaveProduct)
		{
			if (index - 1 >= 0)
			{
				_curTaskGroup = taskGroup.get_Item(index - 1);
			}
			else
			{
				_curTaskGroup = -1;
			}
		}
		else if (_index < taskGroup.Count)
		{
			_curTaskGroup = taskGroup.get_Item(_index);
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		_btnOnclick.onClick.AddListener(OnBtnClick);
		RefreshUI();
		return this;
	}

	public ActivityTaskGroupCellItem InitCell(List<CommonTabData> taskGroup, int index, bool isHaveProduct = false)
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityTaskGroupCellItem>();
		}
		if (_btnOnclick == null)
		{
			_btnOnclick = GetComponent<UIButton>();
		}
		_index = index;
		SetName(taskGroup.get_Item(index).titleTxt);
		_curTaskGroup = ((taskGroup.get_Item(index).index < 0) ? (-1) : taskGroup.get_Item(index).index);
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
		RefreshState();
	}

	public void RefreshSelect()
	{
		if (_isLock)
		{
			_isLock = false;
			return;
		}
		_btnOnclick.interactable = !_isSelect;
		if (_isSelect && _curTaskGroup != -1)
		{
			_modelTask.DirtyNewDot(_curTaskGroup);
		}
		RefreshState();
	}

	public void RefreshState()
	{
		if (!_isSelect && _curTaskGroup != -1)
		{
			int taskGroupRedDot = _modelTask.GetTaskGroupRedDot(_curTaskGroup);
			UIUtils.SetActive(_monoData.goRedDot, taskGroupRedDot > 0);
		}
		else
		{
			UIUtils.SetActive(_monoData.goRedDot, flag: false);
		}
	}

	public void SetBtnLock(bool isLock)
	{
		_isLock = isLock;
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

	public ActivityTaskGroupCellItem SetName(ulong str)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityTaskGroupCellItem>();
		}
		_monoData.txtTabName.SetText(str);
		_monoData.txtTabNameNoSel.SetText(str);
		return this;
	}
}

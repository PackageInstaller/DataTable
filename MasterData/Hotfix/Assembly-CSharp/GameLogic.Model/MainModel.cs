using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class MainModel : IDataModel
{
	private CommonActivityData _currentActivity;

	private List<CommonActivityData> _listActivity = new List<CommonActivityData>();

	public CommonActivityData CurrentActivity
	{
		get
		{
			if (_currentActivity == null && _listActivity != null && _listActivity.Count > 0)
			{
				_currentActivity = _listActivity.get_Item(0);
			}
			return _currentActivity;
		}
		set
		{
			_currentActivity = value;
		}
	}

	public List<CommonActivityData> ActivityList => _listActivity;

	public void InitActivityPool()
	{
		_listActivity.Clear();
		List<CommonActivityData> allMainActivity = Singleton<ActivityCharacterManager>.Get().GetAllMainActivity();
		if (allMainActivity != null)
		{
			for (int i = 0; i < allMainActivity.Count; i++)
			{
				_listActivity.Add(allMainActivity.get_Item(i));
			}
			_listActivity.Sort((CommonActivityData x, CommonActivityData y) => x.Sort - y.Sort);
		}
	}

	public void AddActivity(CommonActivityData newAct)
	{
		if (newAct == null || _listActivity == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _listActivity.Count; i++)
		{
			if (_listActivity.get_Item(i).csvData.ID == newAct.csvData.ID)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_listActivity.Add(newAct);
		}
		_listActivity.Sort((CommonActivityData x, CommonActivityData y) => x.Sort - y.Sort);
	}

	public void RemoveActivity(CommonActivityData act)
	{
		if (act == null || _listActivity == null)
		{
			return;
		}
		for (int i = 0; i < _listActivity.Count; i++)
		{
			if (_listActivity.get_Item(i).csvData.ID == act.csvData.ID)
			{
				_listActivity.RemoveAt(i);
				break;
			}
		}
	}

	public void SwitchNextActivity()
	{
		if (_listActivity == null || _listActivity.Count <= 0)
		{
			return;
		}
		if (CurrentActivity != null)
		{
			int num = 0;
			for (int i = 0; i < _listActivity.Count; i++)
			{
				if (_listActivity.get_Item(i) == CurrentActivity)
				{
					num = i;
					break;
				}
			}
			num = ((num < _listActivity.Count - 1) ? (num + 1) : 0);
			CurrentActivity = _listActivity.get_Item(num);
		}
		else
		{
			CurrentActivity = _listActivity.get_Item(0);
		}
	}

	public void Reset()
	{
		_listActivity.Clear();
	}

	public void Dispose()
	{
		_listActivity.Clear();
		_listActivity = null;
	}
}

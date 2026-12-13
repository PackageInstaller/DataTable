using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Common;

public class UICameraManager : Singleton<UICameraManager>
{
	protected int m_showTaskCount;

	private HashSet<string> _0024jYA = new HashSet<string>();

	public void _0024zPb(string _1)
	{
		if (!_0024jYA.Contains(_1))
		{
			m_showTaskCount++;
			_0024jYA.Add(_1);
		}
		_0024cqb();
	}

	public void _0024ZPb(string _1)
	{
		if (_0024jYA.Contains(_1))
		{
			_0024jYA.Remove(_1);
			m_showTaskCount--;
		}
		_0024cqb();
	}

	public bool _0024aqb(string _1)
	{
		if (_0024jYA != null)
		{
			return _0024jYA.Contains(_1);
		}
		return false;
	}

	public void _0024Aqb()
	{
		_0024cqb();
	}

	private void _0024bqb(string _1)
	{
		if (UIManager.Instance.FindUITaskWithName(_1) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
		{
			_0024zPb(_1);
		}
	}

	private void _0024Bqb(string _1)
	{
		_0024ZPb(_1);
	}

	private void _0024cqb()
	{
		bool cameraEnable = m_showTaskCount <= 0;
		Debug.Log("UITaskpool Mnanager CheckSceneCamera  ," + m_showTaskCount + "disableCameraTasks:" + _0024jYA.FirstOrDefault());
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.SetCameraEnable(cameraEnable);
			Debug.Log("UITaskpool Mnanager SetCameraEnable  " + cameraEnable);
		}
		else if (ActivityCampMapTask.IsActive)
		{
			ActivityCampMapTask.Instance.SetCameraEnable(cameraEnable);
		}
		else if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().SetCameraEnable(cameraEnable);
		}
		else if (HomeMainUITask.IsActive)
		{
			UIUtility.FindUITaskWithType<HomeMainUITask>().SetCameraEnable(cameraEnable);
		}
	}

	protected override void Init()
	{
		Singleton<EventManager>.Instance._0024QNb(EventID.UITask_OnInitOrResumeUpdateView, (string text) =>
		{
			if (UIManager.Instance.FindUITaskWithName(text) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024zPb(text);
			}
		});
		_0024jYA.Clear();
		Singleton<EventManager>.Instance._0024QNb(EventID.UITask_OnStop, (string text) =>
		{
			_0024ZPb(text);
		});
		Singleton<EventManager>.Instance._0024QNb(EventID.UITask_OnPause, (string text) =>
		{
			_0024ZPb(text);
		});
		m_showTaskCount = 0;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024tNb(EventID.UITask_OnInitOrResumeUpdateView, (string text) =>
		{
			if (UIManager.Instance.FindUITaskWithName(text) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024zPb(text);
			}
		});
		_0024jYA.Clear();
		Singleton<EventManager>.Instance._0024tNb(EventID.UITask_OnStop, (string text) =>
		{
			_0024ZPb(text);
		});
		Singleton<EventManager>.Instance._0024tNb(EventID.UITask_OnPause, (string text) =>
		{
			_0024ZPb(text);
		});
		m_showTaskCount = 0;
	}
}

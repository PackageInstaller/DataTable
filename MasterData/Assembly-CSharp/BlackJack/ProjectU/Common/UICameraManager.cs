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

	private HashSet<string> _0024GzA = new HashSet<string>();

	public void _0024GQb(string p1)
	{
		if (!_0024GzA.Contains(p1))
		{
			m_showTaskCount++;
			_0024GzA.Add(p1);
		}
		_0024JQb();
	}

	public void _0024hQb(string p1)
	{
		if (_0024GzA.Contains(p1))
		{
			_0024GzA.Remove(p1);
			m_showTaskCount--;
		}
		_0024JQb();
	}

	public bool _0024HQb(string p1)
	{
		if (_0024GzA != null)
		{
			return _0024GzA.Contains(p1);
		}
		return false;
	}

	public void _0024iQb()
	{
		_0024JQb();
	}

	private void _0024IQb(string p1)
	{
		if (UIManager.Instance.FindUITaskWithName(p1) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
		{
			_0024GQb(p1);
		}
	}

	private void _0024jQb(string p1)
	{
		_0024hQb(p1);
	}

	private void _0024JQb()
	{
		bool cameraEnable = m_showTaskCount <= 0;
		Debug.Log("UITaskpool Mnanager CheckSceneCamera  ," + m_showTaskCount + "disableCameraTasks:" + _0024GzA.FirstOrDefault());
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
		Singleton<EventManager>.Instance._0024Wob(EventID.UITask_OnInitOrResumeUpdateView, (string p1) =>
		{
			if (UIManager.Instance.FindUITaskWithName(p1) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024GQb(p1);
			}
		});
		_0024GzA.Clear();
		Singleton<EventManager>.Instance._0024Wob(EventID.UITask_OnStop, (string p1) =>
		{
			_0024hQb(p1);
		});
		Singleton<EventManager>.Instance._0024Wob(EventID.UITask_OnPause, (string p1) =>
		{
			_0024hQb(p1);
		});
		m_showTaskCount = 0;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024zob(EventID.UITask_OnInitOrResumeUpdateView, (string p1) =>
		{
			if (UIManager.Instance.FindUITaskWithName(p1) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024GQb(p1);
			}
		});
		_0024GzA.Clear();
		Singleton<EventManager>.Instance._0024zob(EventID.UITask_OnStop, (string p1) =>
		{
			_0024hQb(p1);
		});
		Singleton<EventManager>.Instance._0024zob(EventID.UITask_OnPause, (string p1) =>
		{
			_0024hQb(p1);
		});
		m_showTaskCount = 0;
	}
}

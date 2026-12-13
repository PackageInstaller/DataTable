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

	private HashSet<string> _0024sWA = new HashSet<string>();

	public void _0024VPb(string _1)
	{
		if (!_0024sWA.Contains(_1))
		{
			m_showTaskCount++;
			_0024sWA.Add(_1);
		}
		_0024YPb();
	}

	public void _0024wPb(string _1)
	{
		if (_0024sWA.Contains(_1))
		{
			_0024sWA.Remove(_1);
			m_showTaskCount--;
		}
		_0024YPb();
	}

	public bool _0024WPb(string _1)
	{
		if (_0024sWA != null)
		{
			return _0024sWA.Contains(_1);
		}
		return false;
	}

	public void _0024xPb()
	{
		_0024YPb();
	}

	private void _0024XPb(string _1)
	{
		if (UIManager.Instance.FindUITaskWithName(_1) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
		{
			_0024VPb(_1);
		}
	}

	private void _0024yPb(string _1)
	{
		_0024wPb(_1);
	}

	private void _0024YPb()
	{
		bool cameraEnable = m_showTaskCount <= 0;
		Debug.Log("UITaskpool Mnanager CheckSceneCamera  ," + m_showTaskCount + "disableCameraTasks:" + _0024sWA.FirstOrDefault());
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
		Singleton<EventManager>.Instance._0024nNb(EventID.UITask_OnInitOrResumeUpdateView, (string text) =>
		{
			if (UIManager.Instance.FindUITaskWithName(text) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024VPb(text);
			}
		});
		_0024sWA.Clear();
		Singleton<EventManager>.Instance._0024nNb(EventID.UITask_OnStop, (string text) =>
		{
			_0024wPb(text);
		});
		Singleton<EventManager>.Instance._0024nNb(EventID.UITask_OnPause, (string text) =>
		{
			_0024wPb(text);
		});
		m_showTaskCount = 0;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024PNb(EventID.UITask_OnInitOrResumeUpdateView, (string text) =>
		{
			if (UIManager.Instance.FindUITaskWithName(text) is UITask uITask && !(uITask.GetMainLayer() == null) && !(uITask.GetMainLayer().GetComponentInChildren<UICameraRecordDesc>(includeInactive: true) != null))
			{
				_0024VPb(text);
			}
		});
		_0024sWA.Clear();
		Singleton<EventManager>.Instance._0024PNb(EventID.UITask_OnStop, (string text) =>
		{
			_0024wPb(text);
		});
		Singleton<EventManager>.Instance._0024PNb(EventID.UITask_OnPause, (string text) =>
		{
			_0024wPb(text);
		});
		m_showTaskCount = 0;
	}
}

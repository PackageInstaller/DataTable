using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

public abstract class GuideAction : ClassPoolObj
{
	protected List<string> m_paramList = new List<string>();

	protected int m_id;

	protected int m_groupId;

	private List<int> m_enableInputList;

	private Action<int> m_actionOnEnd;

	private bool m_isHandling;

	private Timer m_timer = new Timer();

	protected int paramCount => m_paramList.Count;

	public bool isHandling => m_isHandling;

	public override void OnRelease()
	{
		base.OnRelease();
		m_timer.Reset();
	}

	public void Handle(int _1, int _1, List<string> _1, Action<int> _1)
	{
		m_groupId = _1;
		m_id = _1;
		m_actionOnEnd = _1;
		m_enableInputList = CreateEnableInputList();
		m_paramList.Clear();
		m_paramList.AddRange(_1);
		SetInputState(_1: true);
		m_isHandling = true;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GuideUITask).Name);
		if (uITaskBase == null || uITaskBase.State == Task.TaskState.Stopped)
		{
			GuideUITask.StartTask(null, (bool flag) =>
			{
				if (flag)
				{
					OnHandle();
				}
				else
				{
					Debug.LogError("GuideUITask start fail");
					End();
				}
			});
		}
		else
		{
			OnHandle();
		}
	}

	protected void StartTimer(float _1, Action _1)
	{
		m_timer.Start(_1, _1);
	}

	protected T GetParam<T>(int _1)
	{
		if (_1 >= 0 && _1 < m_paramList.Count && BasicTypeMethodUtility.TryParse<T>(m_paramList.get_Item(_1), out var _2))
		{
			return _2;
		}
		return default;
	}

	protected void End()
	{
		if (!m_isHandling)
		{
			return;
		}
		m_isHandling = false;
		if (this.IsReleased())
		{
			return;
		}
		SetInputState(_1: false);
		OnEnd();
		if (m_actionOnEnd == null)
		{
			return;
		}
		try
		{
			m_actionOnEnd(m_id);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.Message + ex.StackTrace);
		}
	}

	public void Tick(float _1)
	{
		if (isHandling)
		{
			OnTick(_1);
		}
		if (m_timer.isActive)
		{
			m_timer.Tick(_1);
		}
	}

	public void Abort()
	{
		if (m_isHandling)
		{
			m_isHandling = false;
			OnAbort();
			OnEnd();
		}
	}

	private void SetInputState(bool _1)
	{
		if (m_enableInputList != null)
		{
			for (int i = 0; i < m_enableInputList.Count; i++)
			{
				Singleton<GuideManager>.Instance.SetEnableInput((EGuideEnableInputType)i, _1);
			}
		}
	}

	protected virtual List<int> CreateEnableInputList()
	{
		return null;
	}

	protected virtual void OnTick(float _1)
	{
	}

	protected virtual void OnAbort()
	{
	}

	protected abstract void OnHandle();

	protected virtual void OnEnd()
	{
	}
}

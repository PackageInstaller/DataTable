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

	public void Handle(int p1, int p2, List<string> p3, Action<int> p4)
	{
		m_groupId = p1;
		m_id = p2;
		m_actionOnEnd = p4;
		m_enableInputList = CreateEnableInputList();
		m_paramList.Clear();
		m_paramList.AddRange(p3);
		SetInputState(p1: true);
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

	protected void StartTimer(float p1, Action p2)
	{
		m_timer.Start(p1, p2);
	}

	protected T GetParam<T>(int p1)
	{
		if (p1 >= 0 && p1 < m_paramList.Count && BasicTypeMethodUtility.TryParse<T>(m_paramList.get_Item(p1), out var p2))
		{
			return p2;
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
		SetInputState(p1: false);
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

	public void Tick(float p1)
	{
		if (isHandling)
		{
			OnTick(p1);
		}
		if (m_timer.isActive)
		{
			m_timer.Tick(p1);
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

	private void SetInputState(bool p1)
	{
		if (m_enableInputList != null)
		{
			for (int i = 0; i < m_enableInputList.Count; i++)
			{
				Singleton<GuideManager>.Instance.SetEnableInput((EGuideEnableInputType)i, p1);
			}
		}
	}

	protected virtual List<int> CreateEnableInputList()
	{
		return null;
	}

	protected virtual void OnTick(float p1)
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

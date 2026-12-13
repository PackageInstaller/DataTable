using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Battle;

public class ParallelProcessClip : ProcessClip
{
	private List<ProcessClip> m_subProcessList = new List<ProcessClip>();

	private List<ProcessClip> m_tempList = new List<ProcessClip>();

	public Func<bool> funcOnCustomCheckCanStart;

	public override bool canStart
	{
		get
		{
			if (m_subProcessList.Count > 0)
			{
				if (funcOnCustomCheckCanStart != null)
				{
					return funcOnCustomCheckCanStart();
				}
				return true;
			}
			return false;
		}
	}

	public List<ProcessClip> subProcessList => m_subProcessList;

	public void Add(ProcessClip _1)
	{
		if (_1 != null)
		{
			_1.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(_1.actionOnEnd, new Action<ProcessClip>(OnSubProcessClipEnd));
			m_subProcessList.Add(_1);
		}
	}

	protected override void OnStartClip()
	{
		if (m_subProcessList.Count > 0)
		{
			m_tempList.AddRange(m_subProcessList);
			for (int i = 0; i < m_tempList.Count; i++)
			{
				ProcessClip processClip = m_tempList.get_Item(i);
				processClip.isInstant = isInstant;
				processClip.Init();
				if (processClip.canStart)
				{
					processClip.Start();
					continue;
				}
				processClip.Skip();
				OnSubProcessClipEnd(processClip);
			}
			m_tempList.Clear();
		}
		else
		{
			End();
		}
	}

	private void OnSubProcessClipEnd(ProcessClip _1)
	{
		_1.UnInit();
		m_subProcessList.Remove(_1);
		if (m_subProcessList.Count == 0)
		{
			End();
		}
	}

	protected override void OnUpdate(float _1)
	{
		m_tempList.AddRange(m_subProcessList);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			ProcessClip processClip = m_tempList.get_Item(i);
			if (processClip.isStart)
			{
				processClip.Update(_1);
			}
		}
		m_tempList.Clear();
	}

	public override void OnRelease()
	{
		funcOnCustomCheckCanStart = null;
		for (int i = 0; i < m_subProcessList.Count; i++)
		{
			m_subProcessList.get_Item(i).UnInit();
		}
		m_tempList.Clear();
		m_subProcessList.Clear();
		base.OnRelease();
	}
}

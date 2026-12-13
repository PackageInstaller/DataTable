using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class SequenceProcessClip : ProcessClip
{
	private List<ProcessClip> m_subProcessList = new List<ProcessClip>();

	private ProcessClip m_curProcess;

	private Action<ProcessClip> m_onSubProcessClipEndAction;

	public Func<bool> funcOnCustomCheckCanStart;

	public Action actionOnSkip;

	public bool needForceInstant;

	public ProcessClip curProcess => m_curProcess;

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

	public override bool isInstant
	{
		get
		{
			return base.isInstant;
		}
		set
		{
			base.isInstant = needForceInstant | value;
		}
	}

	public SequenceProcessClip()
	{
		m_onSubProcessClipEndAction = OnSubProcessClipEnd;
	}

	public void Add(ProcessClip _1)
	{
		if (this.IsReleased())
		{
			Debug.LogError("Clip已经被回收，不能做Add操作");
		}
		else if (_1 != null)
		{
			m_subProcessList.Add(_1);
		}
	}

	protected override void OnStartClip()
	{
		FlattenSequenceClip();
		ProcessNext();
	}

	public void FlattenSequenceClip()
	{
		List<ProcessClip> list = Singleton<BattleObjectPool>.Instance.Fetch<List<ProcessClip>>();
		list.Clear();
		list.AddRange(m_subProcessList);
		m_subProcessList.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			FlattenSequenceClip(list.get_Item(i), m_subProcessList);
		}
		Singleton<BattleObjectPool>.Instance.Recycle(list);
	}

	private void FlattenSequenceClip(ProcessClip _1, List<ProcessClip> _1)
	{
		if (_1 is SequenceProcessClip)
		{
			SequenceProcessClip sequenceProcessClip = _1 as SequenceProcessClip;
			if (sequenceProcessClip.funcOnCustomCheckCanStart != null)
			{
				_1.Add(sequenceProcessClip);
				return;
			}
			for (int i = 0; i < sequenceProcessClip.m_subProcessList.Count; i++)
			{
				FlattenSequenceClip(sequenceProcessClip.m_subProcessList.get_Item(i), _1);
			}
			sequenceProcessClip.m_subProcessList.Clear();
			sequenceProcessClip.Release();
		}
		else if (_1 is ParallelProcessClip)
		{
			ParallelProcessClip parallelProcessClip = _1 as ParallelProcessClip;
			if (parallelProcessClip.funcOnCustomCheckCanStart != null || parallelProcessClip.subProcessList.Count > 1)
			{
				_1.Add(parallelProcessClip);
				return;
			}
			for (int j = 0; j < parallelProcessClip.subProcessList.Count; j++)
			{
				FlattenSequenceClip(parallelProcessClip.subProcessList.get_Item(j), _1);
			}
			parallelProcessClip.subProcessList.Clear();
			parallelProcessClip.Release();
		}
		else
		{
			_1.Add(_1);
		}
	}

	private void OnSubProcessClipEnd(ProcessClip _1)
	{
		if (m_curProcess != _1)
		{
			Debug.LogWarning("Cannot End ProcessClip which is not Current Process Clip. Please Remove it or Skip it.");
			return;
		}
		_1.UnInit();
		ProcessNext();
	}

	public void ProcessNext()
	{
		m_curProcess = null;
		if (m_subProcessList.Count > 0)
		{
			while (m_subProcessList.Count > 0)
			{
				ProcessClip processClip = m_subProcessList.get_Item(0);
				m_subProcessList.RemoveAt(0);
				processClip.isInstant = isInstant;
				processClip.Init();
				if (processClip.canStart)
				{
					processClip.Start();
					if (processClip.isStart)
					{
						m_curProcess = processClip;
						ProcessClip processClip2 = m_curProcess;
						processClip2.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(processClip2.actionOnEnd, m_onSubProcessClipEndAction);
						break;
					}
					processClip.UnInit();
				}
				else
				{
					processClip.Skip();
					processClip.UnInit();
				}
			}
		}
		if (m_subProcessList.Count == 0 && m_curProcess == null && isStart)
		{
			End();
		}
	}

	protected override void OnSkipClip()
	{
		base.OnSkipClip();
		if (actionOnSkip != null)
		{
			actionOnSkip();
		}
	}

	protected override void OnUpdate(float _1)
	{
		if (m_curProcess != null)
		{
			m_curProcess.Update(_1);
		}
	}

	public override void OnRelease()
	{
		for (int i = 0; i < m_subProcessList.Count; i++)
		{
			m_subProcessList.get_Item(i).UnInit();
		}
		m_subProcessList.Clear();
		if (m_curProcess != null)
		{
			m_curProcess.UnInit();
			m_curProcess = null;
		}
		actionOnSkip = null;
		needForceInstant = false;
		funcOnCustomCheckCanStart = null;
		base.OnRelease();
	}
}

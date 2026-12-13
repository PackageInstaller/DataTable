using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class BlockProcessAdapter : ProcessAdapter
{
	protected List<ActionProcess> m_processList = new List<ActionProcess>();

	protected static List<ActionProcess> m_tempProcessList = new List<ActionProcess>();

	public List<ActionProcess> processList => m_processList;

	public void Init(List<ActionProcess> _1)
	{
		m_processList.AddRange(_1);
		OnInit();
	}

	public void AddProcess(ActionProcess _1)
	{
		if (!m_processList.Contains(_1))
		{
			m_processList.Add(_1);
		}
	}

	public void AddProcess(List<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			if (!m_processList.Contains(item))
			{
				m_processList.Add(item);
			}
		}
	}

	public bool IsAllSameActor()
	{
		int count = m_processList.Count;
		int num = -1;
		for (int i = 0; i < count; i++)
		{
			ActionProcess actionProcess = m_processList.get_Item(i);
			if (actionProcess.m_owner != null)
			{
				if (num < 0)
				{
					num = actionProcess.m_owner._0024AFC();
				}
				else if (num != actionProcess.m_owner._0024AFC())
				{
					return false;
				}
			}
		}
		return true;
	}

	protected virtual void OnInit()
	{
	}

	protected override void OnCollectStaticResources(BattleResourcePlan _1)
	{
		base.OnCollectStaticResources(_1);
		if (_1 == null)
		{
			return;
		}
		foreach (ActionProcess process in m_processList)
		{
			if (process is ActionProcessAttachBuf actionProcessAttachBuf)
			{
				new BattleResourceCollectContext((actionProcessAttachBuf.m_srcActor != null) ? actionProcessAttachBuf.m_srcActor._0024AFC() : 0).AddAttachBuf(_1, actionProcessAttachBuf, GetType().Name + ".AttachBuf");
			}
		}
	}

	public override void SendAllProcessEnd()
	{
		for (int i = 0; i < m_processList.Count; i++)
		{
			SendProcessEnd(m_processList.get_Item(i));
		}
	}

	public override void OnRelease()
	{
		m_processList.Clear();
		base.OnRelease();
	}

	protected override ProcessClip OnGetClip()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (ActionProcess process in m_processList)
		{
			ProcessClip processClip = ActionProcessFactory.CreateProcessClip(process);
			if (processClip != null)
			{
				parallelProcessClip.Add(processClip);
			}
		}
		return parallelProcessClip;
	}

	public override void TransferActionProcessByProcessType(ProcessType _1, List<ActionProcess> _1, bool _1 = false, bool _1 = false)
	{
		m_tempProcessList.Clear();
		for (int i = 0; i < m_processList.Count; i++)
		{
			ActionProcess actionProcess = m_processList.get_Item(i);
			if (actionProcess.Type == _1 && ((actionProcess.m_trigerByProcessId == 0) | _1))
			{
				_1.Add(actionProcess);
				m_tempProcessList.Add(m_processList.get_Item(i));
			}
		}
		for (int j = 0; j < m_tempProcessList.Count; j++)
		{
			m_processList.Remove(m_tempProcessList.get_Item(j));
		}
		m_tempProcessList.Clear();
	}

	public override ActionProcess FindActionProcessByProcessType(ProcessType _1)
	{
		foreach (ActionProcess process in m_processList)
		{
			if (process.Type == _1)
			{
				return process;
			}
		}
		return null;
	}

	public override ActionProcess FindActionProcess(ProcessType _1, int _1)
	{
		foreach (ActionProcess process in m_processList)
		{
			if (process.Type == _1 && CheckProcessOwnerId(process, _1))
			{
				return process;
			}
		}
		return null;
	}

	public override T FindActionProcess<T>()
	{
		foreach (ActionProcess process in m_processList)
		{
			if (process is T result)
			{
				return result;
			}
		}
		return null;
	}
}

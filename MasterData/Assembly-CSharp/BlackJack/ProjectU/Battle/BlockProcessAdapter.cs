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

	public void Init(List<ActionProcess> p1)
	{
		m_processList.AddRange(p1);
		OnInit();
	}

	public void AddProcess(ActionProcess p1)
	{
		if (!m_processList.Contains(p1))
		{
			m_processList.Add(p1);
		}
	}

	public void AddProcess(List<ActionProcess> p1)
	{
		foreach (ActionProcess item in p1)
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
					num = actionProcess.m_owner._0024wgC();
				}
				else if (num != actionProcess.m_owner._0024wgC())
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

	protected override void OnCollectStaticResources(BattleResourcePlan p1)
	{
		base.OnCollectStaticResources(p1);
		if (p1 == null)
		{
			return;
		}
		foreach (ActionProcess process in m_processList)
		{
			if (process is ActionProcessAttachBuf actionProcessAttachBuf)
			{
				new BattleResourceCollectContext((actionProcessAttachBuf.m_srcActor != null) ? actionProcessAttachBuf.m_srcActor._0024wgC() : 0).AddAttachBuf(p1, actionProcessAttachBuf, GetType().Name + ".AttachBuf");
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

	public override void TransferActionProcessByProcessType(ProcessType p1, List<ActionProcess> p2, bool p3 = false, bool p4 = false)
	{
		m_tempProcessList.Clear();
		for (int i = 0; i < m_processList.Count; i++)
		{
			ActionProcess actionProcess = m_processList.get_Item(i);
			if (actionProcess.Type == p1 && ((actionProcess.m_trigerByProcessId == 0) | p3))
			{
				p2.Add(actionProcess);
				m_tempProcessList.Add(m_processList.get_Item(i));
			}
		}
		for (int j = 0; j < m_tempProcessList.Count; j++)
		{
			m_processList.Remove(m_tempProcessList.get_Item(j));
		}
		m_tempProcessList.Clear();
	}

	public override ActionProcess FindActionProcessByProcessType(ProcessType p1)
	{
		foreach (ActionProcess process in m_processList)
		{
			if (process.Type == p1)
			{
				return process;
			}
		}
		return null;
	}

	public override ActionProcess FindActionProcess(ProcessType p1, int p2)
	{
		foreach (ActionProcess process in m_processList)
		{
			if (process.Type == p1 && CheckProcessOwnerId(process, p2))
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

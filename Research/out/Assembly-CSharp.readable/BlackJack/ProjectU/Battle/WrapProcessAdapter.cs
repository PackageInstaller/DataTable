using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public abstract class WrapProcessAdapter : ProcessAdapter
{
	protected ActionProcess m_openProcess;

	protected ActionProcess m_closeProcess;

	public List<ProcessAdapter> childList = new List<ProcessAdapter>();

	protected static List<ProcessAdapter> m_tempAdapterList = new List<ProcessAdapter>();

	public ActionProcess openProcess => m_openProcess;

	public ActionProcess closeProcess => m_closeProcess;

	public abstract ProcessType closeType { get; }

	public ProcessType openType
	{
		get
		{
			if (m_openProcess == null)
			{
				return ProcessType.ProcessType_None;
			}
			return m_openProcess.Type;
		}
	}

	public void Init(ActionProcess p1)
	{
		m_openProcess = p1;
	}

	public void Close(ActionProcess p1)
	{
		m_closeProcess = p1;
		OnClose();
	}

	protected override ProcessClip OnGetClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(openProcess));
		for (int i = 0; i < childList.Count; i++)
		{
			sequenceProcessClip.Add(childList.get_Item(i).GetClip());
		}
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(closeProcess));
		return sequenceProcessClip;
	}

	protected virtual void OnClose()
	{
	}

	public virtual void AddChild(ProcessAdapter p1)
	{
		childList.Add(p1);
		p1.parent = this;
	}

	public virtual void RemoveChild(ProcessAdapter p1)
	{
		childList.Remove(p1);
		p1.parent = null;
	}

	public WrapProcessAdapter FindChildWrapAdapter(ProcessType p1, bool p2 = true)
	{
		WrapProcessAdapter result = null;
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter.openType == p1)
				{
					result = wrapProcessAdapter;
					break;
				}
				if (p2)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public void FindChildsWrapAdapter(ProcessType p1, bool p2, List<WrapProcessAdapter> p3)
	{
		p3.Clear();
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter.openType == p1)
				{
					p3.Add(wrapProcessAdapter);
				}
				if (p2)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
		}
		m_tempAdapterList.Clear();
	}

	public void FindChildsBlockAdapter<T>(bool p1, List<T> p2) where T : BlockProcessAdapter
	{
		p2.Clear();
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			ProcessAdapter processAdapter = m_tempAdapterList.get_Item(0);
			m_tempAdapterList.RemoveAt(0);
			if (processAdapter is WrapProcessAdapter wrapProcessAdapter)
			{
				if (p1)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
			else if (processAdapter is T item)
			{
				p2.Add(item);
			}
		}
		m_tempAdapterList.Clear();
	}

	public BlockProcessAdapter FindChildBlockAdapter(ProcessType p1, List<ProcessType> p2 = null)
	{
		BlockProcessAdapter result = null;
		m_tempAdapterList.Add(this);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			BlockProcessAdapter blockProcessAdapter = m_tempAdapterList.get_Item(0) as BlockProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter == this || p2 == null || !p2.ContainsForProcessType(wrapProcessAdapter.openType))
				{
					m_tempAdapterList.InsertRange(0, wrapProcessAdapter.childList);
				}
			}
			else if (blockProcessAdapter != null && blockProcessAdapter.FindActionProcessByProcessType(p1) != null)
			{
				ActionProcess actionProcess = blockProcessAdapter.FindActionProcessByProcessType(p1);
				if (actionProcess != null && (p2 == null || !p2.ContainsForProcessType(actionProcess.Type)))
				{
					result = blockProcessAdapter;
					break;
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public T FindChildAdapterBeforeAdapter<T>(ProcessAdapter p1) where T : ProcessAdapter
	{
		for (int num = childList.IndexOf(p1) - 1; num >= 0; num--)
		{
			if (childList.get_Item(num) is T)
			{
				return childList.get_Item(num) as T;
			}
		}
		return null;
	}

	public BlockProcessAdapter FindChildBlockAdapter<T>(List<ProcessType> p1 = null, int p2 = -1) where T : ActionProcess
	{
		BlockProcessAdapter result = null;
		m_tempAdapterList.Add(this);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			BlockProcessAdapter blockProcessAdapter = m_tempAdapterList.get_Item(0) as BlockProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter == this || p1 == null || !p1.ContainsForProcessType(wrapProcessAdapter.openType))
				{
					m_tempAdapterList.InsertRange(0, wrapProcessAdapter.childList);
				}
			}
			else if (blockProcessAdapter != null)
			{
				T val = blockProcessAdapter.FindActionProcess<T>();
				if (val != null && (p2 <= 0 || val.m_owner == null || p2 == val.m_owner._0024wgC()) && (p1 == null || !p1.ContainsForProcessType(val.Type)))
				{
					result = blockProcessAdapter;
					break;
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public override void TransferActionProcessByProcessType(ProcessType p1, List<ActionProcess> p2, bool p3 = false, bool p4 = false)
	{
		foreach (ProcessAdapter child in childList)
		{
			child.TransferActionProcessByProcessType(p1, p2, p3, p4);
		}
	}

	public override ActionProcess FindActionProcessByProcessType(ProcessType p1)
	{
		if (openType == p1)
		{
			return openProcess;
		}
		if (closeType == p1)
		{
			return closeProcess;
		}
		foreach (ProcessAdapter child in childList)
		{
			ActionProcess actionProcess = child.FindActionProcessByProcessType(p1);
			if (actionProcess != null)
			{
				return actionProcess;
			}
		}
		return null;
	}

	public override ActionProcess FindActionProcess(ProcessType p1, int p2)
	{
		if (openType == p1 && CheckProcessOwnerId(openProcess, p2))
		{
			return openProcess;
		}
		if (closeType == p1 && CheckProcessOwnerId(closeProcess, p2))
		{
			return closeProcess;
		}
		foreach (ProcessAdapter child in childList)
		{
			ActionProcess actionProcess = child.FindActionProcess(p1, p2);
			if (actionProcess != null)
			{
				return actionProcess;
			}
		}
		return null;
	}

	public override T FindActionProcess<T>()
	{
		if (openProcess is T)
		{
			return openProcess as T;
		}
		foreach (ProcessAdapter child in childList)
		{
			T val = child.FindActionProcess<T>();
			if (val != null)
			{
				return val;
			}
		}
		if (closeProcess is T)
		{
			return closeProcess as T;
		}
		return null;
	}

	public ProcessAdapter GetNextAdapter(ProcessAdapter p1)
	{
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList.get_Item(i) == p1)
			{
				if (i + 1 >= childList.Count)
				{
					break;
				}
				return childList.get_Item(i + 1);
			}
		}
		return null;
	}

	public ProcessAdapter GetLastAdapter()
	{
		if (childList.Count > 0)
		{
			return childList.get_Item(childList.Count - 1);
		}
		return null;
	}

	public T GetLastAdapter<T>() where T : ProcessAdapter
	{
		if (childList.Count == 0)
		{
			return null;
		}
		for (int num = childList.Count - 1; num >= 0; num--)
		{
			if (childList.get_Item(num) is T)
			{
				return childList.get_Item(num) as T;
			}
		}
		return null;
	}

	public override void SendAllProcessEnd()
	{
		SendProcessEnd(m_openProcess);
		foreach (ProcessAdapter child in childList)
		{
			child.SendAllProcessEnd();
		}
		SendProcessEnd(m_closeProcess);
	}

	internal override void BindResourcePlan(BattleResourcePlan p1)
	{
		base.BindResourcePlan(p1);
		for (int i = 0; i < childList.Count; i++)
		{
			childList.get_Item(i).BindResourcePlan(p1);
		}
	}

	internal override void CollectStaticResources(BattleResourcePlan p1)
	{
		base.CollectStaticResources(p1);
		for (int i = 0; i < childList.Count; i++)
		{
			childList.get_Item(i).CollectStaticResources(p1);
		}
	}

	public override void OnRelease()
	{
		m_closeProcess = null;
		m_openProcess = null;
		foreach (ProcessAdapter child in childList)
		{
			child.Release();
		}
		childList.Clear();
		base.OnRelease();
	}
}

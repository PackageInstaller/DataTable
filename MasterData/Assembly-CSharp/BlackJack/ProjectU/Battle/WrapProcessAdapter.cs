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

	public void Init(ActionProcess _1)
	{
		m_openProcess = _1;
	}

	public void Close(ActionProcess _1)
	{
		m_closeProcess = _1;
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

	public virtual void AddChild(ProcessAdapter _1)
	{
		childList.Add(_1);
		_1.parent = this;
	}

	public virtual void RemoveChild(ProcessAdapter _1)
	{
		childList.Remove(_1);
		_1.parent = null;
	}

	public WrapProcessAdapter FindChildWrapAdapter(ProcessType _1, bool _1 = true)
	{
		WrapProcessAdapter result = null;
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter.openType == _1)
				{
					result = wrapProcessAdapter;
					break;
				}
				if (_1)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public void FindChildsWrapAdapter(ProcessType _1, bool _1, List<WrapProcessAdapter> _1)
	{
		_1.Clear();
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			WrapProcessAdapter wrapProcessAdapter = m_tempAdapterList.get_Item(0) as WrapProcessAdapter;
			m_tempAdapterList.RemoveAt(0);
			if (wrapProcessAdapter != null)
			{
				if (wrapProcessAdapter.openType == _1)
				{
					_1.Add(wrapProcessAdapter);
				}
				if (_1)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
		}
		m_tempAdapterList.Clear();
	}

	public void FindChildsBlockAdapter<T>(bool _1, List<T> _1) where T : BlockProcessAdapter
	{
		_1.Clear();
		m_tempAdapterList.AddRange(childList);
		while (m_tempAdapterList.Count > 0)
		{
			ProcessAdapter processAdapter = m_tempAdapterList.get_Item(0);
			m_tempAdapterList.RemoveAt(0);
			if (processAdapter is WrapProcessAdapter wrapProcessAdapter)
			{
				if (_1)
				{
					m_tempAdapterList.AddRange(wrapProcessAdapter.childList);
				}
			}
			else if (processAdapter is T item)
			{
				_1.Add(item);
			}
		}
		m_tempAdapterList.Clear();
	}

	public BlockProcessAdapter FindChildBlockAdapter(ProcessType _1, List<ProcessType> _1 = null)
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
				if (wrapProcessAdapter == this || _1 == null || !_1.ContainsForProcessType(wrapProcessAdapter.openType))
				{
					m_tempAdapterList.InsertRange(0, wrapProcessAdapter.childList);
				}
			}
			else if (blockProcessAdapter != null && blockProcessAdapter.FindActionProcessByProcessType(_1) != null)
			{
				ActionProcess actionProcess = blockProcessAdapter.FindActionProcessByProcessType(_1);
				if (actionProcess != null && (_1 == null || !_1.ContainsForProcessType(actionProcess.Type)))
				{
					result = blockProcessAdapter;
					break;
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public T FindChildAdapterBeforeAdapter<T>(ProcessAdapter _1) where T : ProcessAdapter
	{
		for (int num = childList.IndexOf(_1) - 1; num >= 0; num--)
		{
			if (childList.get_Item(num) is T)
			{
				return childList.get_Item(num) as T;
			}
		}
		return null;
	}

	public BlockProcessAdapter FindChildBlockAdapter<T>(List<ProcessType> _1 = null, int _1 = -1) where T : ActionProcess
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
				if (wrapProcessAdapter == this || _1 == null || !_1.ContainsForProcessType(wrapProcessAdapter.openType))
				{
					m_tempAdapterList.InsertRange(0, wrapProcessAdapter.childList);
				}
			}
			else if (blockProcessAdapter != null)
			{
				T val = blockProcessAdapter.FindActionProcess<T>();
				if (val != null && (_1 <= 0 || val.m_owner == null || _1 == val.m_owner._0024AFC()) && (_1 == null || !_1.ContainsForProcessType(val.Type)))
				{
					result = blockProcessAdapter;
					break;
				}
			}
		}
		m_tempAdapterList.Clear();
		return result;
	}

	public override void TransferActionProcessByProcessType(ProcessType _1, List<ActionProcess> _1, bool _1 = false, bool _1 = false)
	{
		foreach (ProcessAdapter child in childList)
		{
			child.TransferActionProcessByProcessType(_1, _1, _1, _1);
		}
	}

	public override ActionProcess FindActionProcessByProcessType(ProcessType _1)
	{
		if (openType == _1)
		{
			return openProcess;
		}
		if (closeType == _1)
		{
			return closeProcess;
		}
		foreach (ProcessAdapter child in childList)
		{
			ActionProcess actionProcess = child.FindActionProcessByProcessType(_1);
			if (actionProcess != null)
			{
				return actionProcess;
			}
		}
		return null;
	}

	public override ActionProcess FindActionProcess(ProcessType _1, int _1)
	{
		if (openType == _1 && CheckProcessOwnerId(openProcess, _1))
		{
			return openProcess;
		}
		if (closeType == _1 && CheckProcessOwnerId(closeProcess, _1))
		{
			return closeProcess;
		}
		foreach (ProcessAdapter child in childList)
		{
			ActionProcess actionProcess = child.FindActionProcess(_1, _1);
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

	public ProcessAdapter GetNextAdapter(ProcessAdapter _1)
	{
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList.get_Item(i) == _1)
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

	internal override void BindResourcePlan(BattleResourcePlan _1)
	{
		base.BindResourcePlan(_1);
		for (int i = 0; i < childList.Count; i++)
		{
			childList.get_Item(i).BindResourcePlan(_1);
		}
	}

	internal override void CollectStaticResources(BattleResourcePlan _1)
	{
		base.CollectStaticResources(_1);
		for (int i = 0; i < childList.Count; i++)
		{
			childList.get_Item(i).CollectStaticResources(_1);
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

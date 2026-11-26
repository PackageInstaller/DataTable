using System.Collections.Generic;
using System.Reflection;

namespace Lens.Framework.UI.Events;

internal class InvokableCallList2
{
	private readonly List<BaseInvokableCall2> m_PersistentCalls = new List<BaseInvokableCall2>();

	private readonly List<BaseInvokableCall2> m_RuntimeCalls = new List<BaseInvokableCall2>();

	private List<BaseInvokableCall2> m_ExecutingCalls = new List<BaseInvokableCall2>();

	private bool m_NeedsUpdate = true;

	public int Count => m_PersistentCalls.Count + m_RuntimeCalls.Count;

	public void AddPersistentInvokableCall(BaseInvokableCall2 call)
	{
		m_PersistentCalls.Add(call);
		m_NeedsUpdate = true;
	}

	public void AddListener(BaseInvokableCall2 call)
	{
		m_RuntimeCalls.Add(call);
		m_NeedsUpdate = true;
	}

	public int GetRuntimeListenerCount()
	{
		return m_RuntimeCalls.Count;
	}

	public void RemoveListener(object targetObj, MethodInfo method)
	{
		if (m_RuntimeCalls.RemoveAll((BaseInvokableCall2 call) => call.Find(targetObj, method)) > 0)
		{
			m_NeedsUpdate = true;
		}
	}

	public void Clear()
	{
		m_RuntimeCalls.Clear();
		m_NeedsUpdate = true;
	}

	public void ClearPersistent()
	{
		m_PersistentCalls.Clear();
		m_NeedsUpdate = true;
	}

	public List<BaseInvokableCall2> PrepareInvoke()
	{
		if (m_NeedsUpdate)
		{
			List<BaseInvokableCall2> list = new List<BaseInvokableCall2>(Count);
			list.AddRange(m_PersistentCalls);
			list.AddRange(m_RuntimeCalls);
			m_ExecutingCalls = list;
			m_NeedsUpdate = false;
		}
		return m_ExecutingCalls;
	}

	private bool IsStillRegistered(BaseInvokableCall2 call)
	{
		if (!m_PersistentCalls.Contains(call))
		{
			return m_RuntimeCalls.Contains(call);
		}
		return true;
	}

	public void Invoke(object[] parameters)
	{
		List<BaseInvokableCall2> list = PrepareInvoke();
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			BaseInvokableCall2 baseInvokableCall = list.get_Item(i);
			if (IsStillRegistered(baseInvokableCall))
			{
				baseInvokableCall.Invoke(parameters);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class UIEventManager : Singleton<UIEventManager>
{
	private Dictionary<string, List<Action<VarList>>> m_eventName2CallbackList = new Dictionary<string, List<Action<VarList>>>();

	public override void Dispose()
	{
		foreach (KeyValuePair<string, List<Action<VarList>>> eventName2Callback in m_eventName2CallbackList)
		{
			eventName2Callback.Value.Clear();
		}
		m_eventName2CallbackList.Clear();
		m_eventName2CallbackList = null;
	}

	public void RegisterEvent(string eventName, Action<VarList> callback)
	{
		if (!m_eventName2CallbackList.ContainsKey(eventName))
		{
			m_eventName2CallbackList.set_Item(eventName, new List<Action<VarList>>());
		}
		m_eventName2CallbackList.get_Item(eventName).Add(callback);
	}

	public void UnRegisterEvent(string eventName, Action<VarList> callback)
	{
		if (m_eventName2CallbackList.ContainsKey(eventName))
		{
			m_eventName2CallbackList.get_Item(eventName).Remove(callback);
			if (m_eventName2CallbackList.get_Item(eventName).Count == 0)
			{
				m_eventName2CallbackList.Remove(eventName);
			}
		}
	}

	public void DispatchEvent(string eventName, VarList varList = null)
	{
		if (!m_eventName2CallbackList.ContainsKey(eventName))
		{
			return;
		}
		foreach (Action<VarList> item in m_eventName2CallbackList.get_Item(eventName))
		{
			item(varList);
		}
	}
}

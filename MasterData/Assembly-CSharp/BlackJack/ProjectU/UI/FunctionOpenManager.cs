using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FunctionOpenManager : Singleton<FunctionOpenManager>
{
	private Dictionary<string, List<FunctionOpenCompoment>> m_openCmpMap;

	protected override void Init()
	{
		m_openCmpMap = new Dictionary<string, List<FunctionOpenCompoment>>();
	}

	protected override void UnInit()
	{
		m_openCmpMap.Clear();
	}

	public void AddTaskToOpenManager(GameObject _1)
	{
		if (!(_1 == null))
		{
			string name = _1.name;
			List<FunctionOpenCompoment> list = _1.GetComponentsInChildren<FunctionOpenCompoment>(includeInactive: true).ToList();
			if (!m_openCmpMap.ContainsKey(name) && list.Count > 0)
			{
				m_openCmpMap.Add(name, list);
			}
			RefreshUI(name);
		}
	}

	public void DelTaskFromOpenManager(GameObject _1)
	{
		if (!(_1 == null))
		{
			string name = _1.name;
			if (m_openCmpMap.ContainsKey(name))
			{
				m_openCmpMap.Remove(name);
			}
		}
	}

	public void RefreshUI(string _1)
	{
		if (!m_openCmpMap.ContainsKey(_1))
		{
			return;
		}
		foreach (FunctionOpenCompoment item in m_openCmpMap.get_Item(_1))
		{
			item.RefreshUI();
		}
	}

	public void RefreshGroup(GameObject _1)
	{
		if (!(_1 == null))
		{
			FunctionOpenCompoment[] componentsInChildren = _1.GetComponentsInChildren<FunctionOpenCompoment>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].RefreshUI();
			}
		}
	}

	public void RefreshAllUI()
	{
		if (m_openCmpMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<FunctionOpenCompoment>> item in m_openCmpMap)
		{
			RefreshUI(item.Key);
		}
	}
}

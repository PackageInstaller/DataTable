using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class UIModulesUnlockMgr
{
	private Dictionary<string, BaseUIModulesUnlock> m_dicModuleUnlocks;

	public Dictionary<string, BaseUIModulesUnlock> DicModuleUnlocks => m_dicModuleUnlocks;

	public UIModulesUnlockMgr()
	{
		m_dicModuleUnlocks = new Dictionary<string, BaseUIModulesUnlock>();
	}

	public void Register(string moduleName, BaseUIModulesUnlock script)
	{
		if (!m_dicModuleUnlocks.ContainsKey(moduleName))
		{
			m_dicModuleUnlocks.Add(moduleName, script);
		}
	}

	public bool IsModuleUnlocked(string moduleName)
	{
		if (!m_dicModuleUnlocks.ContainsKey(moduleName))
		{
			return true;
		}
		return m_dicModuleUnlocks.get_Item(moduleName).isUnlocked;
	}

	public UIModuleOptions GetModuleOptions(string moduleName)
	{
		if (!m_dicModuleUnlocks.ContainsKey(moduleName))
		{
			return null;
		}
		return m_dicModuleUnlocks.get_Item(moduleName).dynamicOptions;
	}

	public void Destroy()
	{
		foreach (KeyValuePair<string, BaseUIModulesUnlock> dicModuleUnlock in m_dicModuleUnlocks)
		{
			dicModuleUnlock.Value.Destroy();
		}
		m_dicModuleUnlocks.Clear();
	}
}

using System.Collections.Generic;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleConfigMap
{
	private Dictionary<string, UISubModuleCfg> m_configMap = new Dictionary<string, UISubModuleCfg>();

	public void InitLuaConfig(LuaTable table)
	{
	}

	public UISubModuleCfg GetSubModuleConfig(string uiName)
	{
		if (!m_configMap.TryGetValue(uiName, out var value))
		{
			value = GetLuaSubModuleConfig(uiName);
			m_configMap.Add(uiName, value);
		}
		return value;
	}

	public UISubModuleCfg GetLuaSubModuleConfig(string uiName)
	{
		if (!SubUISubModuleCfg.moduleCfg.ContainsKey(uiName))
		{
			return default;
		}
		return SubUISubModuleCfg.moduleCfg.get_Item(uiName);
	}
}

using System.Collections.Generic;
using Lens.Framework.Managers;
using XLua;

namespace Azur.Gameplay.UI;

public class ShortCutInputMap
{
	private Dictionary<string, ShortCutInputMapUnit> m_inputMap = new Dictionary<string, ShortCutInputMapUnit>();

	public void InitLuaConfig(LuaTable table)
	{
	}

	public ShortCutInputMapUnit GetInputMap(string pageName)
	{
		if (!m_inputMap.TryGetValue(pageName, out var value))
		{
			value = GetLuaInputMap(pageName);
			m_inputMap.Add(pageName, value);
		}
		return value;
	}

	public ShortCutInputMapUnit GetLuaInputMap(string uiName)
	{
		if (!SubUISubModuleCfg.inputMap.ContainsKey(uiName))
		{
			return new ShortCutInputMapUnit
			{
				mapType = EInputMapType.DefaultUIInputMap,
				enableUI = true
			};
		}
		return SubUISubModuleCfg.inputMap.get_Item(uiName);
	}
}

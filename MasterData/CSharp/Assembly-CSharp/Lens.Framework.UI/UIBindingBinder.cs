using UnityEngine;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(UIBinding))]
public class UIBindingBinder : BinderBase
{
	public enum AttributeType
	{
		UIBinding = 10200
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			UIBinding a = mono as UIBinding;
			if (linkerType == 10200 && value is LuaTable luaTable)
			{
				luaTable.Get<LuaFunction>("setUIBinding")?.Action(luaTable, a);
			}
		}
	}
}

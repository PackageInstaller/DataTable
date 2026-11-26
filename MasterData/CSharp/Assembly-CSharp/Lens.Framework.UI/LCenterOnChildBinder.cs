using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LCenterOnChild))]
public class LCenterOnChildBinder : BinderBase
{
	public enum AttributeType
	{
		bindList = 10011,
		onIndexChange = 20103,
		scrollDuration = 30006
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LCenterOnChild lCenterOnChild = mono as LCenterOnChild;
			if (linkerType == 30006)
			{
				lCenterOnChild.scrollDuration = value;
			}
		}
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			LCenterOnChild obj = mono as LCenterOnChild;
			obj.luaTable = value as LuaTable;
			obj.ReloadData();
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LCenterOnChild lCenterOnChild = mono as LCenterOnChild;
			if (linkerType == 20103)
			{
				lCenterOnChild.onIndexChange.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LCenterOnChild lCenterOnChild = mono as LCenterOnChild;
			if (linkerType == 20103)
			{
				lCenterOnChild.onIndexChange.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LCenterOnChild).onIndexChange.RemoveAllListeners();
		}
	}
}

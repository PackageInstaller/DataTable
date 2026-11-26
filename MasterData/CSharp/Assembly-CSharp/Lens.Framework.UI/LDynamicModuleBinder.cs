using System;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LDynamicModule))]
public class LDynamicModuleBinder : BinderBase
{
	public enum AttributeType
	{
		moduleName = 10005,
		enabled = 20003,
		bindModule = 30011,
		oldModuleHideDelay = 40006,
		onActivateModule = 50104
	}

	public override void SetString(UnityEngine.Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LDynamicModule lDynamicModule = mono as LDynamicModule;
			if (linkerType == 10005)
			{
				lDynamicModule.SetCurrentModule(value);
			}
		}
	}

	public override void SetSingle(UnityEngine.Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LDynamicModule lDynamicModule = mono as LDynamicModule;
			if (linkerType == 40006)
			{
				lDynamicModule.SetOldModuleDelay(value);
			}
		}
	}

	public override void SetSystemObject(UnityEngine.Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (mono == null)
		{
			return;
		}
		LDynamicModule lDynamicModule = mono as LDynamicModule;
		if (!lDynamicModule || linkerType != 30011)
		{
			return;
		}
		LuaTable luaTable = value as LuaTable;
		string value2 = null;
		string moduleName = null;
		string assetName = null;
		bool autoHideOthers = true;
		if (luaTable != null)
		{
			value2 = luaTable.Get<string>("type");
			moduleName = luaTable.Get<string>("moduleKey");
			assetName = luaTable.Get<string>("assetName");
			if (luaTable.ContainsKey("autoHideOthers"))
			{
				autoHideOthers = luaTable.Get<bool>("autoHideOthers");
			}
		}
		if (!string.IsNullOrEmpty(value2))
		{
			lDynamicModule.SetLuaTable(luaTable);
		}
		else
		{
			lDynamicModule.SetCurrentModule(moduleName, assetName, autoHideOthers);
		}
	}

	public override void SetBoolean(UnityEngine.Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LDynamicModule lDynamicModule = mono as LDynamicModule;
			if (linkerType == 20003)
			{
				lDynamicModule.enabled = value;
			}
		}
	}

	public override void SetActionString(UnityEngine.Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LDynamicModule lDynamicModule = mono as LDynamicModule;
			if (linkerType == 50104)
			{
				lDynamicModule.onActivateModule = (UnityAction<string>)Delegate.Combine(lDynamicModule.onActivateModule, action);
			}
		}
	}

	public override void RemoveAllAction(UnityEngine.Object mono)
	{
		base.RemoveAllAction(mono);
		(mono as LDynamicModule).onActivateModule = null;
	}
}

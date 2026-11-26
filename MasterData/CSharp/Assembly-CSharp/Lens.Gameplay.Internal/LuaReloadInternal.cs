using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Lens.Framework.Managers;
using LuaReload;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Internal;

public class LuaReloadInternal : IInternal
{
	void IInternal.Inject()
	{
		byte[] array = null;
		using (FileStream fileStream = new FileStream(Path.Combine(Application.dataPath, "Scripts/Framework/Tools/LuaReload/Lua/reload.lua"), FileMode.Open, FileAccess.Read))
		{
			array = new byte[fileStream.Length];
			fileStream.Read(array, 0, (int)fileStream.Length);
		}
		LuaManager.DoString(Encoding.UTF8.GetString(array));
	}

	bool IInternal.IsLuaStarted()
	{
		return LuaManager.IsLuaStarted();
	}

	void IInternal.ToReload(string tableName, string funcName, string luaFolder, List<string> modifys, string luaVersion)
	{
		using LuaTable luaTable = LuaManager.GetTable(tableName);
		if (luaTable == null)
		{
			throw new InvalidOperationException("Lua table not found: " + tableName);
		}
		using LuaFunction luaFunction = luaTable.Get<LuaFunction>(funcName);
		if (luaFunction == null)
		{
			throw new InvalidOperationException("Lua reload function not found: " + tableName + "." + funcName);
		}
		object[] array = luaFunction.Call(luaFolder, modifys, luaVersion);
		if (array == null || array.Length < 1 || !(array[0] is bool) || !(bool)array[0])
		{
			string text = ((array != null && array.Length >= 3) ? (array[2] as string) : null);
			throw new InvalidOperationException(string.IsNullOrEmpty(text) ? "Lua Reload failed" : text);
		}
	}
}

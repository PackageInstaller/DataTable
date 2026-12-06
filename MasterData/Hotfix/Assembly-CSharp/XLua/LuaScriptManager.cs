using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace XLua;

public class LuaScriptManager : IDisposable
{
	public const string CHUNKNAME = "VGLUA";

	private Dictionary<string, LuaTable> _luaScripts = new Dictionary<string, LuaTable>();

	public static string GetLuaContent(string path, bool encry)
	{
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(path);
		if (textAsset == null)
		{
			Debug.LogError("illegal lua path: " + path);
			return string.Empty;
		}
		if (encry)
		{
			byte[] bytes = Misc.XorBuf(textAsset.bytes, textAsset.bytes.Length, "GiduP4AguhtXMEqm");
			return Encoding.UTF8.GetString(bytes);
		}
		return textAsset.text;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<string, LuaTable> luaScript in _luaScripts)
		{
			luaScript.Value.Dispose();
		}
	}

	public LuaTable GetTable(string lua, bool encry)
	{
		if (!_luaScripts.TryGetValue(lua, out var value))
		{
			LuaTable luaTable = Singleton<LuaEnv>.Get().NewTable();
			luaTable.Set("__index", Singleton<LuaEnv>.Get().Global);
			value = Singleton<LuaEnv>.Get().NewTable();
			value.SetMetaTable(luaTable);
			luaTable.Dispose();
			string luaContent = GetLuaContent(lua, encry);
			Singleton<LuaEnv>.Get().DoString(luaContent, "VGLUA", value);
			_luaScripts.set_Item(lua, value);
		}
		return value;
	}

	private LuaScriptManager()
	{
	}
}

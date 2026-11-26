using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Cysharp.Text;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace XLua;

public static class LuaStatistics
{
	public static bool doRequireCheck = false;

	public static float totolRequire = 0f;

	public static Dictionary<string, float> requireNameToSize = new Dictionary<string, float>();

	public static void SetRequireSize(string name, float size)
	{
		if (!requireNameToSize.ContainsKey(name))
		{
			requireNameToSize.set_Item(name, size);
			totolRequire += size;
		}
	}

	public static bool ShouldCheck(string name)
	{
		if (doRequireCheck)
		{
			return !requireNameToSize.ContainsKey(name);
		}
		return false;
	}

	public static string GetRequireSize(bool toFile)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int arg = 0;
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		if (luaEnv != null)
		{
			luaEnv.FullGc();
			arg = luaEnv.Memory;
		}
		stringBuilder.AppendLine("name, size (KB)");
		stringBuilder.AppendLine(ZString.Format("lua memory, {0}", arg));
		stringBuilder.AppendLine(ZString.Format("total require, {0}", (int)totolRequire));
		foreach (KeyValuePair<string, float> item in requireNameToSize.OrderByDescending((KeyValuePair<string, float> kv) => kv.Value).Take(100))
		{
			stringBuilder.AppendLine(ZString.Format("{0}, {1}", item.Key, (int)item.Value));
		}
		if (toFile)
		{
			string text = Path.Combine(Application.persistentDataPath, "LuaMemory");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(text, "Require_" + DateTime.Now.ToString("MMdd_HHmmss") + ".csv"), FileMode.Create, FileAccess.Write, FileShare.None));
			streamWriter.Write(stringBuilder.ToString());
		}
		return stringBuilder.ToString();
	}

	public static string GetUIClassInstances(bool hideAlive)
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		if (luaEnv == null)
		{
			return string.Empty;
		}
		return luaEnv.Global.Get<LuaTable>("G_UIBase").DoFunc<bool, string>("printInstances", hideAlive);
	}
}

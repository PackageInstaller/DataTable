using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Tools.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldToolsUtilityBattleDebugLuaUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleDebugLuaUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "SaveDebugLua", _m_SaveDebugLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLuaExists", _m_IsLuaExists_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExportToLua", _m_ExportToLua_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				BattleDebugLuaUtility o = new BattleDebugLuaUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Tools.Utility.BattleDebugLuaUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveDebugLua_xlua_st_(IntPtr L)
	{
		try
		{
			List<BattleEnemyConfigData> data = (List<BattleEnemyConfigData>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<BattleEnemyConfigData>));
			string file = Lua.lua_tostring(L, 2);
			string path = Lua.lua_tostring(L, 3);
			BattleDebugLuaUtility.SaveDebugLua(data, file, path);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLuaExists_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleDebugLuaUtility.IsLuaExists(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExportToLua_xlua_st_(IntPtr L)
	{
		try
		{
			string content = Lua.lua_tostring(L, 1);
			string fileName = Lua.lua_tostring(L, 2);
			string path = Lua.lua_tostring(L, 3);
			BattleDebugLuaUtility.ExportToLua(content, fileName, path);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

using System;
using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleLuaConfigWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaConfig);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 2, 1);
		Utils.RegisterFunc(L, -2, "DCombatManager", _g_get_DCombatManager);
		Utils.RegisterFunc(L, -2, "combat_luawrap", _g_get_combat_luawrap);
		Utils.RegisterFunc(L, -1, "combat_luawrap", _s_set_combat_luawrap);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "GameLogic.GameModules.CombatModule.LuaConfig does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DCombatManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LuaConfig.DCombatManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combat_luawrap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LuaConfig.combat_luawrap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_combat_luawrap(IntPtr L)
	{
		try
		{
			LuaConfig.combat_luawrap = (List<Type>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<Type>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

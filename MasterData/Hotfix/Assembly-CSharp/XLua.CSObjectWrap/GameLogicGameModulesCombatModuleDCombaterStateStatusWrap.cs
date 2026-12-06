using System;
using GameLogic.GameModules.CombatModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleDCombaterStateStatusWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DCombaterStateStatus);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 2, 0);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "Type", _g_get_Type);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (Lua.lua_gettop(L) == 1)
			{
				DCombaterStateStatus o = new DCombaterStateStatus();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombaterStateStatus constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateStatus dCombaterStateStatus = (DCombaterStateStatus)objectTranslator.FastGetCSObj(L, 1);
			float deltaTime_ori = (float)Lua.lua_tonumber(L, 2);
			float deltaTime_scaled = (float)Lua.lua_tonumber(L, 3);
			DCombatDefine.State state = dCombaterStateStatus.Update(deltaTime_ori, deltaTime_scaled);
			objectTranslator.Push(L, state);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Priority(IntPtr L)
	{
		try
		{
			DCombaterStateStatus dCombaterStateStatus = (DCombaterStateStatus)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombaterStateStatus.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Type(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateStatus dCombaterStateStatus = (DCombaterStateStatus)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterStateStatus.Type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

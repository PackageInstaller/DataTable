using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersGlobalParamManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GlobalParamManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 2, 1);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "worldLevel", _g_get_worldLevel);
		Utils.RegisterFunc(L, -2, "mapIdWorldLvDic", _g_get_mapIdWorldLvDic);
		Utils.RegisterFunc(L, -1, "mapIdWorldLvDic", _s_set_mapIdWorldLvDic);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "SetWorldLevel", _m_SetWorldLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMapIdWorldLvDic", _m_SetMapIdWorldLvDic_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldLevel", _m_GetWorldLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldLvByMapId", _m_GetWorldLvByMapId_xlua_st_);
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
				GlobalParamManager o = new GlobalParamManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.GlobalParamManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldLevel_xlua_st_(IntPtr L)
	{
		try
		{
			GlobalParamManager.SetWorldLevel(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMapIdWorldLvDic_xlua_st_(IntPtr L)
	{
		try
		{
			int mapId = LuaRef.xlua_tointeger(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			GlobalParamManager.SetMapIdWorldLvDic(mapId, level);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldLevel_xlua_st_(IntPtr L)
	{
		try
		{
			int worldLevel = GlobalParamManager.GetWorldLevel();
			LuaRef.xlua_pushinteger(L, worldLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldLvByMapId_xlua_st_(IntPtr L)
	{
		try
		{
			int worldLvByMapId = GlobalParamManager.GetWorldLvByMapId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, worldLvByMapId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GlobalParamManager globalParamManager = (GlobalParamManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<GlobalParamManager>.Options>(L, 2))
			{
				Singleton<GlobalParamManager>.Options options = (Singleton<GlobalParamManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<GlobalParamManager>.Options));
				globalParamManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				globalParamManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.GlobalParamManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((GlobalParamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldLevel(IntPtr L)
	{
		try
		{
			GlobalParamManager globalParamManager = (GlobalParamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, globalParamManager.worldLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mapIdWorldLvDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GlobalParamManager globalParamManager = (GlobalParamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, globalParamManager.mapIdWorldLvDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mapIdWorldLvDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((GlobalParamManager)objectTranslator.FastGetCSObj(L, 1)).mapIdWorldLvDic = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

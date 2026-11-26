using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIWildBuffBuildStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WildBuffBuildStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 0, 0);
		Utils.RegisterFunc(L, -3, "SyncData", _m_SyncData);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "GetBuildDataByGuid", _m_GetBuildDataByGuid);
		Utils.RegisterFunc(L, -3, "OnIsHadBuildByWorldMapId", _m_OnIsHadBuildByWorldMapId);
		Utils.RegisterFunc(L, -3, "OnIsHadBuildByCollectId", _m_OnIsHadBuildByCollectId);
		Utils.RegisterFunc(L, -3, "OnGetInitBuffBuildIdByCollectId", _m_OnGetInitBuffBuildIdByCollectId);
		Utils.RegisterFunc(L, -3, "OnGetBuffBuildIdByCollectId", _m_OnGetBuffBuildIdByCollectId);
		Utils.RegisterFunc(L, -3, "OnGetBuffBuildIdByWorldMapId", _m_OnGetBuffBuildIdByWorldMapId);
		Utils.RegisterFunc(L, -3, "OnGetHadBuildBuffBuildIdList", _m_OnGetHadBuildBuffBuildIdList);
		Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				WildBuffBuildStore o = new WildBuffBuildStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.WildBuffBuildStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<WildBuffBuildStore>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)objectTranslator.FastGetCSObj(L, 1);
				int buildGuid = LuaRef.xlua_tointeger(L, 2);
				LuaRef.lua_pushboolean(L, value: true);
				objectTranslator.Push(L, wildBuffBuildStore[buildGuid]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		LuaRef.lua_pushboolean(L, value: false);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)objectTranslator.FastGetCSObj(L, 1);
			SCHomeSync homeData = (SCHomeSync)objectTranslator.GetObject(L, 2, typeof(SCHomeSync));
			wildBuffBuildStore.SyncData(homeData);
			return 0;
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
			((WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildDataByGuid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)objectTranslator.FastGetCSObj(L, 1);
			int guid = LuaRef.xlua_tointeger(L, 2);
			WildBuffBuildData buildDataByGuid = wildBuffBuildStore.GetBuildDataByGuid(guid);
			objectTranslator.Push(L, buildDataByGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadBuildByWorldMapId(IntPtr L)
	{
		try
		{
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = wildBuffBuildStore.OnIsHadBuildByWorldMapId(worldMapId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadBuildByCollectId(IntPtr L)
	{
		try
		{
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectId = LuaRef.xlua_tointeger(L, 2);
			bool value = wildBuffBuildStore.OnIsHadBuildByCollectId(collectId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetInitBuffBuildIdByCollectId(IntPtr L)
	{
		try
		{
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectId = LuaRef.xlua_tointeger(L, 2);
			int value = wildBuffBuildStore.OnGetInitBuffBuildIdByCollectId(collectId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBuffBuildIdByCollectId(IntPtr L)
	{
		try
		{
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectId = LuaRef.xlua_tointeger(L, 2);
			int value = wildBuffBuildStore.OnGetBuffBuildIdByCollectId(collectId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBuffBuildIdByWorldMapId(IntPtr L)
	{
		try
		{
			WildBuffBuildStore wildBuffBuildStore = (WildBuffBuildStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			int value = wildBuffBuildStore.OnGetBuffBuildIdByWorldMapId(worldMapId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHadBuildBuffBuildIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> o = ((WildBuffBuildStore)objectTranslator.FastGetCSObj(L, 1)).OnGetHadBuildBuffBuildIdList();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

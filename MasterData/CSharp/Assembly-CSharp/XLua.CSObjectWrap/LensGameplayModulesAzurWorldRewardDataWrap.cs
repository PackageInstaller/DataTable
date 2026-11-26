using System;
using Lens.Gameplay.Modules.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurWorldRewardDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldRewardData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 8, 8);
		Utils.RegisterFunc(L, -3, "Reset2Cache", _m_Reset2Cache);
		Utils.RegisterFunc(L, -2, "cacheFlag", _g_get_cacheFlag);
		Utils.RegisterFunc(L, -2, "itemId", _g_get_itemId);
		Utils.RegisterFunc(L, -2, "itemType", _g_get_itemType);
		Utils.RegisterFunc(L, -2, "itemNum", _g_get_itemNum);
		Utils.RegisterFunc(L, -2, "deadTime", _g_get_deadTime);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "collect", _g_get_collect);
		Utils.RegisterFunc(L, -2, "ext", _g_get_ext);
		Utils.RegisterFunc(L, -1, "cacheFlag", _s_set_cacheFlag);
		Utils.RegisterFunc(L, -1, "itemId", _s_set_itemId);
		Utils.RegisterFunc(L, -1, "itemType", _s_set_itemType);
		Utils.RegisterFunc(L, -1, "itemNum", _s_set_itemNum);
		Utils.RegisterFunc(L, -1, "deadTime", _s_set_deadTime);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "collect", _s_set_collect);
		Utils.RegisterFunc(L, -1, "ext", _s_set_ext);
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
			if (LuaRef.lua_gettop(L) == 1)
			{
				WorldRewardData o = new WorldRewardData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldRewardData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset2Cache(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset2Cache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cacheFlag(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, worldRewardData.cacheFlag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemId(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldRewardData.itemId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemType(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldRewardData.itemType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemNum(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldRewardData.itemNum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deadTime(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldRewardData.deadTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, worldRewardData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collect(IntPtr L)
	{
		try
		{
			WorldRewardData worldRewardData = (WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, worldRewardData.collect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldRewardData worldRewardData = (WorldRewardData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldRewardData.ext);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cacheFlag(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cacheFlag = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemId(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemType(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemNum(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemNum = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deadTime(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deadTime = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collect(IntPtr L)
	{
		try
		{
			((WorldRewardData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).collect = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldRewardData)objectTranslator.FastGetCSObj(L, 1)).ext = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

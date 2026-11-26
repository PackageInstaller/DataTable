using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIAchievementItemDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AchievementItemData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 9, 9);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "achievementId", _g_get_achievementId);
		Utils.RegisterFunc(L, -2, "groupId", _g_get_groupId);
		Utils.RegisterFunc(L, -2, "isReward", _g_get_isReward);
		Utils.RegisterFunc(L, -2, "count", _g_get_count);
		Utils.RegisterFunc(L, -2, "finishTime", _g_get_finishTime);
		Utils.RegisterFunc(L, -2, "subAchIds", _g_get_subAchIds);
		Utils.RegisterFunc(L, -2, "subAchFiniTimes", _g_get_subAchFiniTimes);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "achievementId", _s_set_achievementId);
		Utils.RegisterFunc(L, -1, "groupId", _s_set_groupId);
		Utils.RegisterFunc(L, -1, "isReward", _s_set_isReward);
		Utils.RegisterFunc(L, -1, "count", _s_set_count);
		Utils.RegisterFunc(L, -1, "finishTime", _s_set_finishTime);
		Utils.RegisterFunc(L, -1, "subAchIds", _s_set_subAchIds);
		Utils.RegisterFunc(L, -1, "subAchFiniTimes", _s_set_subAchFiniTimes);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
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
				AchievementItemData o = new AchievementItemData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AchievementItemData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, achievementItemData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_achievementId(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, achievementItemData.achievementId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groupId(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, achievementItemData.groupId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isReward(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, achievementItemData.isReward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_count(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementItemData achievementItemData = (AchievementItemData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, achievementItemData.count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_finishTime(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, achievementItemData.finishTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subAchIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementItemData achievementItemData = (AchievementItemData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, achievementItemData.subAchIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subAchFiniTimes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementItemData achievementItemData = (AchievementItemData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, achievementItemData.subAchFiniTimes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			AchievementItemData achievementItemData = (AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, achievementItemData.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_achievementId(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).achievementId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groupId(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groupId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isReward(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isReward = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_count(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AchievementItemData)objectTranslator.FastGetCSObj(L, 1)).count = (int[])objectTranslator.GetObject(L, 2, typeof(int[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_finishTime(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).finishTime = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subAchIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AchievementItemData)objectTranslator.FastGetCSObj(L, 1)).subAchIds = (int[])objectTranslator.GetObject(L, 2, typeof(int[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subAchFiniTimes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AchievementItemData)objectTranslator.FastGetCSObj(L, 1)).subAchFiniTimes = (long[])objectTranslator.GetObject(L, 2, typeof(long[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((AchievementItemData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

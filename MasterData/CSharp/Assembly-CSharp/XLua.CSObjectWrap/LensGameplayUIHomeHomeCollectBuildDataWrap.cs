using System;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeCollectBuildDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeCollectBuildData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 10, 0);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -3, "CanReceiveReward", _m_CanReceiveReward);
		Utils.RegisterFunc(L, -3, "OnSetBuildId", _m_OnSetBuildId);
		Utils.RegisterFunc(L, -3, "GetRemainWorkingTime", _m_GetRemainWorkingTime);
		Utils.RegisterFunc(L, -3, "GetCollectRewardExp", _m_GetCollectRewardExp);
		Utils.RegisterFunc(L, -2, "BuildId", _g_get_BuildId);
		Utils.RegisterFunc(L, -2, "BuildGuid", _g_get_BuildGuid);
		Utils.RegisterFunc(L, -2, "HomeCollectionId", _g_get_HomeCollectionId);
		Utils.RegisterFunc(L, -2, "StartTime", _g_get_StartTime);
		Utils.RegisterFunc(L, -2, "PetGuid", _g_get_PetGuid);
		Utils.RegisterFunc(L, -2, "GroupId", _g_get_GroupId);
		Utils.RegisterFunc(L, -2, "BuildLevel", _g_get_BuildLevel);
		Utils.RegisterFunc(L, -2, "CollectItemList", _g_get_CollectItemList);
		Utils.RegisterFunc(L, -2, "IsWorking", _g_get_IsWorking);
		Utils.RegisterFunc(L, -2, "RevenueTime", _g_get_RevenueTime);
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
				HomeCollectBuildData o = new HomeCollectBuildData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeCollectBuildData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Populate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)objectTranslator.FastGetCSObj(L, 1);
			WorldMapHomeBuild buildData = (WorldMapHomeBuild)objectTranslator.GetObject(L, 2, typeof(WorldMapHomeBuild));
			homeCollectBuildData.Populate(buildData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanReceiveReward(IntPtr L)
	{
		try
		{
			bool value = ((HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanReceiveReward();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetBuildId(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildId = LuaRef.xlua_tointeger(L, 2);
			homeCollectBuildData.OnSetBuildId(buildId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRemainWorkingTime(IntPtr L)
	{
		try
		{
			double remainWorkingTime = ((HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRemainWorkingTime();
			LuaRef.lua_pushnumber(L, remainWorkingTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectRewardExp(IntPtr L)
	{
		try
		{
			int collectRewardExp = ((HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCollectRewardExp();
			LuaRef.xlua_pushinteger(L, collectRewardExp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildId(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.BuildId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildGuid(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeCollectBuildData.BuildGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeCollectionId(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.HomeCollectionId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StartTime(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.StartTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetGuid(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, homeCollectBuildData.PetGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GroupId(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.GroupId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildLevel(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.BuildLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CollectItemList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeCollectBuildData.CollectItemList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsWorking(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeCollectBuildData.IsWorking);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RevenueTime(IntPtr L)
	{
		try
		{
			HomeCollectBuildData homeCollectBuildData = (HomeCollectBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeCollectBuildData.RevenueTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

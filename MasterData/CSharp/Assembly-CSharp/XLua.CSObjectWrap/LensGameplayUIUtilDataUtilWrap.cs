using System;
using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUtilDataUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DataUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 16, 0, 0);
		Utils.RegisterFunc(L, -4, "GetUuid2FightObjType", _m_GetUuid2FightObjType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUuid2ConfigId", _m_GetUuid2ConfigId_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnHandleShowReward", _m_OnHandleShowReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnHandleShowRewardWithShowType", _m_OnHandleShowRewardWithShowType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUuid2PlayerId", _m_GetUuid2PlayerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseLuaServerRewardConfig", _m_ParseLuaServerRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseLuaRewardConfig", _m_ParseLuaRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseRewardConfig", _m_ParseRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseRangeRewardConfig", _m_ParseRangeRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseSimpleRewardConfig", _m_ParseSimpleRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseDropRewardConfig", _m_ParseDropRewardConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildingCount", _m_GetBuildingCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBasicCountByHomeLevel", _m_GetBasicCountByHomeLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomeCollectionWorkingLimit", _m_GetHomeCollectionWorkingLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetStationedWorkingLimit", _m_GetPetStationedWorkingLimit_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.UI.Util.DataUtil does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUuid2FightObjType_xlua_st_(IntPtr L)
	{
		try
		{
			int uuid2FightObjType = DataUtil.GetUuid2FightObjType(LuaRef.lua_touint64(L, 1));
			LuaRef.xlua_pushinteger(L, uuid2FightObjType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUuid2ConfigId_xlua_st_(IntPtr L)
	{
		try
		{
			int uuid2ConfigId = DataUtil.GetUuid2ConfigId(LuaRef.lua_touint64(L, 1));
			LuaRef.xlua_pushinteger(L, uuid2ConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHandleShowReward_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int errCode = LuaRef.xlua_tointeger(L, 1);
			object o = objectTranslator.GetObject(L, 2, typeof(object));
			DataUtil.OnHandleShowReward(errCode, o);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHandleShowRewardWithShowType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int errCode = LuaRef.xlua_tointeger(L, 1);
			object o = objectTranslator.GetObject(L, 2, typeof(object));
			int showType = LuaRef.xlua_tointeger(L, 3);
			DataUtil.OnHandleShowRewardWithShowType(errCode, o, showType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUuid2PlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			long uuid2PlayerId = DataUtil.GetUuid2PlayerId(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushint64(L, uuid2PlayerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseLuaServerRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TTABLE))
			{
				LuaTable rewards = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool needSort = LuaRef.lua_toboolean(L, 2);
				LuaTable orders = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
				List<Lens.Gameplay.UI.CommonItem> o = DataUtil.ParseLuaServerRewardConfig(rewards, needSort, orders);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LuaTable rewards2 = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool needSort2 = LuaRef.lua_toboolean(L, 2);
				List<Lens.Gameplay.UI.CommonItem> o2 = DataUtil.ParseLuaServerRewardConfig(rewards2, needSort2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE))
			{
				List<Lens.Gameplay.UI.CommonItem> o3 = DataUtil.ParseLuaServerRewardConfig((LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable)));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataUtil.ParseLuaServerRewardConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseLuaRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				LuaTable rewards = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool needSort = LuaRef.lua_toboolean(L, 2);
				LuaTable orders = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
				bool needCombine = LuaRef.lua_toboolean(L, 4);
				List<Lens.Gameplay.UI.CommonItem> o = DataUtil.ParseLuaRewardConfig(rewards, needSort, orders, needCombine);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TTABLE))
			{
				LuaTable rewards2 = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool needSort2 = LuaRef.lua_toboolean(L, 2);
				LuaTable orders2 = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
				List<Lens.Gameplay.UI.CommonItem> o2 = DataUtil.ParseLuaRewardConfig(rewards2, needSort2, orders2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LuaTable rewards3 = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool needSort3 = LuaRef.lua_toboolean(L, 2);
				List<Lens.Gameplay.UI.CommonItem> o3 = DataUtil.ParseLuaRewardConfig(rewards3, needSort3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE))
			{
				List<Lens.Gameplay.UI.CommonItem> o4 = DataUtil.ParseLuaRewardConfig((LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable)));
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataUtil.ParseLuaRewardConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string rewardstr = Lua.lua_tostring(L, 1);
				bool needSort = LuaRef.lua_toboolean(L, 2);
				string orderRwdStr = Lua.lua_tostring(L, 3);
				List<RewardData> o = DataUtil.ParseRewardConfig(rewardstr, needSort, orderRwdStr);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string rewardstr2 = Lua.lua_tostring(L, 1);
				bool needSort2 = LuaRef.lua_toboolean(L, 2);
				List<RewardData> o2 = DataUtil.ParseRewardConfig(rewardstr2, needSort2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				List<RewardData> o3 = DataUtil.ParseRewardConfig(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<List<Protocal.Cs.CommonItem>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<RewardData>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				List<Protocal.Cs.CommonItem> listRewards = (List<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Protocal.Cs.CommonItem>));
				bool needSort3 = LuaRef.lua_toboolean(L, 2);
				List<RewardData> listOrder = (List<RewardData>)objectTranslator.GetObject(L, 3, typeof(List<RewardData>));
				bool needCombine = LuaRef.lua_toboolean(L, 4);
				List<Lens.Gameplay.UI.CommonItem> o4 = DataUtil.ParseRewardConfig(listRewards, needSort3, listOrder, needCombine);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<List<Protocal.Cs.CommonItem>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<RewardData>>(L, 3))
			{
				List<Protocal.Cs.CommonItem> listRewards2 = (List<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Protocal.Cs.CommonItem>));
				bool needSort4 = LuaRef.lua_toboolean(L, 2);
				List<RewardData> listOrder2 = (List<RewardData>)objectTranslator.GetObject(L, 3, typeof(List<RewardData>));
				List<Lens.Gameplay.UI.CommonItem> o5 = DataUtil.ParseRewardConfig(listRewards2, needSort4, listOrder2);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<List<Protocal.Cs.CommonItem>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				List<Protocal.Cs.CommonItem> listRewards3 = (List<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Protocal.Cs.CommonItem>));
				bool needSort5 = LuaRef.lua_toboolean(L, 2);
				List<Lens.Gameplay.UI.CommonItem> o6 = DataUtil.ParseRewardConfig(listRewards3, needSort5);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<List<Protocal.Cs.CommonItem>>(L, 1))
			{
				List<Lens.Gameplay.UI.CommonItem> o7 = DataUtil.ParseRewardConfig((List<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Protocal.Cs.CommonItem>)));
				objectTranslator.Push(L, o7);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataUtil.ParseRewardConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseRangeRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<RangeRewardData> o = DataUtil.ParseRangeRewardConfig(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseSimpleRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<RewardData> o = DataUtil.ParseSimpleRewardConfig(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseDropRewardConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<RewardData> o = DataUtil.ParseDropRewardConfig(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingCount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				int buildingCount = DataUtil.GetBuildingCount(LuaRef.xlua_tointeger(L, 1));
				LuaRef.xlua_pushinteger(L, buildingCount);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EHomeBuildGroupType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EHomeBuildGroupType v);
				int buildingCount2 = DataUtil.GetBuildingCount(v);
				LuaRef.xlua_pushinteger(L, buildingCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataUtil.GetBuildingCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBasicCountByHomeLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EHomeLevelPropertyType v);
			int basicCountByHomeLevel = DataUtil.GetBasicCountByHomeLevel(v);
			LuaRef.xlua_pushinteger(L, basicCountByHomeLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeCollectionWorkingLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int homeCollectionWorkingLimit = DataUtil.GetHomeCollectionWorkingLimit();
			LuaRef.xlua_pushinteger(L, homeCollectionWorkingLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetStationedWorkingLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int petStationedWorkingLimit = DataUtil.GetPetStationedWorkingLimit();
			LuaRef.xlua_pushinteger(L, petStationedWorkingLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

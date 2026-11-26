using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeBuildCropDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeBuildCropData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 16, 16);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -3, "GetSeedTable", _m_GetSeedTable);
		Utils.RegisterFunc(L, -3, "GetObjId", _m_GetObjId);
		Utils.RegisterFunc(L, -3, "GetState", _m_GetState);
		Utils.RegisterFunc(L, -3, "GetStateInt", _m_GetStateInt);
		Utils.RegisterFunc(L, -3, "Req_Plant", _m_Req_Plant);
		Utils.RegisterFunc(L, -3, "Req_Water", _m_Req_Water);
		Utils.RegisterFunc(L, -3, "Req_StopWater", _m_Req_StopWater);
		Utils.RegisterFunc(L, -3, "Req_Harvest", _m_Req_Harvest);
		Utils.RegisterFunc(L, -3, "Req_Delete", _m_Req_Delete);
		Utils.RegisterFunc(L, -2, "oldSeedId", _g_get_oldSeedId);
		Utils.RegisterFunc(L, -2, "seedId", _g_get_seedId);
		Utils.RegisterFunc(L, -2, "tdHomeSeeds", _g_get_tdHomeSeeds);
		Utils.RegisterFunc(L, -2, "state", _g_get_state);
		Utils.RegisterFunc(L, -2, "stateStartTime", _g_get_stateStartTime);
		Utils.RegisterFunc(L, -2, "waterNum", _g_get_waterNum);
		Utils.RegisterFunc(L, -2, "waterMax", _g_get_waterMax);
		Utils.RegisterFunc(L, -2, "finishTime", _g_get_finishTime);
		Utils.RegisterFunc(L, -2, "petGuid", _g_get_petGuid);
		Utils.RegisterFunc(L, -2, "isPlayerWatering", _g_get_isPlayerWatering);
		Utils.RegisterFunc(L, -2, "parent", _g_get_parent);
		Utils.RegisterFunc(L, -2, "growTime", _g_get_growTime);
		Utils.RegisterFunc(L, -2, "preTime", _g_get_preTime);
		Utils.RegisterFunc(L, -2, "isFixed", _g_get_isFixed);
		Utils.RegisterFunc(L, -2, "homeBuildCropTreeData", _g_get_homeBuildCropTreeData);
		Utils.RegisterFunc(L, -2, "homeBuildCropNxNData", _g_get_homeBuildCropNxNData);
		Utils.RegisterFunc(L, -1, "oldSeedId", _s_set_oldSeedId);
		Utils.RegisterFunc(L, -1, "seedId", _s_set_seedId);
		Utils.RegisterFunc(L, -1, "tdHomeSeeds", _s_set_tdHomeSeeds);
		Utils.RegisterFunc(L, -1, "state", _s_set_state);
		Utils.RegisterFunc(L, -1, "stateStartTime", _s_set_stateStartTime);
		Utils.RegisterFunc(L, -1, "waterNum", _s_set_waterNum);
		Utils.RegisterFunc(L, -1, "waterMax", _s_set_waterMax);
		Utils.RegisterFunc(L, -1, "finishTime", _s_set_finishTime);
		Utils.RegisterFunc(L, -1, "petGuid", _s_set_petGuid);
		Utils.RegisterFunc(L, -1, "isPlayerWatering", _s_set_isPlayerWatering);
		Utils.RegisterFunc(L, -1, "parent", _s_set_parent);
		Utils.RegisterFunc(L, -1, "growTime", _s_set_growTime);
		Utils.RegisterFunc(L, -1, "preTime", _s_set_preTime);
		Utils.RegisterFunc(L, -1, "isFixed", _s_set_isFixed);
		Utils.RegisterFunc(L, -1, "homeBuildCropTreeData", _s_set_homeBuildCropTreeData);
		Utils.RegisterFunc(L, -1, "homeBuildCropNxNData", _s_set_homeBuildCropNxNData);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<HomeBuildData>(L, 2))
			{
				HomeBuildCropData o = new HomeBuildCropData((HomeBuildData)objectTranslator.GetObject(L, 2, typeof(HomeBuildData)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildCropData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Populate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			WorldMapBuildCrop data = (WorldMapBuildCrop)objectTranslator.GetObject(L, 2, typeof(WorldMapBuildCrop));
			homeBuildCropData.Populate(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSeedTable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDHomeSeeds seedTable = ((HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1)).GetSeedTable();
			objectTranslator.Push(L, seedTable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObjId(IntPtr L)
	{
		try
		{
			int objId = ((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetObjId();
			LuaRef.xlua_pushinteger(L, objId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeCropState state = ((HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1)).GetState();
			objectTranslator.Push(L, state);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateInt(IntPtr L)
	{
		try
		{
			int stateInt = ((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetStateInt();
			LuaRef.xlua_pushinteger(L, stateInt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_Plant(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<List<uint>>(L, 4))
			{
				uint seedId = LuaRef.xlua_touint(L, 2);
				bool isPet = LuaRef.lua_toboolean(L, 3);
				List<uint> followerBuildGuidList = (List<uint>)objectTranslator.GetObject(L, 4, typeof(List<uint>));
				homeBuildCropData.Req_Plant(seedId, isPet, followerBuildGuidList);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				uint seedId2 = LuaRef.xlua_touint(L, 2);
				bool isPet2 = LuaRef.lua_toboolean(L, 3);
				homeBuildCropData.Req_Plant(seedId2, isPet2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint seedId3 = LuaRef.xlua_touint(L, 2);
				homeBuildCropData.Req_Plant(seedId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildCropData.Req_Plant!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_Water(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isPet = LuaRef.lua_toboolean(L, 2);
				homeBuildCropData.Req_Water(isPet);
				return 0;
			}
			if (num == 1)
			{
				homeBuildCropData.Req_Water();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildCropData.Req_Water!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_StopWater(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Req_StopWater();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_Harvest(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				bool isPet = LuaRef.lua_toboolean(L, 3);
				homeBuildCropData.Req_Harvest(callback, isPet);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				homeBuildCropData.Req_Harvest(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildCropData.Req_Harvest!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_Delete(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				homeBuildCropData.Req_Delete(callback);
				return 0;
			}
			if (num == 1)
			{
				homeBuildCropData.Req_Delete();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildCropData.Req_Delete!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_oldSeedId(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.oldSeedId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_seedId(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.seedId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tdHomeSeeds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildCropData.tdHomeSeeds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildCropData.state);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateStartTime(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.stateStartTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterNum(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.waterNum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterMax(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.waterMax);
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
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.finishTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petGuid(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.petGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPlayerWatering(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeBuildCropData.isPlayerWatering);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildCropData.parent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_growTime(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.growTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preTime(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildCropData.preTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFixed(IntPtr L)
	{
		try
		{
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeBuildCropData.isFixed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeBuildCropTreeData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildCropData.homeBuildCropTreeData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeBuildCropNxNData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildCropData.homeBuildCropNxNData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_oldSeedId(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).oldSeedId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_seedId(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).seedId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tdHomeSeeds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDHomeSeeds v);
			homeBuildCropData.tdHomeSeeds = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCropData homeBuildCropData = (HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeCropState v);
			homeBuildCropData.state = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateStartTime(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stateStartTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waterNum(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waterNum = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waterMax(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waterMax = LuaRef.xlua_touint(L, 2);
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
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).finishTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petGuid(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petGuid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPlayerWatering(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPlayerWatering = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1)).parent = (HomeBuildData)objectTranslator.GetObject(L, 2, typeof(HomeBuildData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_growTime(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).growTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_preTime(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFixed(IntPtr L)
	{
		try
		{
			((HomeBuildCropData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFixed = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_homeBuildCropTreeData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1)).homeBuildCropTreeData = (HomeBuildCropTreeData)objectTranslator.GetObject(L, 2, typeof(HomeBuildCropTreeData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_homeBuildCropNxNData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildCropData)objectTranslator.FastGetCSObj(L, 1)).homeBuildCropNxNData = (HomeBuildCropNxNData)objectTranslator.GetObject(L, 2, typeof(HomeBuildCropNxNData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

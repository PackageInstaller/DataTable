using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 58, 15, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "RegisterEvent", _m_RegisterEvent);
		Utils.RegisterFunc(L, -3, "UnregisterEvent", _m_UnregisterEvent);
		Utils.RegisterFunc(L, -3, "GetHomeStoreProductData", _m_GetHomeStoreProductData);
		Utils.RegisterFunc(L, -3, "SyncServerHomeSettings", _m_SyncServerHomeSettings);
		Utils.RegisterFunc(L, -3, "SaveCustomData", _m_SaveCustomData);
		Utils.RegisterFunc(L, -3, "TryGetCustomData", _m_TryGetCustomData);
		Utils.RegisterFunc(L, -3, "GetHadNumWithProductQueueByProductId", _m_GetHadNumWithProductQueueByProductId);
		Utils.RegisterFunc(L, -3, "GetElementUpperLimit", _m_GetElementUpperLimit);
		Utils.RegisterFunc(L, -3, "OnSCHome_6102", _m_OnSCHome_6102);
		Utils.RegisterFunc(L, -3, "GetRanchData", _m_GetRanchData);
		Utils.RegisterFunc(L, -3, "ReqRanchStoredRewards", _m_ReqRanchStoredRewards);
		Utils.RegisterFunc(L, -3, "ReqSetProductPet", _m_ReqSetProductPet);
		Utils.RegisterFunc(L, -3, "ReqSetGatherPet", _m_ReqSetGatherPet);
		Utils.RegisterFunc(L, -3, "Req_PickRanchDrop", _m_Req_PickRanchDrop);
		Utils.RegisterFunc(L, -3, "Req_ExitHome", _m_Req_ExitHome);
		Utils.RegisterFunc(L, -3, "Req_ExitDorm", _m_Req_ExitDorm);
		Utils.RegisterFunc(L, -3, "Req_PickRanchDropByPet", _m_Req_PickRanchDropByPet);
		Utils.RegisterFunc(L, -3, "GetHomeBagBuildData", _m_GetHomeBagBuildData);
		Utils.RegisterFunc(L, -3, "IsRanchCanReward", _m_IsRanchCanReward);
		Utils.RegisterFunc(L, -3, "SyncHomeBuild", _m_SyncHomeBuild);
		Utils.RegisterFunc(L, -3, "GetRecentProductData", _m_GetRecentProductData);
		Utils.RegisterFunc(L, -3, "GetBuildDatas", _m_GetBuildDatas);
		Utils.RegisterFunc(L, -3, "GetAllBuildCropState", _m_GetAllBuildCropState);
		Utils.RegisterFunc(L, -3, "GetBuildData", _m_GetBuildData);
		Utils.RegisterFunc(L, -3, "GetBuildDataWithDel", _m_GetBuildDataWithDel);
		Utils.RegisterFunc(L, -3, "GetMaxLvBuildIdByGroup", _m_GetMaxLvBuildIdByGroup);
		Utils.RegisterFunc(L, -3, "RefreshHomeHubData", _m_RefreshHomeHubData);
		Utils.RegisterFunc(L, -3, "GetHomeHubWorkingBuildingInfoListByTabType", _m_GetHomeHubWorkingBuildingInfoListByTabType);
		Utils.RegisterFunc(L, -3, "GetHomeHubStationedPetGuidList", _m_GetHomeHubStationedPetGuidList);
		Utils.RegisterFunc(L, -3, "ReqPetStationHomeHub", _m_ReqPetStationHomeHub);
		Utils.RegisterFunc(L, -3, "ReqPetExitHomeHub", _m_ReqPetExitHomeHub);
		Utils.RegisterFunc(L, -3, "ReqChangeHomeHubBuildingPos", _m_ReqChangeHomeHubBuildingPos);
		Utils.RegisterFunc(L, -3, "GetAllRewardInHomeCenter", _m_GetAllRewardInHomeCenter);
		Utils.RegisterFunc(L, -3, "GetAllExpHomeCenterReward", _m_GetAllExpHomeCenterReward);
		Utils.RegisterFunc(L, -3, "QueryCanReceiveAnyRewardInHomeCenter", _m_QueryCanReceiveAnyRewardInHomeCenter);
		Utils.RegisterFunc(L, -3, "ReqReceiveAllBuildingDataInHomeCenter", _m_ReqReceiveAllBuildingDataInHomeCenter);
		Utils.RegisterFunc(L, -3, "GetBuildNumOfPlow", _m_GetBuildNumOfPlow);
		Utils.RegisterFunc(L, -3, "GetBuildNumById", _m_GetBuildNumById);
		Utils.RegisterFunc(L, -3, "GetAllBuildGuidByGroupId", _m_GetAllBuildGuidByGroupId);
		Utils.RegisterFunc(L, -3, "GetBuildCountByGroupId", _m_GetBuildCountByGroupId);
		Utils.RegisterFunc(L, -3, "GetAllBuildGuidByBuildType", _m_GetAllBuildGuidByBuildType);
		Utils.RegisterFunc(L, -3, "IsBuildingCountOutLimit", _m_IsBuildingCountOutLimit);
		Utils.RegisterFunc(L, -3, "OnCheckPlayerIsInDorm", _m_OnCheckPlayerIsInDorm);
		Utils.RegisterFunc(L, -3, "OnCheckPlayerIsInDormFLSF", _m_OnCheckPlayerIsInDormFLSF);
		Utils.RegisterFunc(L, -3, "OnCheckPlayerIsInDormById", _m_OnCheckPlayerIsInDormById);
		Utils.RegisterFunc(L, -3, "OnCheckHadPlayerInDormByBuildGuid", _m_OnCheckHadPlayerInDormByBuildGuid);
		Utils.RegisterFunc(L, -3, "GetBeltTotalMaxNum", _m_GetBeltTotalMaxNum);
		Utils.RegisterFunc(L, -3, "GetBeltTotalNum", _m_GetBeltTotalNum);
		Utils.RegisterFunc(L, -3, "GetBeltMaxPage", _m_GetBeltMaxPage);
		Utils.RegisterFunc(L, -3, "GetLineGridNum", _m_GetLineGridNum);
		Utils.RegisterFunc(L, -3, "GetBeltPage", _m_GetBeltPage);
		Utils.RegisterFunc(L, -3, "SetBeltPage", _m_SetBeltPage);
		Utils.RegisterFunc(L, -3, "GetBeltItems", _m_GetBeltItems);
		Utils.RegisterFunc(L, -3, "CloneBeltItems", _m_CloneBeltItems);
		Utils.RegisterFunc(L, -3, "ReqChangeBelt", _m_ReqChangeBelt);
		Utils.RegisterFunc(L, -3, "GetAllHomeBagBuildData", _m_GetAllHomeBagBuildData);
		Utils.RegisterFunc(L, -2, "WorldCollectModule", _g_get_WorldCollectModule);
		Utils.RegisterFunc(L, -2, "HomeCollectModule", _g_get_HomeCollectModule);
		Utils.RegisterFunc(L, -2, "HomeTreeModule", _g_get_HomeTreeModule);
		Utils.RegisterFunc(L, -2, "ParticleStoreModule", _g_get_ParticleStoreModule);
		Utils.RegisterFunc(L, -2, "ExchangeModule", _g_get_ExchangeModule);
		Utils.RegisterFunc(L, -2, "OrderModule", _g_get_OrderModule);
		Utils.RegisterFunc(L, -2, "satietyModule", _g_get_satietyModule);
		Utils.RegisterFunc(L, -2, "LevelModule", _g_get_LevelModule);
		Utils.RegisterFunc(L, -2, "cropModule", _g_get_cropModule);
		Utils.RegisterFunc(L, -2, "ProductModule", _g_get_ProductModule);
		Utils.RegisterFunc(L, -2, "accessoryModule", _g_get_accessoryModule);
		Utils.RegisterFunc(L, -2, "HomeBuffModule", _g_get_HomeBuffModule);
		Utils.RegisterFunc(L, -2, "HomeRanchDataDic", _g_get_HomeRanchDataDic);
		Utils.RegisterFunc(L, -2, "HomeHubStationedPetGuidReadOnlyList", _g_get_HomeHubStationedPetGuidReadOnlyList);
		Utils.RegisterFunc(L, -2, "IsHomeStoreDatasInit", _g_get_IsHomeStoreDatasInit);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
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
				HomeStore o = new HomeStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore store = HomeStore.GetStore();
			objectTranslator.Push(L, store);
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
			((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
			homeStore.RegisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
			homeStore.UnregisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeStoreProductData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreProductData homeStoreProductData = ((HomeStore)objectTranslator.FastGetCSObj(L, 1)).GetHomeStoreProductData();
			objectTranslator.Push(L, homeStoreProductData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncServerHomeSettings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			GameClientSetting setting = (GameClientSetting)objectTranslator.GetObject(L, 2, typeof(GameClientSetting));
			homeStore.SyncServerHomeSettings(setting);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveCustomData(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			string value = Lua.lua_tostring(L, 3);
			homeStore.SaveCustomData(key, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCustomData(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string key = Lua.lua_tostring(L, 2);
				string defaultValue = Lua.lua_tostring(L, 3);
				string str = homeStore.TryGetCustomData(key, defaultValue);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string key2 = Lua.lua_tostring(L, 2);
				string str2 = homeStore.TryGetCustomData(key2);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore.TryGetCustomData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHadNumWithProductQueueByProductId(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int productId = LuaRef.xlua_tointeger(L, 2);
			int hadNumWithProductQueueByProductId = homeStore.GetHadNumWithProductQueueByProductId(productId);
			LuaRef.xlua_pushinteger(L, hadNumWithProductQueueByProductId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElementUpperLimit(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int etype = LuaRef.xlua_tointeger(L, 2);
			int elementUpperLimit = homeStore.GetElementUpperLimit(etype);
			LuaRef.xlua_pushinteger(L, elementUpperLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSCHome_6102(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCHomeSync data = (SCHomeSync)objectTranslator.GetObject(L, 3, typeof(SCHomeSync));
			homeStore.OnSCHome_6102(errorCode, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRanchData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			HomeRanchData ranchData = homeStore.GetRanchData(blockId);
			objectTranslator.Push(L, ranchData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRanchStoredRewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			OnNetMsgCallback cb = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			homeStore.ReqRanchStoredRewards(blockId, cb);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetProductPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			uint slot = LuaRef.xlua_touint(L, 3);
			ulong petGuid = LuaRef.lua_touint64(L, 4);
			OnNetMsgCallback netMsgCallback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
			homeStore.ReqSetProductPet(blockId, slot, petGuid, netMsgCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetGatherPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				uint blockId = LuaRef.xlua_touint(L, 2);
				ulong petGuid = LuaRef.lua_touint64(L, 3);
				OnNetMsgCallback netMsgCallback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				bool isOutHomeHub = LuaRef.lua_toboolean(L, 5);
				homeStore.ReqSetGatherPet(blockId, petGuid, netMsgCallback, isOutHomeHub);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				uint blockId2 = LuaRef.xlua_touint(L, 2);
				ulong petGuid2 = LuaRef.lua_touint64(L, 3);
				OnNetMsgCallback netMsgCallback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				homeStore.ReqSetGatherPet(blockId2, petGuid2, netMsgCallback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore.ReqSetGatherPet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_PickRanchDrop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			uint guid = LuaRef.xlua_touint(L, 3);
			bool isEgg = LuaRef.lua_toboolean(L, 4);
			Action callback = objectTranslator.GetDelegate<Action>(L, 5);
			homeStore.Req_PickRanchDrop(blockId, guid, isEgg, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_ExitHome(IntPtr L)
	{
		try
		{
			((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Req_ExitHome();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_ExitDorm(IntPtr L)
	{
		try
		{
			((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Req_ExitDorm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_PickRanchDropByPet(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			uint guid = LuaRef.xlua_touint(L, 3);
			homeStore.Req_PickRanchDropByPet(blockId, guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBagBuildData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int buildId = LuaRef.xlua_tointeger(L, 2);
			HomeBagBuildData homeBagBuildData = homeStore.GetHomeBagBuildData(buildId);
			objectTranslator.Push(L, homeBagBuildData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRanchCanReward(IntPtr L)
	{
		try
		{
			bool value = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRanchCanReward();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncHomeBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			SCHomeSync data = (SCHomeSync)objectTranslator.GetObject(L, 2, typeof(SCHomeSync));
			homeStore.SyncHomeBuild(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecentProductData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint build_id = LuaRef.xlua_touint(L, 2);
			List<uint> recentProductData = homeStore.GetRecentProductData(build_id);
			objectTranslator.Push(L, recentProductData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, HomeBuildData> buildDatas = ((HomeStore)objectTranslator.FastGetCSObj(L, 1)).GetBuildDatas();
			objectTranslator.Push(L, buildDatas);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBuildCropState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<uint, HomeCropState> stateDict = (Dictionary<uint, HomeCropState>)objectTranslator.GetObject(L, 2, typeof(Dictionary<uint, HomeCropState>));
			homeStore.GetAllBuildCropState(stateDict);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			HomeBuildData buildData = homeStore.GetBuildData(guid);
			objectTranslator.Push(L, buildData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildDataWithDel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			HomeBuildData buildDataWithDel = homeStore.GetBuildDataWithDel(guid);
			objectTranslator.Push(L, buildDataWithDel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxLvBuildIdByGroup(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.xlua_tointeger(L, 2);
			uint maxLvBuildIdByGroup = homeStore.GetMaxLvBuildIdByGroup(num);
			LuaRef.xlua_pushuint(L, maxLvBuildIdByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshHomeHubData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			HomeHub homeHubData = (HomeHub)objectTranslator.GetObject(L, 2, typeof(HomeHub));
			homeStore.RefreshHomeHubData(homeHubData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeHubWorkingBuildingInfoListByTabType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeHubTabType v);
			List<HomeHubWorkingBuildingInfo> homeHubWorkingBuildingInfoListByTabType = homeStore.GetHomeHubWorkingBuildingInfoListByTabType(v);
			objectTranslator.Push(L, homeHubWorkingBuildingInfoListByTabType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeHubStationedPetGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<ulong> homeHubStationedPetGuidList = ((HomeStore)objectTranslator.FastGetCSObj(L, 1)).GetHomeHubStationedPetGuidList();
			objectTranslator.Push(L, homeHubStationedPetGuidList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqPetStationHomeHub(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			OnNetMsgCallback netMsgCallback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			homeStore.ReqPetStationHomeHub(petGuid, netMsgCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqPetExitHomeHub(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			OnNetMsgCallback netMsgCallback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			homeStore.ReqPetExitHomeHub(petGuid, netMsgCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeHomeHubBuildingPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeHubTabType v);
			uint sourcePos = LuaRef.xlua_touint(L, 3);
			uint targetPos = LuaRef.xlua_touint(L, 4);
			homeStore.ReqChangeHomeHubBuildingPos(v, sourcePos, targetPos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllRewardInHomeCenter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			List<Lens.Gameplay.UI.CommonItem> rewards = (List<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 2, typeof(List<Lens.Gameplay.UI.CommonItem>));
			homeStore.GetAllRewardInHomeCenter(rewards);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllExpHomeCenterReward(IntPtr L)
	{
		try
		{
			long allExpHomeCenterReward = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAllExpHomeCenterReward();
			LuaRef.lua_pushint64(L, allExpHomeCenterReward);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryCanReceiveAnyRewardInHomeCenter(IntPtr L)
	{
		try
		{
			bool value = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).QueryCanReceiveAnyRewardInHomeCenter();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqReceiveAllBuildingDataInHomeCenter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action sendCallback = objectTranslator.GetDelegate<Action>(L, 2);
				homeStore.ReqReceiveAllBuildingDataInHomeCenter(sendCallback);
				return 0;
			}
			if (num == 1)
			{
				homeStore.ReqReceiveAllBuildingDataInHomeCenter();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore.ReqReceiveAllBuildingDataInHomeCenter!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildNumOfPlow(IntPtr L)
	{
		try
		{
			int buildNumOfPlow = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBuildNumOfPlow();
			LuaRef.xlua_pushinteger(L, buildNumOfPlow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildNumById(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildId = LuaRef.xlua_tointeger(L, 2);
			int buildNumById = homeStore.GetBuildNumById(buildId);
			LuaRef.xlua_pushinteger(L, buildNumById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBuildGuidByGroupId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int buildGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> allBuildGuidByGroupId = homeStore.GetAllBuildGuidByGroupId(buildGroupId);
			objectTranslator.Push(L, allBuildGuidByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildCountByGroupId(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildGroupId = LuaRef.xlua_tointeger(L, 2);
			int buildCountByGroupId = homeStore.GetBuildCountByGroupId(buildGroupId);
			LuaRef.xlua_pushinteger(L, buildCountByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBuildGuidByBuildType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapBuildType v);
			List<int> allBuildGuidByBuildType = homeStore.GetAllBuildGuidByBuildType(v);
			objectTranslator.Push(L, allBuildGuidByBuildType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBuildingCountOutLimit(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint guid = LuaRef.xlua_touint(L, 2);
				bool value = homeStore.IsBuildingCountOutLimit(guid);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = homeStore.IsBuildingCountOutLimit();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore.IsBuildingCountOutLimit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckPlayerIsInDorm(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerGuid = LuaRef.lua_touint64(L, 2);
			bool value = homeStore.OnCheckPlayerIsInDorm(playerGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckPlayerIsInDormFLSF(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerGuid = LuaRef.lua_touint64(L, 2);
			bool value = homeStore.OnCheckPlayerIsInDormFLSF(playerGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckPlayerIsInDormById(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStore.OnCheckPlayerIsInDormById(playerId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckHadPlayerInDormByBuildGuid(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint buildGuid = LuaRef.xlua_touint(L, 2);
			bool value = homeStore.OnCheckHadPlayerInDormByBuildGuid(buildGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBeltTotalMaxNum(IntPtr L)
	{
		try
		{
			int beltTotalMaxNum = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBeltTotalMaxNum();
			LuaRef.xlua_pushinteger(L, beltTotalMaxNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBeltTotalNum(IntPtr L)
	{
		try
		{
			int beltTotalNum = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBeltTotalNum();
			LuaRef.xlua_pushinteger(L, beltTotalNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBeltMaxPage(IntPtr L)
	{
		try
		{
			int beltMaxPage = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBeltMaxPage();
			LuaRef.xlua_pushinteger(L, beltMaxPage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLineGridNum(IntPtr L)
	{
		try
		{
			int lineGridNum = ((HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLineGridNum();
			LuaRef.xlua_pushinteger(L, lineGridNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBeltPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeShortcutBarType v);
			int beltPage = homeStore.GetBeltPage(v);
			LuaRef.xlua_pushinteger(L, beltPage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBeltPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeShortcutBarType v);
			int pageNum = LuaRef.xlua_tointeger(L, 3);
			homeStore.SetBeltPage(v, pageNum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBeltItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeShortcutBarType v);
			int[] beltItems = homeStore.GetBeltItems(v);
			objectTranslator.Push(L, beltItems);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloneBeltItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeShortcutBarType v);
			int[] o = homeStore.CloneBeltItems(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeBelt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<HomeShortcutBarType>(L, 2) && objectTranslator.Assignable<int[]>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 2, out HomeShortcutBarType v);
				int[] list = (int[])objectTranslator.GetObject(L, 3, typeof(int[]));
				Action callback = objectTranslator.GetDelegate<Action>(L, 4);
				homeStore.ReqChangeBelt(v, list, callback);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<HomeShortcutBarType>(L, 2) && objectTranslator.Assignable<int[]>(L, 3))
			{
				objectTranslator.Get(L, 2, out HomeShortcutBarType v2);
				int[] list2 = (int[])objectTranslator.GetObject(L, 3, typeof(int[]));
				homeStore.ReqChangeBelt(v2, list2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStore.ReqChangeBelt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllHomeBagBuildData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyDictionary<int, HomeBagBuildData> allHomeBagBuildData = ((HomeStore)objectTranslator.FastGetCSObj(L, 1)).GetAllHomeBagBuildData();
			objectTranslator.PushAny(L, allHomeBagBuildData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldCollectModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.WorldCollectModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeCollectModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.HomeCollectModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeTreeModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.HomeTreeModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ParticleStoreModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.ParticleStoreModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ExchangeModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.ExchangeModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OrderModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.OrderModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_satietyModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.satietyModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LevelModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.LevelModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.cropModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ProductModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.ProductModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_accessoryModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.accessoryModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeBuffModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.HomeBuffModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeRanchDataDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStore.HomeRanchDataDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeHubStationedPetGuidReadOnlyList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = (HomeStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, homeStore.HomeHubStationedPetGuidReadOnlyList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsHomeStoreDatasInit(IntPtr L)
	{
		try
		{
			HomeStore homeStore = (HomeStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeStore.IsHomeStoreDatasInit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

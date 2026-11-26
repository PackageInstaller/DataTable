using System;
using System.Collections.Generic;
using Azur.Gameplay.MapManager;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeStoreModule_WorldCollectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeStoreModule_WorldCollect);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 33, 0, 0);
		Utils.RegisterFunc(L, -3, "OnInit", _m_OnInit);
		Utils.RegisterFunc(L, -3, "OnSyncHomeStore", _m_OnSyncHomeStore);
		Utils.RegisterFunc(L, -3, "OnClear", _m_OnClear);
		Utils.RegisterFunc(L, -3, "GetAllCollection", _m_GetAllCollection);
		Utils.RegisterFunc(L, -3, "OnGetDataByBuildId", _m_OnGetDataByBuildId);
		Utils.RegisterFunc(L, -3, "OnGetDataByWorldMapId", _m_OnGetDataByWorldMapId);
		Utils.RegisterFunc(L, -3, "OnGetDataByCollectBuildId", _m_OnGetDataByCollectBuildId);
		Utils.RegisterFunc(L, -3, "OnIsHadCollectBuild", _m_OnIsHadCollectBuild);
		Utils.RegisterFunc(L, -3, "OnIsHadCollectBuildByWorldMapId", _m_OnIsHadCollectBuildByWorldMapId);
		Utils.RegisterFunc(L, -3, "OnIsWorkingByCollectBuildId", _m_OnIsWorkingByCollectBuildId);
		Utils.RegisterFunc(L, -3, "OnGetWorkingCollectBuildCount", _m_OnGetWorkingCollectBuildCount);
		Utils.RegisterFunc(L, -3, "OnIsMaxLevelByCollectBuildId", _m_OnIsMaxLevelByCollectBuildId);
		Utils.RegisterFunc(L, -3, "OnGetCurLevelByCollectBuildId", _m_OnGetCurLevelByCollectBuildId);
		Utils.RegisterFunc(L, -3, "OnHadCanReceiveReward", _m_OnHadCanReceiveReward);
		Utils.RegisterFunc(L, -3, "GetAllCollectReward", _m_GetAllCollectReward);
		Utils.RegisterFunc(L, -3, "GetMaxCollectionLimit", _m_GetMaxCollectionLimit);
		Utils.RegisterFunc(L, -3, "GetCollectionStatus", _m_GetCollectionStatus);
		Utils.RegisterFunc(L, -3, "GetCollectCommonItemRewardList", _m_GetCollectCommonItemRewardList);
		Utils.RegisterFunc(L, -3, "GetCollectIdByGuid", _m_GetCollectIdByGuid);
		Utils.RegisterFunc(L, -3, "GetWildBuffBuildObjByScene", _m_GetWildBuffBuildObjByScene);
		Utils.RegisterFunc(L, -3, "GetCollectionObjByScene", _m_GetCollectionObjByScene);
		Utils.RegisterFunc(L, -3, "GetAllObjByScene", _m_GetAllObjByScene);
		Utils.RegisterFunc(L, -3, "GetAffectedHomeCollectionBuildingList", _m_GetAffectedHomeCollectionBuildingList);
		Utils.RegisterFunc(L, -3, "GetBuffDesc", _m_GetBuffDesc);
		Utils.RegisterFunc(L, -3, "GetBuffInfoList", _m_GetBuffInfoList);
		Utils.RegisterFunc(L, -3, "GetBuffInfo", _m_GetBuffInfo);
		Utils.RegisterFunc(L, -3, "GetTotalCountByType", _m_GetTotalCountByType);
		Utils.RegisterFunc(L, -3, "GetUnlockedCountByType", _m_GetUnlockedCountByType);
		Utils.RegisterFunc(L, -3, "IsAreaUnlocked", _m_IsAreaUnlocked);
		Utils.RegisterFunc(L, -3, "GetAllWildCollectionIdByType", _m_GetAllWildCollectionIdByType);
		Utils.RegisterFunc(L, -3, "IsWildCollectionUnlockProduct", _m_IsWildCollectionUnlockProduct);
		Utils.RegisterFunc(L, -3, "GetWildCollectionUnlockProducts", _m_GetWildCollectionUnlockProducts);
		Utils.RegisterFunc(L, -3, "GetWildCollectionProductsByHomeCollectionId", _m_GetWildCollectionProductsByHomeCollectionId);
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
				HomeStoreModule_WorldCollect o = new HomeStoreModule_WorldCollect();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_WorldCollect constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInit(IntPtr L)
	{
		try
		{
			((HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncHomeStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			SCHomeSync data = (SCHomeSync)objectTranslator.GetObject(L, 2, typeof(SCHomeSync));
			homeStoreModule_WorldCollect.OnSyncHomeStore(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnClear(IntPtr L)
	{
		try
		{
			((HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, WorldCollectBuildData> allCollection = ((HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1)).GetAllCollection();
			objectTranslator.Push(L, allCollection);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDataByBuildId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int buildId = LuaRef.xlua_tointeger(L, 2);
			WorldCollectBuildData o = homeStoreModule_WorldCollect.OnGetDataByBuildId(buildId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDataByWorldMapId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			WorldCollectBuildData o = homeStoreModule_WorldCollect.OnGetDataByWorldMapId(worldMapId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDataByCollectBuildId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int collectBuildId = LuaRef.xlua_tointeger(L, 2);
			WorldCollectBuildData o = homeStoreModule_WorldCollect.OnGetDataByCollectBuildId(collectBuildId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadCollectBuild(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectBuildId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.OnIsHadCollectBuild(collectBuildId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadCollectBuildByWorldMapId(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.OnIsHadCollectBuildByWorldMapId(worldMapId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsWorkingByCollectBuildId(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectBuildId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.OnIsWorkingByCollectBuildId(collectBuildId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetWorkingCollectBuildCount(IntPtr L)
	{
		try
		{
			int value = ((HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetWorkingCollectBuildCount();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsMaxLevelByCollectBuildId(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectBuildId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.OnIsMaxLevelByCollectBuildId(collectBuildId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurLevelByCollectBuildId(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectBuildId = LuaRef.xlua_tointeger(L, 2);
			int value = homeStoreModule_WorldCollect.OnGetCurLevelByCollectBuildId(collectBuildId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHadCanReceiveReward(IntPtr L)
	{
		try
		{
			bool value = ((HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnHadCanReceiveReward();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCollectReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			List<Lens.Gameplay.UI.CommonItem> rewards = (List<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 2, typeof(List<Lens.Gameplay.UI.CommonItem>));
			homeStoreModule_WorldCollect.GetAllCollectReward(rewards);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxCollectionLimit(IntPtr L)
	{
		try
		{
			int maxCollectionLimit = ((HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxCollectionLimit();
			LuaRef.xlua_pushinteger(L, maxCollectionLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectionStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int collectionGuid = LuaRef.xlua_tointeger(L, 2);
			MapConst.CollectionStatus collectionStatus = homeStoreModule_WorldCollect.GetCollectionStatus(collectionGuid);
			objectTranslator.Push(L, collectionStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectCommonItemRewardList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int collectionGuid = LuaRef.xlua_tointeger(L, 2);
			List<CollectRewardItem> collectCommonItemRewardList = homeStoreModule_WorldCollect.GetCollectCommonItemRewardList(collectionGuid);
			objectTranslator.Push(L, collectCommonItemRewardList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectIdByGuid(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectGuid = LuaRef.xlua_tointeger(L, 2);
			int collectIdByGuid = homeStoreModule_WorldCollect.GetCollectIdByGuid(collectGuid);
			LuaRef.xlua_pushinteger(L, collectIdByGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildBuffBuildObjByScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, int> wildBuffBuildObjByScene = homeStoreModule_WorldCollect.GetWildBuffBuildObjByScene(sceneId);
			objectTranslator.Push(L, wildBuffBuildObjByScene);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectionObjByScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, int> collectionObjByScene = homeStoreModule_WorldCollect.GetCollectionObjByScene(sceneId);
			objectTranslator.Push(L, collectionObjByScene);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllObjByScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int buildType = LuaRef.xlua_tointeger(L, 3);
			Dictionary<int, int> allObjByScene = homeStoreModule_WorldCollect.GetAllObjByScene(sceneId, buildType);
			objectTranslator.Push(L, allObjByScene);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAffectedHomeCollectionBuildingList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int wildCollectionBuildingId = LuaRef.xlua_tointeger(L, 2);
			List<AffectedHomeBuildingData> affectedHomeCollectionBuildingList = homeStoreModule_WorldCollect.GetAffectedHomeCollectionBuildingList(wildCollectionBuildingId);
			objectTranslator.Push(L, affectedHomeCollectionBuildingList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffDesc(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int homeBuildingCollectionId = LuaRef.xlua_tointeger(L, 2);
			string buffDesc = homeStoreModule_WorldCollect.GetBuffDesc(homeBuildingCollectionId);
			Lua.lua_pushstring(L, buffDesc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int buildingCollectionId = LuaRef.xlua_tointeger(L, 2);
			List<WildCollectionBuffInfo> buffInfoList = homeStoreModule_WorldCollect.GetBuffInfoList(buildingCollectionId);
			objectTranslator.Push(L, buffInfoList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int homeBuffParamsId = LuaRef.xlua_tointeger(L, 2);
			WildCollectionBuffInfo buffInfo = homeStoreModule_WorldCollect.GetBuffInfo(homeBuffParamsId);
			objectTranslator.Push(L, buffInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalCountByType(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int wildType = LuaRef.xlua_tointeger(L, 2);
			int totalCountByType = homeStoreModule_WorldCollect.GetTotalCountByType(wildType);
			LuaRef.xlua_pushinteger(L, totalCountByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUnlockedCountByType(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int wildType = LuaRef.xlua_tointeger(L, 2);
			int unlockedCountByType = homeStoreModule_WorldCollect.GetUnlockedCountByType(wildType);
			LuaRef.xlua_pushinteger(L, unlockedCountByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAreaUnlocked(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int areaId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.IsAreaUnlocked(areaId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllWildCollectionIdByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int wildCollectionType = LuaRef.xlua_tointeger(L, 2);
			List<int> allWildCollectionIdByType = homeStoreModule_WorldCollect.GetAllWildCollectionIdByType(wildCollectionType);
			objectTranslator.Push(L, allWildCollectionIdByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWildCollectionUnlockProduct(IntPtr L)
	{
		try
		{
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildingCollectionId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeStoreModule_WorldCollect.IsWildCollectionUnlockProduct(buildingCollectionId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildCollectionUnlockProducts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int buildingCollectionId = LuaRef.xlua_tointeger(L, 2);
			List<int> wildCollectionUnlockProducts = homeStoreModule_WorldCollect.GetWildCollectionUnlockProducts(buildingCollectionId);
			objectTranslator.Push(L, wildCollectionUnlockProducts);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildCollectionProductsByHomeCollectionId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = (HomeStoreModule_WorldCollect)objectTranslator.FastGetCSObj(L, 1);
			int homeCollectionId = LuaRef.xlua_tointeger(L, 2);
			List<int> unlockProducts = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			List<int> constProducts = (List<int>)objectTranslator.GetObject(L, 4, typeof(List<int>));
			homeStoreModule_WorldCollect.GetWildCollectionProductsByHomeCollectionId(homeCollectionId, unlockProducts, constProducts);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

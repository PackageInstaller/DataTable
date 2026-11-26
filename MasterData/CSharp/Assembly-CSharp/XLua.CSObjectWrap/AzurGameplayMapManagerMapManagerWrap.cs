using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Map;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayMapManagerMapManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MapManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 80, 1, 0);
		Utils.RegisterFunc(L, -3, "getCurNodeTargetTracing", _m_getCurNodeTargetTracing);
		Utils.RegisterFunc(L, -3, "GetMapStore", _m_GetMapStore);
		Utils.RegisterFunc(L, -3, "SetMapEffectVisible", _m_SetMapEffectVisible);
		Utils.RegisterFunc(L, -3, "setMapEffectVisible", _m_setMapEffectVisible);
		Utils.RegisterFunc(L, -3, "GetMapEffectVisible", _m_GetMapEffectVisible);
		Utils.RegisterFunc(L, -3, "getMapEffectVisible", _m_getMapEffectVisible);
		Utils.RegisterFunc(L, -3, "GetVaildSceneId", _m_GetVaildSceneId);
		Utils.RegisterFunc(L, -3, "CreateMapData", _m_CreateMapData);
		Utils.RegisterFunc(L, -3, "createMapData", _m_createMapData);
		Utils.RegisterFunc(L, -3, "CreateMapBuilder", _m_CreateMapBuilder);
		Utils.RegisterFunc(L, -3, "createMapBuilder", _m_createMapBuilder);
		Utils.RegisterFunc(L, -3, "GetMapNodeList", _m_GetMapNodeList);
		Utils.RegisterFunc(L, -3, "GetMapNodeDic", _m_GetMapNodeDic);
		Utils.RegisterFunc(L, -3, "GetMapNodeListByType", _m_GetMapNodeListByType);
		Utils.RegisterFunc(L, -3, "GetAllNpcNode", _m_GetAllNpcNode);
		Utils.RegisterFunc(L, -3, "GetAllTransferNode", _m_GetAllTransferNode);
		Utils.RegisterFunc(L, -3, "GetAllSubTransferNode", _m_GetAllSubTransferNode);
		Utils.RegisterFunc(L, -3, "GetAllCollectionNode", _m_GetAllCollectionNode);
		Utils.RegisterFunc(L, -3, "GetAllTaskNode", _m_GetAllTaskNode);
		Utils.RegisterFunc(L, -3, "GetAllTaskNpcNode", _m_GetAllTaskNpcNode);
		Utils.RegisterFunc(L, -3, "GetAllDynamicDungeonNode", _m_GetAllDynamicDungeonNode);
		Utils.RegisterFunc(L, -3, "GetAllHomeAreaNode", _m_GetAllHomeAreaNode);
		Utils.RegisterFunc(L, -3, "GetAllSpecialPetNode", _m_GetAllSpecialPetNode);
		Utils.RegisterFunc(L, -3, "GetAllHomeTraceNode", _m_GetAllHomeTraceNode);
		Utils.RegisterFunc(L, -3, "GetAllMythicalPetNode", _m_GetAllMythicalPetNode);
		Utils.RegisterFunc(L, -3, "GetAllWildBuffBuildNode", _m_GetAllWildBuffBuildNode);
		Utils.RegisterFunc(L, -3, "GetCurMapTrackKiboNode", _m_GetCurMapTrackKiboNode);
		Utils.RegisterFunc(L, -3, "CheckCanTraceCollection", _m_CheckCanTraceCollection);
		Utils.RegisterFunc(L, -3, "checkCanTrace", _m_checkCanTrace);
		Utils.RegisterFunc(L, -3, "ShowCollectionCannotTraceTips", _m_ShowCollectionCannotTraceTips);
		Utils.RegisterFunc(L, -3, "canNotTraceTips", _m_canNotTraceTips);
		Utils.RegisterFunc(L, -3, "GetCurMapCollectionItemNode", _m_GetCurMapCollectionItemNode);
		Utils.RegisterFunc(L, -3, "GetAllAbbysNode", _m_GetAllAbbysNode);
		Utils.RegisterFunc(L, -3, "GetAllKiboDuelNode", _m_GetAllKiboDuelNode);
		Utils.RegisterFunc(L, -3, "GetAllFxEffectNode", _m_GetAllFxEffectNode);
		Utils.RegisterFunc(L, -3, "GetIsAreaTransferUnlock", _m_GetIsAreaTransferUnlock);
		Utils.RegisterFunc(L, -3, "GetIsLockMap", _m_GetIsLockMap);
		Utils.RegisterFunc(L, -3, "RefreshIsLockMap", _m_RefreshIsLockMap);
		Utils.RegisterFunc(L, -3, "CheckIsNoMaskNode", _m_CheckIsNoMaskNode);
		Utils.RegisterFunc(L, -3, "GetMapNodeObj", _m_GetMapNodeObj);
		Utils.RegisterFunc(L, -3, "RecycleMapNodeObj", _m_RecycleMapNodeObj);
		Utils.RegisterFunc(L, -3, "CheckMapPlayableIdFinish", _m_CheckMapPlayableIdFinish);
		Utils.RegisterFunc(L, -3, "CheckMapObjectComplete", _m_CheckMapObjectComplete);
		Utils.RegisterFunc(L, -3, "GetCanTelePortNodeEnum", _m_GetCanTelePortNodeEnum);
		Utils.RegisterFunc(L, -3, "GetSelfNodeList", _m_GetSelfNodeList);
		Utils.RegisterFunc(L, -3, "GetVoidTransferNode", _m_GetVoidTransferNode);
		Utils.RegisterFunc(L, -3, "GetMainBorthNode", _m_GetMainBorthNode);
		Utils.RegisterFunc(L, -3, "SetEnableMark", _m_SetEnableMark);
		Utils.RegisterFunc(L, -3, "GetEnableMark", _m_GetEnableMark);
		Utils.RegisterFunc(L, -3, "SandwichClose", _m_SandwichClose);
		Utils.RegisterFunc(L, -3, "filterMarkRewardParse", _m_filterMarkRewardParse);
		Utils.RegisterFunc(L, -3, "getPetCatalogMapNodeDic", _m_getPetCatalogMapNodeDic);
		Utils.RegisterFunc(L, -3, "checkIfBoss", _m_checkIfBoss);
		Utils.RegisterFunc(L, -3, "CheckIsTargetKiboAlive", _m_CheckIsTargetKiboAlive);
		Utils.RegisterFunc(L, -3, "getNextTrackKiboNode", _m_getNextTrackKiboNode);
		Utils.RegisterFunc(L, -3, "getCurTrackKiboNode", _m_getCurTrackKiboNode);
		Utils.RegisterFunc(L, -3, "getCurKiBoHabitatNode", _m_getCurKiBoHabitatNode);
		Utils.RegisterFunc(L, -3, "trackBoki", _m_trackBoki);
		Utils.RegisterFunc(L, -3, "TrackKibo", _m_TrackKibo);
		Utils.RegisterFunc(L, -3, "TrackKiboBigWorld", _m_TrackKiboBigWorld);
		Utils.RegisterFunc(L, -3, "GetCurTrackExploreNode", _m_GetCurTrackExploreNode);
		Utils.RegisterFunc(L, -3, "GetNearestChallengeExploreNode", _m_GetNearestChallengeExploreNode);
		Utils.RegisterFunc(L, -3, "BuildBattleExploreTraceMapNode", _m_BuildBattleExploreTraceMapNode);
		Utils.RegisterFunc(L, -3, "IsUnLockBossNodeByID", _m_IsUnLockBossNodeByID);
		Utils.RegisterFunc(L, -3, "CheckPointIsUnlock", _m_CheckPointIsUnlock);
		Utils.RegisterFunc(L, -3, "IsTransferBoss", _m_IsTransferBoss);
		Utils.RegisterFunc(L, -3, "GetEntriesByMapId", _m_GetEntriesByMapId);
		Utils.RegisterFunc(L, -3, "Req_worldMapMarkDel", _m_Req_worldMapMarkDel);
		Utils.RegisterFunc(L, -3, "Req_worldMapMarkAdd", _m_Req_worldMapMarkAdd);
		Utils.RegisterFunc(L, -3, "Req_worldMapMarkTraceDel", _m_Req_worldMapMarkTraceDel);
		Utils.RegisterFunc(L, -3, "Req_worldMapMarkTracePointSet", _m_Req_worldMapMarkTracePointSet);
		Utils.RegisterFunc(L, -3, "RegisterNetListener", _m_RegisterNetListener);
		Utils.RegisterFunc(L, -3, "Rsp_syncWorldMapMarkTraceDel", _m_Rsp_syncWorldMapMarkTraceDel);
		Utils.RegisterFunc(L, -3, "CreateMapNode", _m_CreateMapNode);
		Utils.RegisterFunc(L, -3, "GetMapAreaMask", _m_GetMapAreaMask);
		Utils.RegisterFunc(L, -3, "GetMapAreaBlockList", _m_GetMapAreaBlockList);
		Utils.RegisterFunc(L, -3, "GetMiniAreaBlockList", _m_GetMiniAreaBlockList);
		Utils.RegisterFunc(L, -3, "GetAllSceneBorderTransferNode", _m_GetAllSceneBorderTransferNode);
		Utils.RegisterFunc(L, -3, "GetMapAreaBoundary", _m_GetMapAreaBoundary);
		Utils.RegisterFunc(L, -3, "InitConstData", _m_InitConstData);
		Utils.RegisterFunc(L, -2, "mapStore", _g_get_mapStore);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "sqrDistance2", _m_sqrDistance2_xlua_st_);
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
				MapManager o = new MapManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurNodeTargetTracing(IntPtr L)
	{
		try
		{
			((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getCurNodeTargetTracing();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapStore mapStore = ((MapManager)objectTranslator.FastGetCSObj(L, 1)).GetMapStore();
			objectTranslator.Push(L, mapStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMapEffectVisible(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int effectId = LuaRef.xlua_tointeger(L, 2);
			bool visible = LuaRef.lua_toboolean(L, 3);
			mapManager.SetMapEffectVisible(effectId, visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setMapEffectVisible(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int effectId = LuaRef.xlua_tointeger(L, 2);
			bool visible = LuaRef.lua_toboolean(L, 3);
			mapManager.setMapEffectVisible(effectId, visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapEffectVisible(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int effectId = LuaRef.xlua_tointeger(L, 2);
			bool mapEffectVisible = mapManager.GetMapEffectVisible(effectId);
			LuaRef.lua_pushboolean(L, mapEffectVisible);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getMapEffectVisible(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int effectId = LuaRef.xlua_tointeger(L, 2);
			bool mapEffectVisible = mapManager.getMapEffectVisible(effectId);
			LuaRef.lua_pushboolean(L, mapEffectVisible);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVaildSceneId(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int vaildSceneId = mapManager.GetVaildSceneId(sceneId);
			LuaRef.xlua_pushinteger(L, vaildSceneId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMapData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int areaId = LuaRef.xlua_tointeger(L, 2);
				bool isMini = LuaRef.lua_toboolean(L, 3);
				MapBuilderData o = mapManager.CreateMapData(areaId, isMini);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int areaId2 = LuaRef.xlua_tointeger(L, 2);
				MapBuilderData o2 = mapManager.CreateMapData(areaId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.CreateMapData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_createMapData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int areaId = LuaRef.xlua_tointeger(L, 2);
				MapBuilderData o = mapManager.createMapData(areaId);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int areaId2 = LuaRef.xlua_tointeger(L, 2);
				bool isMini = LuaRef.lua_toboolean(L, 3);
				MapBuilderData o2 = mapManager.createMapData(areaId2, isMini);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				int areaId3 = LuaRef.xlua_tointeger(L, 2);
				bool isMini2 = LuaRef.lua_toboolean(L, 3);
				object sizeArg = objectTranslator.GetObject(L, 4, typeof(object));
				MapBuilderData o3 = mapManager.createMapData(areaId3, isMini2, sizeArg);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.createMapData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMapBuilder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			MapBuilderData mapBuilderData = (MapBuilderData)objectTranslator.GetObject(L, 2, typeof(MapBuilderData));
			MapBuilder o = mapManager.CreateMapBuilder(mapBuilderData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_createMapBuilder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			MapBuilderData mapBuilderData = (MapBuilderData)objectTranslator.GetObject(L, 2, typeof(MapBuilderData));
			MapBuilder o = mapManager.createMapBuilder(mapBuilderData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapNodeList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Dictionary<mapSievingType, int>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				Dictionary<mapSievingType, int> filterNode = (Dictionary<mapSievingType, int>)objectTranslator.GetObject(L, 3, typeof(Dictionary<mapSievingType, int>));
				bool isBigMap = LuaRef.lua_toboolean(L, 4);
				List<MapNodeBase> mapNodeList = mapManager.GetMapNodeList(sceneId, filterNode, isBigMap);
				objectTranslator.Push(L, mapNodeList);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Dictionary<mapSievingType, int>>(L, 3))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				Dictionary<mapSievingType, int> filterNode2 = (Dictionary<mapSievingType, int>)objectTranslator.GetObject(L, 3, typeof(Dictionary<mapSievingType, int>));
				List<MapNodeBase> mapNodeList2 = mapManager.GetMapNodeList(sceneId2, filterNode2);
				objectTranslator.Push(L, mapNodeList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapNodeList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapNodeDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				Dictionary<mapSievingType, List<MapNodeBase>> mapNodeDic = mapManager.GetMapNodeDic(sceneId, isBigMap);
				objectTranslator.Push(L, mapNodeDic);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				Dictionary<mapSievingType, List<MapNodeBase>> mapNodeDic2 = mapManager.GetMapNodeDic(sceneId2);
				objectTranslator.Push(L, mapNodeDic2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapNodeDic!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapNodeListByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<mapSievingType>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out mapSievingType v);
				bool isBigMap = LuaRef.lua_toboolean(L, 4);
				List<MapNodeBase> mapNodeListByType = mapManager.GetMapNodeListByType(sceneId, v, isBigMap);
				objectTranslator.Push(L, mapNodeListByType);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<mapSievingType>(L, 3))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out mapSievingType v2);
				List<MapNodeBase> mapNodeListByType2 = mapManager.GetMapNodeListByType(sceneId2, v2);
				objectTranslator.Push(L, mapNodeListByType2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapNodeListByType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllNpcNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allNpcNode = mapManager.GetAllNpcNode(sceneId, isBigMap);
				objectTranslator.Push(L, allNpcNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allNpcNode2 = mapManager.GetAllNpcNode(sceneId2);
				objectTranslator.Push(L, allNpcNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllNpcNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTransferNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allTransferNode = mapManager.GetAllTransferNode(sceneId, isBigMap);
				objectTranslator.Push(L, allTransferNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allTransferNode2 = mapManager.GetAllTransferNode(sceneId2);
				objectTranslator.Push(L, allTransferNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllTransferNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllSubTransferNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allSubTransferNode = mapManager.GetAllSubTransferNode(sceneId, isBigMap);
				objectTranslator.Push(L, allSubTransferNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allSubTransferNode2 = mapManager.GetAllSubTransferNode(sceneId2);
				objectTranslator.Push(L, allSubTransferNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllSubTransferNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCollectionNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allCollectionNode = mapManager.GetAllCollectionNode(sceneId, isBigMap);
				objectTranslator.Push(L, allCollectionNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allCollectionNode2 = mapManager.GetAllCollectionNode(sceneId2);
				objectTranslator.Push(L, allCollectionNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllCollectionNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTaskNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allTaskNode = mapManager.GetAllTaskNode(sceneId, isBigMap);
				objectTranslator.Push(L, allTaskNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allTaskNode2 = mapManager.GetAllTaskNode(sceneId2);
				objectTranslator.Push(L, allTaskNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllTaskNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTaskNpcNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allTaskNpcNode = mapManager.GetAllTaskNpcNode(sceneId, isBigMap);
				objectTranslator.Push(L, allTaskNpcNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allTaskNpcNode2 = mapManager.GetAllTaskNpcNode(sceneId2);
				objectTranslator.Push(L, allTaskNpcNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllTaskNpcNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllDynamicDungeonNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allDynamicDungeonNode = mapManager.GetAllDynamicDungeonNode(sceneId, isBigMap);
				objectTranslator.Push(L, allDynamicDungeonNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allDynamicDungeonNode2 = mapManager.GetAllDynamicDungeonNode(sceneId2);
				objectTranslator.Push(L, allDynamicDungeonNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllDynamicDungeonNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllHomeAreaNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allHomeAreaNode = mapManager.GetAllHomeAreaNode(sceneId, isBigMap);
				objectTranslator.Push(L, allHomeAreaNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allHomeAreaNode2 = mapManager.GetAllHomeAreaNode(sceneId2);
				objectTranslator.Push(L, allHomeAreaNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllHomeAreaNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllSpecialPetNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allSpecialPetNode = mapManager.GetAllSpecialPetNode(sceneId, isBigMap);
				objectTranslator.Push(L, allSpecialPetNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allSpecialPetNode2 = mapManager.GetAllSpecialPetNode(sceneId2);
				objectTranslator.Push(L, allSpecialPetNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllSpecialPetNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllHomeTraceNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allHomeTraceNode = mapManager.GetAllHomeTraceNode(sceneId, isBigMap);
				objectTranslator.Push(L, allHomeTraceNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allHomeTraceNode2 = mapManager.GetAllHomeTraceNode(sceneId2);
				objectTranslator.Push(L, allHomeTraceNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllHomeTraceNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllMythicalPetNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allMythicalPetNode = mapManager.GetAllMythicalPetNode(sceneId, isBigMap);
				objectTranslator.Push(L, allMythicalPetNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allMythicalPetNode2 = mapManager.GetAllMythicalPetNode(sceneId2);
				objectTranslator.Push(L, allMythicalPetNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllMythicalPetNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllWildBuffBuildNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allWildBuffBuildNode = mapManager.GetAllWildBuffBuildNode(sceneId, isBigMap);
				objectTranslator.Push(L, allWildBuffBuildNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allWildBuffBuildNode2 = mapManager.GetAllWildBuffBuildNode(sceneId2);
				objectTranslator.Push(L, allWildBuffBuildNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllWildBuffBuildNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurMapTrackKiboNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> curMapTrackKiboNode = mapManager.GetCurMapTrackKiboNode(sceneId, isBigMap);
				objectTranslator.Push(L, curMapTrackKiboNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> curMapTrackKiboNode2 = mapManager.GetCurMapTrackKiboNode(sceneId2);
				objectTranslator.Push(L, curMapTrackKiboNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetCurMapTrackKiboNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanTraceCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int collectionId = LuaRef.xlua_tointeger(L, 2);
			int curSceneId = LuaRef.xlua_tointeger(L, 3);
			(bool, string, int) tuple = mapManager.CheckCanTraceCollection(collectionId, curSceneId);
			objectTranslator.Push(L, tuple);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkCanTrace(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectionId = LuaRef.xlua_tointeger(L, 2);
			int curSceneId = LuaRef.xlua_tointeger(L, 3);
			bool value = mapManager.checkCanTrace(collectionId, curSceneId, out var msg, out var otherScene);
			LuaRef.lua_pushboolean(L, value);
			Lua.lua_pushstring(L, msg);
			LuaRef.xlua_pushinteger(L, otherScene);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCollectionCannotTraceTips(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectionId = LuaRef.xlua_tointeger(L, 2);
			mapManager.ShowCollectionCannotTraceTips(collectionId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_canNotTraceTips(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collectionId = LuaRef.xlua_tointeger(L, 2);
			mapManager.canNotTraceTips(collectionId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurMapCollectionItemNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int worldCollectionId = LuaRef.xlua_tointeger(L, 3);
			List<MapNodeBase> curMapCollectionItemNode = mapManager.GetCurMapCollectionItemNode(sceneId, worldCollectionId);
			objectTranslator.Push(L, curMapCollectionItemNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllAbbysNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allAbbysNode = mapManager.GetAllAbbysNode(sceneId, isBigMap);
				objectTranslator.Push(L, allAbbysNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allAbbysNode2 = mapManager.GetAllAbbysNode(sceneId2);
				objectTranslator.Push(L, allAbbysNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllAbbysNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllKiboDuelNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allKiboDuelNode = mapManager.GetAllKiboDuelNode(sceneId, isBigMap);
				objectTranslator.Push(L, allKiboDuelNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allKiboDuelNode2 = mapManager.GetAllKiboDuelNode(sceneId2);
				objectTranslator.Push(L, allKiboDuelNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllKiboDuelNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllFxEffectNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> allFxEffectNode = mapManager.GetAllFxEffectNode(sceneId, isBigMap);
				objectTranslator.Push(L, allFxEffectNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allFxEffectNode2 = mapManager.GetAllFxEffectNode(sceneId2);
				objectTranslator.Push(L, allFxEffectNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllFxEffectNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAreaTransferUnlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<MapNodeBase>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				MapNodeBase mapNode = (MapNodeBase)objectTranslator.GetObject(L, 3, typeof(MapNodeBase));
				bool ignoreMultiPlayerCityArea = LuaRef.lua_toboolean(L, 4);
				bool isAreaTransferUnlock = mapManager.GetIsAreaTransferUnlock(sceneId, mapNode, ignoreMultiPlayerCityArea);
				LuaRef.lua_pushboolean(L, isAreaTransferUnlock);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<MapNodeBase>(L, 3))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				MapNodeBase mapNode2 = (MapNodeBase)objectTranslator.GetObject(L, 3, typeof(MapNodeBase));
				bool isAreaTransferUnlock2 = mapManager.GetIsAreaTransferUnlock(sceneId2, mapNode2);
				LuaRef.lua_pushboolean(L, isAreaTransferUnlock2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetIsAreaTransferUnlock!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsLockMap(IntPtr L)
	{
		try
		{
			bool isLockMap = ((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsLockMap();
			LuaRef.lua_pushboolean(L, isLockMap);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshIsLockMap(IntPtr L)
	{
		try
		{
			((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshIsLockMap();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsNoMaskNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out mapSievingType v);
			bool value = mapManager.CheckIsNoMaskNode(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_sqrDistance2_xlua_st_(IntPtr L)
	{
		try
		{
			float x = (float)LuaRef.lua_tonumber(L, 1);
			float y = (float)LuaRef.lua_tonumber(L, 2);
			float z = (float)LuaRef.lua_tonumber(L, 3);
			float x2 = (float)LuaRef.lua_tonumber(L, 4);
			float y2 = (float)LuaRef.lua_tonumber(L, 5);
			float z2 = (float)LuaRef.lua_tonumber(L, 6);
			float num = MapManager.sqrDistance2(x, y, z, x2, y2, z2);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapNodeObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			GameObject mapNodeObj = mapManager.GetMapNodeObj(path);
			objectTranslator.Push(L, mapNodeObj);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecycleMapNodeObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			GameObject obj = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
			mapManager.RecycleMapNodeObj(path, obj);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMapPlayableIdFinish(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playableId = LuaRef.xlua_touint(L, 2);
			bool value = mapManager.CheckMapPlayableIdFinish(playableId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMapObjectComplete(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = mapManager.CheckMapObjectComplete(worldMapId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanTelePortNodeEnum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<mapSievingType, int> canTelePortNodeEnum = ((MapManager)objectTranslator.FastGetCSObj(L, 1)).GetCanTelePortNodeEnum();
			objectTranslator.Push(L, canTelePortNodeEnum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelfNodeList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> selfNodeList = mapManager.GetSelfNodeList(sceneId, nodeList);
				objectTranslator.Push(L, selfNodeList);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> selfNodeList2 = mapManager.GetSelfNodeList(sceneId2);
				objectTranslator.Push(L, selfNodeList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetSelfNodeList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVoidTransferNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				uint sceneId = LuaRef.xlua_touint(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> voidTransferNode = mapManager.GetVoidTransferNode(sceneId, nodeList);
				objectTranslator.Push(L, voidTransferNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint sceneId2 = LuaRef.xlua_touint(L, 2);
				List<MapNodeBase> voidTransferNode2 = mapManager.GetVoidTransferNode(sceneId2);
				objectTranslator.Push(L, voidTransferNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetVoidTransferNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainBorthNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			uint sceneId = LuaRef.xlua_touint(L, 2);
			MapNodeBase mainBorthNode = mapManager.GetMainBorthNode(sceneId);
			objectTranslator.Push(L, mainBorthNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnableMark(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enableMark = LuaRef.lua_toboolean(L, 2);
			mapManager.SetEnableMark(enableMark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnableMark(IntPtr L)
	{
		try
		{
			bool enableMark = ((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetEnableMark();
			LuaRef.lua_pushboolean(L, enableMark);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SandwichClose(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string exitName = Lua.lua_tostring(L, 3);
			mapManager.SandwichClose(pageName, exitName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_filterMarkRewardParse(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			int rewardId = LuaRef.xlua_tointeger(L, 3);
			object o = mapManager.filterMarkRewardParse(type, rewardId);
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getPetCatalogMapNodeDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int petConfigId = LuaRef.xlua_tointeger(L, 3);
			bool isNight = LuaRef.lua_toboolean(L, 4);
			Dictionary<mapSievingType, List<MapNodeBase>> petCatalogMapNodeDic = mapManager.getPetCatalogMapNodeDic(sceneId, petConfigId, isNight);
			objectTranslator.Push(L, petCatalogMapNodeDic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkIfBoss(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petConfigId = LuaRef.xlua_tointeger(L, 2);
			bool value = mapManager.checkIfBoss(petConfigId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsTargetKiboAlive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			MapNodeBase node = (MapNodeBase)objectTranslator.GetObject(L, 2, typeof(MapNodeBase));
			bool value = mapManager.CheckIsTargetKiboAlive(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getNextTrackKiboNode(IntPtr L)
	{
		try
		{
			((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getNextTrackKiboNode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurTrackKiboNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int petConfigId = LuaRef.xlua_tointeger(L, 2);
			MapKiboNode curTrackKiboNode = mapManager.getCurTrackKiboNode(petConfigId, out var mapAreaId);
			objectTranslator.Push(L, curTrackKiboNode);
			LuaRef.xlua_pushinteger(L, mapAreaId);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurKiBoHabitatNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				int petConfigId = LuaRef.xlua_tointeger(L, 3);
				bool isNight = LuaRef.lua_toboolean(L, 4);
				bool isBigMap = LuaRef.lua_toboolean(L, 5);
				bool ifFixedOnly = LuaRef.lua_toboolean(L, 6);
				List<MapNodeBase> curKiBoHabitatNode = mapManager.getCurKiBoHabitatNode(sceneId, petConfigId, isNight, isBigMap, ifFixedOnly);
				objectTranslator.Push(L, curKiBoHabitatNode);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				int petConfigId2 = LuaRef.xlua_tointeger(L, 3);
				bool isNight2 = LuaRef.lua_toboolean(L, 4);
				bool isBigMap2 = LuaRef.lua_toboolean(L, 5);
				List<MapNodeBase> curKiBoHabitatNode2 = mapManager.getCurKiBoHabitatNode(sceneId2, petConfigId2, isNight2, isBigMap2);
				objectTranslator.Push(L, curKiBoHabitatNode2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int sceneId3 = LuaRef.xlua_tointeger(L, 2);
				int petConfigId3 = LuaRef.xlua_tointeger(L, 3);
				bool isNight3 = LuaRef.lua_toboolean(L, 4);
				List<MapNodeBase> curKiBoHabitatNode3 = mapManager.getCurKiBoHabitatNode(sceneId3, petConfigId3, isNight3);
				objectTranslator.Push(L, curKiBoHabitatNode3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.getCurKiBoHabitatNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_trackBoki(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			mapManager.trackBoki(petId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrackKibo(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			mapManager.TrackKibo(petId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrackKiboBigWorld(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			mapManager.TrackKiboBigWorld(petId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurTrackExploreNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool isBigMap = LuaRef.lua_toboolean(L, 3);
				List<MapNodeBase> curTrackExploreNode = mapManager.GetCurTrackExploreNode(sceneId, isBigMap);
				objectTranslator.Push(L, curTrackExploreNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> curTrackExploreNode2 = mapManager.GetCurTrackExploreNode(sceneId2);
				objectTranslator.Push(L, curTrackExploreNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetCurTrackExploreNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNearestChallengeExploreNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int trackTypeFilter = LuaRef.xlua_tointeger(L, 2);
				MapNodeBase nearestChallengeExploreNode = mapManager.GetNearestChallengeExploreNode(trackTypeFilter);
				objectTranslator.Push(L, nearestChallengeExploreNode);
				return 1;
			}
			if (num == 1)
			{
				MapNodeBase nearestChallengeExploreNode2 = mapManager.GetNearestChallengeExploreNode();
				objectTranslator.Push(L, nearestChallengeExploreNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetNearestChallengeExploreNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuildBattleExploreTraceMapNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out TDWorldFilterMark v);
			MapNodeBase o = mapManager.BuildBattleExploreTraceMapNode(sceneId, worldMapId, v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsUnLockBossNodeByID(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = mapManager.IsUnLockBossNodeByID(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPointIsUnlock(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = mapManager.CheckPointIsUnlock(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTransferBoss(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out mapSievingType v);
			bool value = mapManager.IsTransferBoss(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntriesByMapId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			int sceneId = LuaRef.xlua_tointeger(L, 3);
			int[] entriesByMapId = mapManager.GetEntriesByMapId(worldMapId, sceneId);
			objectTranslator.Push(L, entriesByMapId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_worldMapMarkDel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			uint curGuid = LuaRef.xlua_touint(L, 2);
			uint mapId = LuaRef.xlua_touint(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			mapManager.Req_worldMapMarkDel(curGuid, mapId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_worldMapMarkAdd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			MapMarkInfo markInfo = (MapMarkInfo)objectTranslator.GetObject(L, 2, typeof(MapMarkInfo));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			mapManager.Req_worldMapMarkAdd(markInfo, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_worldMapMarkTraceDel(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			mapManager.Req_worldMapMarkTraceDel(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_worldMapMarkTracePointSet(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			mapManager.Req_worldMapMarkTracePointSet(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterNetListener(IntPtr L)
	{
		try
		{
			((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterNetListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Rsp_syncWorldMapMarkTraceDel(IntPtr L)
	{
		try
		{
			MapManager mapManager = (MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			mapManager.Rsp_syncWorldMapMarkTraceDel(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMapNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out mapSievingType v);
			MapNodeBase o = mapManager.CreateMapNode(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapAreaMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> mapAreaMask = mapManager.GetMapAreaMask(sceneId, nodeList);
				objectTranslator.Push(L, mapAreaMask);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> mapAreaMask2 = mapManager.GetMapAreaMask(sceneId2);
				objectTranslator.Push(L, mapAreaMask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapAreaMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapAreaBlockList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> mapAreaBlockList = mapManager.GetMapAreaBlockList(sceneId, nodeList);
				objectTranslator.Push(L, mapAreaBlockList);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> mapAreaBlockList2 = mapManager.GetMapAreaBlockList(sceneId2);
				objectTranslator.Push(L, mapAreaBlockList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapAreaBlockList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMiniAreaBlockList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> miniAreaBlockList = mapManager.GetMiniAreaBlockList(sceneId, nodeList);
				objectTranslator.Push(L, miniAreaBlockList);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> miniAreaBlockList2 = mapManager.GetMiniAreaBlockList(sceneId2);
				objectTranslator.Push(L, miniAreaBlockList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMiniAreaBlockList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllSceneBorderTransferNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> allSceneBorderTransferNode = mapManager.GetAllSceneBorderTransferNode(sceneId, nodeList);
				objectTranslator.Push(L, allSceneBorderTransferNode);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> allSceneBorderTransferNode2 = mapManager.GetAllSceneBorderTransferNode(sceneId2);
				objectTranslator.Push(L, allSceneBorderTransferNode2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetAllSceneBorderTransferNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapAreaBoundary(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<MapNodeBase>>(L, 3))
			{
				int areaId = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> nodeList = (List<MapNodeBase>)objectTranslator.GetObject(L, 3, typeof(List<MapNodeBase>));
				List<MapNodeBase> mapAreaBoundary = mapManager.GetMapAreaBoundary(areaId, nodeList);
				objectTranslator.Push(L, mapAreaBoundary);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int areaId2 = LuaRef.xlua_tointeger(L, 2);
				List<MapNodeBase> mapAreaBoundary2 = mapManager.GetMapAreaBoundary(areaId2);
				objectTranslator.Push(L, mapAreaBoundary2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.MapManager.MapManager.GetMapAreaBoundary!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitConstData(IntPtr L)
	{
		try
		{
			((MapManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitConstData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mapStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MapManager mapManager = (MapManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, mapManager.mapStore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

using System;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUnitsWorldWorldNpcMgrWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldNpcMgr);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 25, 2, 0);
		Utils.RegisterFunc(L, -3, "LoadNpcConfig", _m_LoadNpcConfig);
		Utils.RegisterFunc(L, -3, "ClearUnits", _m_ClearUnits);
		Utils.RegisterFunc(L, -3, "TryGetNpcSTPPos", _m_TryGetNpcSTPPos);
		Utils.RegisterFunc(L, -3, "TryCreateBriefItem", _m_TryCreateBriefItem);
		Utils.RegisterFunc(L, -3, "CreateDynamicNpc", _m_CreateDynamicNpc);
		Utils.RegisterFunc(L, -3, "RemoveDynamicNpc", _m_RemoveDynamicNpc);
		Utils.RegisterFunc(L, -3, "TryGetNpcCurrentPos", _m_TryGetNpcCurrentPos);
		Utils.RegisterFunc(L, -3, "TryGetDynamicNpcCurrentPos", _m_TryGetDynamicNpcCurrentPos);
		Utils.RegisterFunc(L, -3, "TryGetEntity", _m_TryGetEntity);
		Utils.RegisterFunc(L, -3, "TryRemove", _m_TryRemove);
		Utils.RegisterFunc(L, -3, "TryGetUnit", _m_TryGetUnit);
		Utils.RegisterFunc(L, -3, "IsNpcImportant", _m_IsNpcImportant);
		Utils.RegisterFunc(L, -3, "GetSpawnPos", _m_GetSpawnPos);
		Utils.RegisterFunc(L, -3, "TryGetNPCCurrentSTPId", _m_TryGetNPCCurrentSTPId);
		Utils.RegisterFunc(L, -3, "TryPreCheckNPCFirstSpecialIdleSTP", _m_TryPreCheckNPCFirstSpecialIdleSTP);
		Utils.RegisterFunc(L, -3, "ResetBornPosAtOnce", _m_ResetBornPosAtOnce);
		Utils.RegisterFunc(L, -3, "AddDensityLevelOverride", _m_AddDensityLevelOverride);
		Utils.RegisterFunc(L, -3, "RemoveDensityLevelOverrideNextScene", _m_RemoveDensityLevelOverrideNextScene);
		Utils.RegisterFunc(L, -3, "RemoveDensityLevelOverrideAfterAOIOut", _m_RemoveDensityLevelOverrideAfterAOIOut);
		Utils.RegisterFunc(L, -3, "hasNormalStaticNpc", _m_hasNormalStaticNpc);
		Utils.RegisterFunc(L, -3, "RemoveDensityLevelOverrideImmediately", _m_RemoveDensityLevelOverrideImmediately);
		Utils.RegisterFunc(L, -3, "SetGlobalNpcDensityLevel", _m_SetGlobalNpcDensityLevel);
		Utils.RegisterFunc(L, -3, "SetGlobalNpcDensityLevelForLua", _m_SetGlobalNpcDensityLevelForLua);
		Utils.RegisterFunc(L, -3, "OnWorldNpcAOIObjectChange", _m_OnWorldNpcAOIObjectChange);
		Utils.RegisterFunc(L, -3, "SetMobileHumanoidNPCMaxLODLv", _m_SetMobileHumanoidNPCMaxLODLv);
		Utils.RegisterFunc(L, -2, "MobileHumanoidNPCMaxLODLv", _g_get_MobileHumanoidNPCMaxLODLv);
		Utils.RegisterFunc(L, -2, "ChangeVATDis", _g_get_ChangeVATDis);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 0);
		Utils.RegisterFunc(L, -4, "VATNpcLog", _m_VATNpcLog_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "ENTITY_2_VAT_DELAY", 3f);
		Utils.RegisterFunc(L, -2, "UseSimplifiedNpc", _g_get_UseSimplifiedNpc);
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
				WorldNpcMgr o = new WorldNpcMgr();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Units.World.WorldNpcMgr constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadNpcConfig(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.LoadNpcConfig(mapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUnits(IntPtr L)
	{
		try
		{
			((WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearUnits();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetNpcSTPPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int worldMapId = LuaRef.xlua_tointeger(L, 2);
				bool value = worldNpcMgr.TryGetNpcSTPPos(worldMapId, out var pos);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, pos);
				return 2;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int worldMapId2 = LuaRef.xlua_tointeger(L, 2);
				int mapId = LuaRef.xlua_tointeger(L, 3);
				bool value2 = worldNpcMgr.TryGetNpcSTPPos(worldMapId2, mapId, out var pos2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, pos2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Units.World.WorldNpcMgr.TryGetNpcSTPPos!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryCreateBriefItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out AOIWorldMapOverrideData v);
			worldNpcMgr.TryCreateBriefItem(worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDynamicNpc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			WorldUnitCreateData createData = (WorldUnitCreateData)objectTranslator.GetObject(L, 2, typeof(WorldUnitCreateData));
			WorldNpc o = worldNpcMgr.CreateDynamicNpc(createData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDynamicNpc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong unitId = LuaRef.lua_touint64(L, 2);
				worldNpcMgr.RemoveDynamicNpc(unitId);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<WorldNpc>(L, 2))
			{
				WorldNpc npcUnit = (WorldNpc)objectTranslator.GetObject(L, 2, typeof(WorldNpc));
				worldNpcMgr.RemoveDynamicNpc(npcUnit);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Units.World.WorldNpcMgr.RemoveDynamicNpc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetNpcCurrentPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			bool value = worldNpcMgr.TryGetNpcCurrentPos(mapId, worldMapId, out var pos);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, pos);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetDynamicNpcCurrentPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			ulong worldUnitUId = LuaRef.lua_touint64(L, 2);
			bool value = worldNpcMgr.TryGetDynamicNpcCurrentPos(worldUnitUId, out var pos);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, pos);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = worldNpcMgr.TryGetEntity(worldMapId, out var entityHandle);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, entityHandle);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRemove(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.TryRemove(worldMapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = worldNpcMgr.TryGetUnit(worldMapId, out var npcUnit);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, npcUnit);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNpcImportant(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int aoiSId = LuaRef.xlua_tointeger(L, 2);
				bool value = worldNpcMgr.IsNpcImportant(aoiSId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int worldMapId = LuaRef.xlua_tointeger(L, 2);
				bool isDynamic = LuaRef.lua_toboolean(L, 3);
				bool value2 = worldNpcMgr.IsNpcImportant(worldMapId, isDynamic);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int aoiSId2 = LuaRef.xlua_tointeger(L, 2);
				bool value3 = worldNpcMgr.IsNpcImportant(aoiSId2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Units.World.WorldNpcMgr.IsNpcImportant!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSpawnPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			Vector3 spawnPos = worldNpcMgr.GetSpawnPos(mapId, worldMapId);
			objectTranslator.PushUnityEngineVector3(L, spawnPos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetNPCCurrentSTPId(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = worldNpcMgr.TryGetNPCCurrentSTPId(worldMapId, out var stpId);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.xlua_pushinteger(L, stpId);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryPreCheckNPCFirstSpecialIdleSTP(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			bool value = worldNpcMgr.TryPreCheckNPCFirstSpecialIdleSTP(worldMapId, val, out var stpId);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.xlua_pushinteger(L, stpId);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetBornPosAtOnce(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.ResetBornPosAtOnce(worldMapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDensityLevelOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out DensityLevelMarkerData.EDensityOverrideSource v);
			worldNpcMgr.AddDensityLevelOverride(mapId, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDensityLevelOverrideNextScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out DensityLevelMarkerData.EDensityOverrideSource v);
			worldNpcMgr.RemoveDensityLevelOverrideNextScene(mapId, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDensityLevelOverrideAfterAOIOut(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out DensityLevelMarkerData.EDensityOverrideSource v);
			worldNpcMgr.RemoveDensityLevelOverrideAfterAOIOut(mapId, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_hasNormalStaticNpc(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int spawnerId = LuaRef.xlua_tointeger(L, 2);
				int sceneId = LuaRef.xlua_tointeger(L, 3);
				bool value = worldNpcMgr.hasNormalStaticNpc(spawnerId, out var worldMapId, sceneId);
				LuaRef.lua_pushboolean(L, value);
				LuaRef.xlua_pushinteger(L, worldMapId);
				return 2;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int spawnerId2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = worldNpcMgr.hasNormalStaticNpc(spawnerId2, out var worldMapId2);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.xlua_pushinteger(L, worldMapId2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Units.World.WorldNpcMgr.hasNormalStaticNpc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDensityLevelOverrideImmediately(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out DensityLevelMarkerData.EDensityOverrideSource v);
			worldNpcMgr.RemoveDensityLevelOverrideImmediately(mapId, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGlobalNpcDensityLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out DensityLevelMarkerData.EDensitySettingLevel v);
			worldNpcMgr.SetGlobalNpcDensityLevel(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGlobalNpcDensityLevelForLua(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int globalNpcDensityLevelForLua = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.SetGlobalNpcDensityLevelForLua(globalNpcDensityLevelForLua);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldNpcAOIObjectChange(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.OnWorldNpcAOIObjectChange(worldMapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMobileHumanoidNPCMaxLODLv(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mobileHumanoidNPCMaxLODLv = LuaRef.xlua_tointeger(L, 2);
			worldNpcMgr.SetMobileHumanoidNPCMaxLODLv(mobileHumanoidNPCMaxLODLv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_VATNpcLog_xlua_st_(IntPtr L)
	{
		try
		{
			WorldNpcMgr.VATNpcLog(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MobileHumanoidNPCMaxLODLv(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldNpcMgr.MobileHumanoidNPCMaxLODLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UseSimplifiedNpc(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, WorldNpcMgr.UseSimplifiedNpc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ChangeVATDis(IntPtr L)
	{
		try
		{
			WorldNpcMgr worldNpcMgr = (WorldNpcMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldNpcMgr.ChangeVATDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

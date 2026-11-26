using System;
using UnityEngine;
using UnityEngine.AI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineAINavMeshWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NavMesh);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 21, 3, 3);
		Utils.RegisterFunc(L, -4, "Raycast", _m_Raycast_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalculatePath", _m_CalculatePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindClosestEdge", _m_FindClosestEdge_xlua_st_);
		Utils.RegisterFunc(L, -4, "SamplePosition", _m_SamplePosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAreaCost", _m_SetAreaCost_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAreaCost", _m_GetAreaCost_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAreaFromName", _m_GetAreaFromName_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalculateTriangulation", _m_CalculateTriangulation_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddNavMeshData", _m_AddNavMeshData_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveNavMeshData", _m_RemoveNavMeshData_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLink", _m_AddLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLink", _m_RemoveLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSettings", _m_CreateSettings_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveSettings", _m_RemoveSettings_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSettingsByID", _m_GetSettingsByID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSettingsCount", _m_GetSettingsCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSettingsByIndex", _m_GetSettingsByIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSettingsNameFromID", _m_GetSettingsNameFromID_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveAllNavMeshData", _m_RemoveAllNavMeshData_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "AllAreas", -1);
		Utils.RegisterFunc(L, -2, "avoidancePredictionTime", _g_get_avoidancePredictionTime);
		Utils.RegisterFunc(L, -2, "pathfindingIterationsPerFrame", _g_get_pathfindingIterationsPerFrame);
		Utils.RegisterFunc(L, -2, "onPreUpdate", _g_get_onPreUpdate);
		Utils.RegisterFunc(L, -1, "avoidancePredictionTime", _s_set_avoidancePredictionTime);
		Utils.RegisterFunc(L, -1, "pathfindingIterationsPerFrame", _s_set_pathfindingIterationsPerFrame);
		Utils.RegisterFunc(L, -1, "onPreUpdate", _s_set_onPreUpdate);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.AI.NavMesh does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Raycast_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				int areaMask = LuaRef.xlua_tointeger(L, 3);
				bool value = NavMesh.Raycast(val, val2, out var hit, areaMask);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Push(L, hit);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<NavMeshQueryFilter>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				objectTranslator.Get(L, 3, out NavMeshQueryFilter v);
				bool value2 = NavMesh.Raycast(val3, val4, out var hit2, v);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Push(L, hit2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.Raycast!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculatePath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<NavMeshPath>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				int areaMask = LuaRef.xlua_tointeger(L, 3);
				NavMeshPath path = (NavMeshPath)objectTranslator.GetObject(L, 4, typeof(NavMeshPath));
				bool value = NavMesh.CalculatePath(val, val2, areaMask, path);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<NavMeshQueryFilter>(L, 3) && objectTranslator.Assignable<NavMeshPath>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				objectTranslator.Get(L, 3, out NavMeshQueryFilter v);
				NavMeshPath path2 = (NavMeshPath)objectTranslator.GetObject(L, 4, typeof(NavMeshPath));
				bool value2 = NavMesh.CalculatePath(val3, val4, v, path2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.CalculatePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindClosestEdge_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				int areaMask = LuaRef.xlua_tointeger(L, 2);
				bool value = NavMesh.FindClosestEdge(val, out var hit, areaMask);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Push(L, hit);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<NavMeshQueryFilter>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				objectTranslator.Get(L, 2, out NavMeshQueryFilter v);
				bool value2 = NavMesh.FindClosestEdge(val2, out var hit2, v);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Push(L, hit2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.FindClosestEdge!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SamplePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float maxDistance = (float)LuaRef.lua_tonumber(L, 2);
				int areaMask = LuaRef.xlua_tointeger(L, 3);
				bool value = NavMesh.SamplePosition(val, out var hit, maxDistance, areaMask);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Push(L, hit);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<NavMeshQueryFilter>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float maxDistance2 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out NavMeshQueryFilter v);
				bool value2 = NavMesh.SamplePosition(val2, out var hit2, maxDistance2, v);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Push(L, hit2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.SamplePosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAreaCost_xlua_st_(IntPtr L)
	{
		try
		{
			int areaIndex = LuaRef.xlua_tointeger(L, 1);
			float cost = (float)LuaRef.lua_tonumber(L, 2);
			NavMesh.SetAreaCost(areaIndex, cost);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAreaCost_xlua_st_(IntPtr L)
	{
		try
		{
			float areaCost = NavMesh.GetAreaCost(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushnumber(L, areaCost);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAreaFromName_xlua_st_(IntPtr L)
	{
		try
		{
			int areaFromName = NavMesh.GetAreaFromName(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushinteger(L, areaFromName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateTriangulation_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshTriangulation navMeshTriangulation = NavMesh.CalculateTriangulation();
			objectTranslator.Push(L, navMeshTriangulation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddNavMeshData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<NavMeshData>(L, 1))
			{
				NavMeshDataInstance navMeshDataInstance = NavMesh.AddNavMeshData((NavMeshData)objectTranslator.GetObject(L, 1, typeof(NavMeshData)));
				objectTranslator.Push(L, navMeshDataInstance);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<NavMeshData>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
			{
				NavMeshData navMeshData = (NavMeshData)objectTranslator.GetObject(L, 1, typeof(NavMeshData));
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Quaternion val2);
				NavMeshDataInstance navMeshDataInstance2 = NavMesh.AddNavMeshData(navMeshData, val, val2);
				objectTranslator.Push(L, navMeshDataInstance2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.AddNavMeshData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveNavMeshData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out NavMeshDataInstance v);
			NavMesh.RemoveNavMeshData(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLink_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<NavMeshLinkData>(L, 1))
			{
				objectTranslator.Get(L, 1, out NavMeshLinkData v);
				NavMeshLinkInstance navMeshLinkInstance = NavMesh.AddLink(v);
				objectTranslator.Push(L, navMeshLinkInstance);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<NavMeshLinkData>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
			{
				objectTranslator.Get(L, 1, out NavMeshLinkData v2);
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Quaternion val2);
				NavMeshLinkInstance navMeshLinkInstance2 = NavMesh.AddLink(v2, val, val2);
				objectTranslator.Push(L, navMeshLinkInstance2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMesh.AddLink!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLink_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out NavMeshLinkInstance v);
			NavMesh.RemoveLink(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSettings_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshBuildSettings navMeshBuildSettings = NavMesh.CreateSettings();
			objectTranslator.Push(L, navMeshBuildSettings);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSettings_xlua_st_(IntPtr L)
	{
		try
		{
			NavMesh.RemoveSettings(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSettingsByID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, settingsByID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSettingsCount_xlua_st_(IntPtr L)
	{
		try
		{
			int settingsCount = NavMesh.GetSettingsCount();
			LuaRef.xlua_pushinteger(L, settingsCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSettingsByIndex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, settingsByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSettingsNameFromID_xlua_st_(IntPtr L)
	{
		try
		{
			string settingsNameFromID = NavMesh.GetSettingsNameFromID(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, settingsNameFromID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllNavMeshData_xlua_st_(IntPtr L)
	{
		try
		{
			NavMesh.RemoveAllNavMeshData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avoidancePredictionTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, NavMesh.avoidancePredictionTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathfindingIterationsPerFrame(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, NavMesh.pathfindingIterationsPerFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPreUpdate(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, NavMesh.onPreUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avoidancePredictionTime(IntPtr L)
	{
		try
		{
			NavMesh.avoidancePredictionTime = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pathfindingIterationsPerFrame(IntPtr L)
	{
		try
		{
			NavMesh.pathfindingIterationsPerFrame = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPreUpdate(IntPtr L)
	{
		try
		{
			NavMesh.onPreUpdate = ObjectTranslatorPool.Instance.Find(L).GetDelegate<NavMesh.OnNavMeshPreUpdate>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

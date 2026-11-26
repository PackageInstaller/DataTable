using System;
using UnityEngine;
using UnityEngine.AI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineAINavMeshAgentWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NavMeshAgent);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 35, 22);
		Utils.RegisterFunc(L, -3, "SetDestination", _m_SetDestination);
		Utils.RegisterFunc(L, -3, "ActivateCurrentOffMeshLink", _m_ActivateCurrentOffMeshLink);
		Utils.RegisterFunc(L, -3, "CompleteOffMeshLink", _m_CompleteOffMeshLink);
		Utils.RegisterFunc(L, -3, "Warp", _m_Warp);
		Utils.RegisterFunc(L, -3, "Move", _m_Move);
		Utils.RegisterFunc(L, -3, "ResetPath", _m_ResetPath);
		Utils.RegisterFunc(L, -3, "SetPath", _m_SetPath);
		Utils.RegisterFunc(L, -3, "FindClosestEdge", _m_FindClosestEdge);
		Utils.RegisterFunc(L, -3, "Raycast", _m_Raycast);
		Utils.RegisterFunc(L, -3, "CalculatePath", _m_CalculatePath);
		Utils.RegisterFunc(L, -3, "SamplePathPosition", _m_SamplePathPosition);
		Utils.RegisterFunc(L, -3, "SetAreaCost", _m_SetAreaCost);
		Utils.RegisterFunc(L, -3, "GetAreaCost", _m_GetAreaCost);
		Utils.RegisterFunc(L, -2, "destination", _g_get_destination);
		Utils.RegisterFunc(L, -2, "stoppingDistance", _g_get_stoppingDistance);
		Utils.RegisterFunc(L, -2, "velocity", _g_get_velocity);
		Utils.RegisterFunc(L, -2, "nextPosition", _g_get_nextPosition);
		Utils.RegisterFunc(L, -2, "steeringTarget", _g_get_steeringTarget);
		Utils.RegisterFunc(L, -2, "desiredVelocity", _g_get_desiredVelocity);
		Utils.RegisterFunc(L, -2, "remainingDistance", _g_get_remainingDistance);
		Utils.RegisterFunc(L, -2, "baseOffset", _g_get_baseOffset);
		Utils.RegisterFunc(L, -2, "isOnOffMeshLink", _g_get_isOnOffMeshLink);
		Utils.RegisterFunc(L, -2, "currentOffMeshLinkData", _g_get_currentOffMeshLinkData);
		Utils.RegisterFunc(L, -2, "nextOffMeshLinkData", _g_get_nextOffMeshLinkData);
		Utils.RegisterFunc(L, -2, "autoTraverseOffMeshLink", _g_get_autoTraverseOffMeshLink);
		Utils.RegisterFunc(L, -2, "autoBraking", _g_get_autoBraking);
		Utils.RegisterFunc(L, -2, "autoRepath", _g_get_autoRepath);
		Utils.RegisterFunc(L, -2, "hasPath", _g_get_hasPath);
		Utils.RegisterFunc(L, -2, "pathPending", _g_get_pathPending);
		Utils.RegisterFunc(L, -2, "isPathStale", _g_get_isPathStale);
		Utils.RegisterFunc(L, -2, "pathStatus", _g_get_pathStatus);
		Utils.RegisterFunc(L, -2, "pathEndPosition", _g_get_pathEndPosition);
		Utils.RegisterFunc(L, -2, "isStopped", _g_get_isStopped);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "navMeshOwner", _g_get_navMeshOwner);
		Utils.RegisterFunc(L, -2, "agentTypeID", _g_get_agentTypeID);
		Utils.RegisterFunc(L, -2, "areaMask", _g_get_areaMask);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "angularSpeed", _g_get_angularSpeed);
		Utils.RegisterFunc(L, -2, "acceleration", _g_get_acceleration);
		Utils.RegisterFunc(L, -2, "updatePosition", _g_get_updatePosition);
		Utils.RegisterFunc(L, -2, "updateRotation", _g_get_updateRotation);
		Utils.RegisterFunc(L, -2, "updateUpAxis", _g_get_updateUpAxis);
		Utils.RegisterFunc(L, -2, "radius", _g_get_radius);
		Utils.RegisterFunc(L, -2, "height", _g_get_height);
		Utils.RegisterFunc(L, -2, "obstacleAvoidanceType", _g_get_obstacleAvoidanceType);
		Utils.RegisterFunc(L, -2, "avoidancePriority", _g_get_avoidancePriority);
		Utils.RegisterFunc(L, -2, "isOnNavMesh", _g_get_isOnNavMesh);
		Utils.RegisterFunc(L, -1, "destination", _s_set_destination);
		Utils.RegisterFunc(L, -1, "stoppingDistance", _s_set_stoppingDistance);
		Utils.RegisterFunc(L, -1, "velocity", _s_set_velocity);
		Utils.RegisterFunc(L, -1, "nextPosition", _s_set_nextPosition);
		Utils.RegisterFunc(L, -1, "baseOffset", _s_set_baseOffset);
		Utils.RegisterFunc(L, -1, "autoTraverseOffMeshLink", _s_set_autoTraverseOffMeshLink);
		Utils.RegisterFunc(L, -1, "autoBraking", _s_set_autoBraking);
		Utils.RegisterFunc(L, -1, "autoRepath", _s_set_autoRepath);
		Utils.RegisterFunc(L, -1, "isStopped", _s_set_isStopped);
		Utils.RegisterFunc(L, -1, "path", _s_set_path);
		Utils.RegisterFunc(L, -1, "agentTypeID", _s_set_agentTypeID);
		Utils.RegisterFunc(L, -1, "areaMask", _s_set_areaMask);
		Utils.RegisterFunc(L, -1, "speed", _s_set_speed);
		Utils.RegisterFunc(L, -1, "angularSpeed", _s_set_angularSpeed);
		Utils.RegisterFunc(L, -1, "acceleration", _s_set_acceleration);
		Utils.RegisterFunc(L, -1, "updatePosition", _s_set_updatePosition);
		Utils.RegisterFunc(L, -1, "updateRotation", _s_set_updateRotation);
		Utils.RegisterFunc(L, -1, "updateUpAxis", _s_set_updateUpAxis);
		Utils.RegisterFunc(L, -1, "radius", _s_set_radius);
		Utils.RegisterFunc(L, -1, "height", _s_set_height);
		Utils.RegisterFunc(L, -1, "obstacleAvoidanceType", _s_set_obstacleAvoidanceType);
		Utils.RegisterFunc(L, -1, "avoidancePriority", _s_set_avoidancePriority);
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
				NavMeshAgent o = new NavMeshAgent();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMeshAgent constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool value = navMeshAgent.SetDestination(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivateCurrentOffMeshLink(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool activated = LuaRef.lua_toboolean(L, 2);
			navMeshAgent.ActivateCurrentOffMeshLink(activated);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompleteOffMeshLink(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CompleteOffMeshLink();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Warp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool value = navMeshAgent.Warp(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Move(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			navMeshAgent.Move(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPath(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPath();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			NavMeshPath path = (NavMeshPath)objectTranslator.GetObject(L, 2, typeof(NavMeshPath));
			bool value = navMeshAgent.SetPath(path);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindClosestEdge(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((NavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).FindClosestEdge(out var hit);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, hit);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Raycast(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool value = navMeshAgent.Raycast(val, out var hit);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, hit);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculatePath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			NavMeshPath path = (NavMeshPath)objectTranslator.GetObject(L, 3, typeof(NavMeshPath));
			bool value = navMeshAgent.CalculatePath(val, path);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SamplePathPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			int areaMask = LuaRef.xlua_tointeger(L, 2);
			float maxDistance = (float)LuaRef.lua_tonumber(L, 3);
			bool value = navMeshAgent.SamplePathPosition(areaMask, maxDistance, out var hit);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, hit);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAreaCost(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int areaIndex = LuaRef.xlua_tointeger(L, 2);
			float areaCost = (float)LuaRef.lua_tonumber(L, 3);
			navMeshAgent.SetAreaCost(areaIndex, areaCost);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAreaCost(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int areaIndex = LuaRef.xlua_tointeger(L, 2);
			float areaCost = navMeshAgent.GetAreaCost(areaIndex);
			LuaRef.lua_pushnumber(L, areaCost);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_destination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.destination);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stoppingDistance(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.stoppingDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.velocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.nextPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_steeringTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.steeringTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desiredVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.desiredVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_remainingDistance(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.remainingDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseOffset(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.baseOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOnOffMeshLink(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.isOnOffMeshLink);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentOffMeshLinkData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshAgent.currentOffMeshLinkData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextOffMeshLinkData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshAgent.nextOffMeshLinkData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoTraverseOffMeshLink(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.autoTraverseOffMeshLink);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoBraking(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.autoBraking);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoRepath(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.autoRepath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasPath(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.hasPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathPending(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.pathPending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPathStale(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.isPathStale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshAgent.pathStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathEndPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, navMeshAgent.pathEndPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isStopped(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.isStopped);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_path(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshAgent.path);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_navMeshOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshAgent.navMeshOwner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_agentTypeID(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, navMeshAgent.agentTypeID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_areaMask(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, navMeshAgent.areaMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speed(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.speed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_angularSpeed(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.angularSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_acceleration(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.acceleration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updatePosition(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.updatePosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updateRotation(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.updateRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updateUpAxis(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.updateUpAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_radius(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.radius);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_height(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, navMeshAgent.height);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleAvoidanceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, navMeshAgent.obstacleAvoidanceType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avoidancePriority(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, navMeshAgent.avoidancePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOnNavMesh(IntPtr L)
	{
		try
		{
			NavMeshAgent navMeshAgent = (NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, navMeshAgent.isOnNavMesh);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_destination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			navMeshAgent.destination = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stoppingDistance(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stoppingDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			navMeshAgent.velocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nextPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			navMeshAgent.nextPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseOffset(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).baseOffset = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoTraverseOffMeshLink(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoTraverseOffMeshLink = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoBraking(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoBraking = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoRepath(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoRepath = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isStopped(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isStopped = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_path(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).path = (NavMeshPath)objectTranslator.GetObject(L, 2, typeof(NavMeshPath));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_agentTypeID(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).agentTypeID = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_areaMask(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).areaMask = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speed(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_angularSpeed(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).angularSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_acceleration(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).acceleration = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updatePosition(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updatePosition = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updateRotation(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateRotation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updateUpAxis(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateUpAxis = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_radius(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).radius = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_height(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).height = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_obstacleAvoidanceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshAgent navMeshAgent = (NavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ObstacleAvoidanceType val);
			navMeshAgent.obstacleAvoidanceType = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avoidancePriority(IntPtr L)
	{
		try
		{
			((NavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).avoidancePriority = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

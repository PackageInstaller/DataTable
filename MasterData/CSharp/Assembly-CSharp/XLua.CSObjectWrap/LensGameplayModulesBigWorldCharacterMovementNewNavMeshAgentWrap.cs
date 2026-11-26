using System;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldCharacterMovementNewNavMeshAgentWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NewNavMeshAgent);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 27, 25);
		Utils.RegisterFunc(L, -3, "OnEnable", _m_OnEnable);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "SetDestinationWithNavMesh", _m_SetDestinationWithNavMesh);
		Utils.RegisterFunc(L, -3, "ResetPath", _m_ResetPath);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "InPathing", _g_get_InPathing);
		Utils.RegisterFunc(L, -2, "autoBraking", _g_get_autoBraking);
		Utils.RegisterFunc(L, -2, "hasPath", _g_get_hasPath);
		Utils.RegisterFunc(L, -2, "remainingDistanceLimit", _g_get_remainingDistanceLimit);
		Utils.RegisterFunc(L, -2, "remainingDistance", _g_get_remainingDistance);
		Utils.RegisterFunc(L, -2, "stoppingDistance", _g_get_stoppingDistance);
		Utils.RegisterFunc(L, -2, "angularSpeed", _g_get_angularSpeed);
		Utils.RegisterFunc(L, -2, "acceleration", _g_get_acceleration);
		Utils.RegisterFunc(L, -2, "velocity", _g_get_velocity);
		Utils.RegisterFunc(L, -2, "nextPosition", _g_get_nextPosition);
		Utils.RegisterFunc(L, -2, "radius", _g_get_radius);
		Utils.RegisterFunc(L, -2, "height", _g_get_height);
		Utils.RegisterFunc(L, -2, "isStopped", _g_get_isStopped);
		Utils.RegisterFunc(L, -2, "desiredVelocity", _g_get_desiredVelocity);
		Utils.RegisterFunc(L, -2, "updatePosition", _g_get_updatePosition);
		Utils.RegisterFunc(L, -2, "updateRotation", _g_get_updateRotation);
		Utils.RegisterFunc(L, -2, "updateUpAxis", _g_get_updateUpAxis);
		Utils.RegisterFunc(L, -2, "startAction", _g_get_startAction);
		Utils.RegisterFunc(L, -2, "arriveAction", _g_get_arriveAction);
		Utils.RegisterFunc(L, -2, "stopAction", _g_get_stopAction);
		Utils.RegisterFunc(L, -2, "isWalk", _g_get_isWalk);
		Utils.RegisterFunc(L, -2, "isFindingPath", _g_get_isFindingPath);
		Utils.RegisterFunc(L, -2, "stopCall", _g_get_stopCall);
		Utils.RegisterFunc(L, -2, "m_colliderRayStartHeight", _g_get_m_colliderRayStartHeight);
		Utils.RegisterFunc(L, -2, "m_colliderRayDistance", _g_get_m_colliderRayDistance);
		Utils.RegisterFunc(L, -1, "speed", _s_set_speed);
		Utils.RegisterFunc(L, -1, "autoBraking", _s_set_autoBraking);
		Utils.RegisterFunc(L, -1, "hasPath", _s_set_hasPath);
		Utils.RegisterFunc(L, -1, "remainingDistanceLimit", _s_set_remainingDistanceLimit);
		Utils.RegisterFunc(L, -1, "remainingDistance", _s_set_remainingDistance);
		Utils.RegisterFunc(L, -1, "stoppingDistance", _s_set_stoppingDistance);
		Utils.RegisterFunc(L, -1, "angularSpeed", _s_set_angularSpeed);
		Utils.RegisterFunc(L, -1, "acceleration", _s_set_acceleration);
		Utils.RegisterFunc(L, -1, "velocity", _s_set_velocity);
		Utils.RegisterFunc(L, -1, "nextPosition", _s_set_nextPosition);
		Utils.RegisterFunc(L, -1, "radius", _s_set_radius);
		Utils.RegisterFunc(L, -1, "height", _s_set_height);
		Utils.RegisterFunc(L, -1, "isStopped", _s_set_isStopped);
		Utils.RegisterFunc(L, -1, "desiredVelocity", _s_set_desiredVelocity);
		Utils.RegisterFunc(L, -1, "updatePosition", _s_set_updatePosition);
		Utils.RegisterFunc(L, -1, "updateRotation", _s_set_updateRotation);
		Utils.RegisterFunc(L, -1, "updateUpAxis", _s_set_updateUpAxis);
		Utils.RegisterFunc(L, -1, "startAction", _s_set_startAction);
		Utils.RegisterFunc(L, -1, "arriveAction", _s_set_arriveAction);
		Utils.RegisterFunc(L, -1, "stopAction", _s_set_stopAction);
		Utils.RegisterFunc(L, -1, "isWalk", _s_set_isWalk);
		Utils.RegisterFunc(L, -1, "isFindingPath", _s_set_isFindingPath);
		Utils.RegisterFunc(L, -1, "stopCall", _s_set_stopCall);
		Utils.RegisterFunc(L, -1, "m_colliderRayStartHeight", _s_set_m_colliderRayStartHeight);
		Utils.RegisterFunc(L, -1, "m_colliderRayDistance", _s_set_m_colliderRayDistance);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "isUpdate", _g_get_isUpdate);
		Utils.RegisterFunc(L, -1, "isUpdate", _s_set_isUpdate);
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
				NewNavMeshAgent o = new NewNavMeshAgent();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterMovement.NewNavMeshAgent constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnable(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDestinationWithNavMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Action onStartMove = objectTranslator.GetDelegate<Action>(L, 3);
				Action arrive = objectTranslator.GetDelegate<Action>(L, 4);
				Action stopAction = objectTranslator.GetDelegate<Action>(L, 5);
				newNavMeshAgent.SetDestinationWithNavMesh(val, onStartMove, arrive, stopAction);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				Action onStartMove2 = objectTranslator.GetDelegate<Action>(L, 3);
				Action arrive2 = objectTranslator.GetDelegate<Action>(L, 4);
				newNavMeshAgent.SetDestinationWithNavMesh(val2, onStartMove2, arrive2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterMovement.NewNavMeshAgent.SetDestinationWithNavMesh!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPath(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPath();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speed(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.speed);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newNavMeshAgent.path);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InPathing(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.InPathing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isUpdate(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NewNavMeshAgent.isUpdate);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.autoBraking);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.hasPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_remainingDistanceLimit(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.remainingDistanceLimit);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.remainingDistance);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.stoppingDistance);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.angularSpeed);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.acceleration);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newNavMeshAgent.velocity);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newNavMeshAgent.nextPosition);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.radius);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.height);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.isStopped);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newNavMeshAgent.desiredVelocity);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.updatePosition);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.updateRotation);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.updateUpAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newNavMeshAgent.startAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_arriveAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newNavMeshAgent.arriveAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stopAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newNavMeshAgent.stopAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isWalk(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.isWalk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFindingPath(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newNavMeshAgent.isFindingPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stopCall(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newNavMeshAgent.stopCall);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_colliderRayStartHeight(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.m_colliderRayStartHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_colliderRayDistance(IntPtr L)
	{
		try
		{
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newNavMeshAgent.m_colliderRayDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speed(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isUpdate(IntPtr L)
	{
		try
		{
			NewNavMeshAgent.isUpdate = LuaRef.lua_toboolean(L, 1);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoBraking = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasPath(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasPath = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_remainingDistanceLimit(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).remainingDistanceLimit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_remainingDistance(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).remainingDistance = (float)LuaRef.lua_tonumber(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stoppingDistance = (float)LuaRef.lua_tonumber(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).angularSpeed = (float)LuaRef.lua_tonumber(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).acceleration = (float)LuaRef.lua_tonumber(L, 2);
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			newNavMeshAgent.velocity = val;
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
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			newNavMeshAgent.nextPosition = val;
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).radius = (float)LuaRef.lua_tonumber(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).height = (float)LuaRef.lua_tonumber(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isStopped = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_desiredVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewNavMeshAgent newNavMeshAgent = (NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			newNavMeshAgent.desiredVelocity = val;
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updatePosition = LuaRef.lua_toboolean(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateRotation = LuaRef.lua_toboolean(L, 2);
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
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateUpAxis = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).startAction = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_arriveAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).arriveAction = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stopAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).stopAction = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isWalk(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isWalk = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFindingPath(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFindingPath = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stopCall(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewNavMeshAgent)objectTranslator.FastGetCSObj(L, 1)).stopCall = objectTranslator.GetDelegate<Action<int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_colliderRayStartHeight(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_colliderRayStartHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_colliderRayDistance(IntPtr L)
	{
		try
		{
			((NewNavMeshAgent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_colliderRayDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

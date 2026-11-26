using System;
using Lens.Gameplay.World;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldMovementDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MovementData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 26, 53, 31);
		Utils.RegisterFunc(L, -3, "SetDestinationCalculatePath", _m_SetDestinationCalculatePath);
		Utils.RegisterFunc(L, -3, "SetDestinationUnCalculate", _m_SetDestinationUnCalculate);
		Utils.RegisterFunc(L, -3, "NeedSetDestination", _m_NeedSetDestination);
		Utils.RegisterFunc(L, -3, "StopMove", _m_StopMove);
		Utils.RegisterFunc(L, -3, "StopMoveByType", _m_StopMoveByType);
		Utils.RegisterFunc(L, -3, "RefreshDestination", _m_RefreshDestination);
		Utils.RegisterFunc(L, -3, "AlignAgentPosition", _m_AlignAgentPosition);
		Utils.RegisterFunc(L, -3, "UpdataNextPosition", _m_UpdataNextPosition);
		Utils.RegisterFunc(L, -3, "UpdataNextRotation", _m_UpdataNextRotation);
		Utils.RegisterFunc(L, -3, "SetDestination", _m_SetDestination);
		Utils.RegisterFunc(L, -3, "MoveTo", _m_MoveTo);
		Utils.RegisterFunc(L, -3, "Warp", _m_Warp);
		Utils.RegisterFunc(L, -3, "WarpRotation", _m_WarpRotation);
		Utils.RegisterFunc(L, -3, "ChangeMoveMode", _m_ChangeMoveMode);
		Utils.RegisterFunc(L, -3, "GetMoveMode", _m_GetMoveMode);
		Utils.RegisterFunc(L, -3, "CalculateGravitySpeed", _m_CalculateGravitySpeed);
		Utils.RegisterFunc(L, -3, "InitializeCollision", _m_InitializeCollision);
		Utils.RegisterFunc(L, -3, "DisableCollision", _m_DisableCollision);
		Utils.RegisterFunc(L, -3, "SetControllerHeight", _m_SetControllerHeight);
		Utils.RegisterFunc(L, -3, "SetControllerRadius", _m_SetControllerRadius);
		Utils.RegisterFunc(L, -3, "AddFloatingForce", _m_AddFloatingForce);
		Utils.RegisterFunc(L, -3, "HeightOffsetToFrame", _m_HeightOffsetToFrame);
		Utils.RegisterFunc(L, -3, "SetTargetRotation", _m_SetTargetRotation);
		Utils.RegisterFunc(L, -3, "StopRotate", _m_StopRotate);
		Utils.RegisterFunc(L, -3, "AlignNextRotation", _m_AlignNextRotation);
		Utils.RegisterFunc(L, -3, "RefreshTargetRotation", _m_RefreshTargetRotation);
		Utils.RegisterFunc(L, -2, "insId", _g_get_insId);
		Utils.RegisterFunc(L, -2, "pathPending", _g_get_pathPending);
		Utils.RegisterFunc(L, -2, "pathFinding", _g_get_pathFinding);
		Utils.RegisterFunc(L, -2, "pathing", _g_get_pathing);
		Utils.RegisterFunc(L, -2, "destination", _g_get_destination);
		Utils.RegisterFunc(L, -2, "steeringTarget", _g_get_steeringTarget);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "approachDistance", _g_get_approachDistance);
		Utils.RegisterFunc(L, -2, "moveMode", _g_get_moveMode);
		Utils.RegisterFunc(L, -2, "isMoving", _g_get_isMoving);
		Utils.RegisterFunc(L, -2, "controlVelocity", _g_get_controlVelocity);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "isControlMove", _g_get_isControlMove);
		Utils.RegisterFunc(L, -2, "isHorizontalControlMove", _g_get_isHorizontalControlMove);
		Utils.RegisterFunc(L, -2, "curGravitySpeed", _g_get_curGravitySpeed);
		Utils.RegisterFunc(L, -2, "groundDis", _g_get_groundDis);
		Utils.RegisterFunc(L, -2, "isFallHigh", _g_get_isFallHigh);
		Utils.RegisterFunc(L, -2, "isFloating", _g_get_isFloating);
		Utils.RegisterFunc(L, -2, "touchLayer", _g_get_touchLayer);
		Utils.RegisterFunc(L, -2, "collisionNormal", _g_get_collisionNormal);
		Utils.RegisterFunc(L, -2, "isInSlope", _g_get_isInSlope);
		Utils.RegisterFunc(L, -2, "isCollision", _g_get_isCollision);
		Utils.RegisterFunc(L, -2, "targetRotating", _g_get_targetRotating);
		Utils.RegisterFunc(L, -2, "targetRotation", _g_get_targetRotation);
		Utils.RegisterFunc(L, -2, "stoppingDistance", _g_get_stoppingDistance);
		Utils.RegisterFunc(L, -2, "autoBraking", _g_get_autoBraking);
		Utils.RegisterFunc(L, -2, "updatePosition", _g_get_updatePosition);
		Utils.RegisterFunc(L, -2, "nextPosition", _g_get_nextPosition);
		Utils.RegisterFunc(L, -2, "updateRotation", _g_get_updateRotation);
		Utils.RegisterFunc(L, -2, "nextRotation", _g_get_nextRotation);
		Utils.RegisterFunc(L, -2, "rootMotionVelocity", _g_get_rootMotionVelocity);
		Utils.RegisterFunc(L, -2, "baseSpeed", _g_get_baseSpeed);
		Utils.RegisterFunc(L, -2, "fastRunRatio", _g_get_fastRunRatio);
		Utils.RegisterFunc(L, -2, "longJumpRatio", _g_get_longJumpRatio);
		Utils.RegisterFunc(L, -2, "isFastRun", _g_get_isFastRun);
		Utils.RegisterFunc(L, -2, "isLongJump", _g_get_isLongJump);
		Utils.RegisterFunc(L, -2, "jumpStandardFrameCount", _g_get_jumpStandardFrameCount);
		Utils.RegisterFunc(L, -2, "jumpHeightStandardFrameCount", _g_get_jumpHeightStandardFrameCount);
		Utils.RegisterFunc(L, -2, "fallAniStartFrame", _g_get_fallAniStartFrame);
		Utils.RegisterFunc(L, -2, "fallAniEndFrame", _g_get_fallAniEndFrame);
		Utils.RegisterFunc(L, -2, "fallAniMaxSpeed", _g_get_fallAniMaxSpeed);
		Utils.RegisterFunc(L, -2, "fallAniMinSpeed", _g_get_fallAniMinSpeed);
		Utils.RegisterFunc(L, -2, "gravity", _g_get_gravity);
		Utils.RegisterFunc(L, -2, "resistance", _g_get_resistance);
		Utils.RegisterFunc(L, -2, "mass", _g_get_mass);
		Utils.RegisterFunc(L, -2, "volume", _g_get_volume);
		Utils.RegisterFunc(L, -2, "waterDensity", _g_get_waterDensity);
		Utils.RegisterFunc(L, -2, "fallHighStart", _g_get_fallHighStart);
		Utils.RegisterFunc(L, -2, "collisionMask", _g_get_collisionMask);
		Utils.RegisterFunc(L, -2, "groundedDistance", _g_get_groundedDistance);
		Utils.RegisterFunc(L, -2, "surfaceDis", _g_get_surfaceDis);
		Utils.RegisterFunc(L, -2, "touchLayerChangedHandler", _g_get_touchLayerChangedHandler);
		Utils.RegisterFunc(L, -2, "angularSpeed", _g_get_angularSpeed);
		Utils.RegisterFunc(L, -1, "isMoving", _s_set_isMoving);
		Utils.RegisterFunc(L, -1, "controlVelocity", _s_set_controlVelocity);
		Utils.RegisterFunc(L, -1, "stoppingDistance", _s_set_stoppingDistance);
		Utils.RegisterFunc(L, -1, "autoBraking", _s_set_autoBraking);
		Utils.RegisterFunc(L, -1, "updatePosition", _s_set_updatePosition);
		Utils.RegisterFunc(L, -1, "nextPosition", _s_set_nextPosition);
		Utils.RegisterFunc(L, -1, "updateRotation", _s_set_updateRotation);
		Utils.RegisterFunc(L, -1, "nextRotation", _s_set_nextRotation);
		Utils.RegisterFunc(L, -1, "rootMotionVelocity", _s_set_rootMotionVelocity);
		Utils.RegisterFunc(L, -1, "baseSpeed", _s_set_baseSpeed);
		Utils.RegisterFunc(L, -1, "fastRunRatio", _s_set_fastRunRatio);
		Utils.RegisterFunc(L, -1, "longJumpRatio", _s_set_longJumpRatio);
		Utils.RegisterFunc(L, -1, "isFastRun", _s_set_isFastRun);
		Utils.RegisterFunc(L, -1, "isLongJump", _s_set_isLongJump);
		Utils.RegisterFunc(L, -1, "jumpStandardFrameCount", _s_set_jumpStandardFrameCount);
		Utils.RegisterFunc(L, -1, "jumpHeightStandardFrameCount", _s_set_jumpHeightStandardFrameCount);
		Utils.RegisterFunc(L, -1, "fallAniStartFrame", _s_set_fallAniStartFrame);
		Utils.RegisterFunc(L, -1, "fallAniEndFrame", _s_set_fallAniEndFrame);
		Utils.RegisterFunc(L, -1, "fallAniMaxSpeed", _s_set_fallAniMaxSpeed);
		Utils.RegisterFunc(L, -1, "fallAniMinSpeed", _s_set_fallAniMinSpeed);
		Utils.RegisterFunc(L, -1, "gravity", _s_set_gravity);
		Utils.RegisterFunc(L, -1, "resistance", _s_set_resistance);
		Utils.RegisterFunc(L, -1, "mass", _s_set_mass);
		Utils.RegisterFunc(L, -1, "volume", _s_set_volume);
		Utils.RegisterFunc(L, -1, "waterDensity", _s_set_waterDensity);
		Utils.RegisterFunc(L, -1, "fallHighStart", _s_set_fallHighStart);
		Utils.RegisterFunc(L, -1, "collisionMask", _s_set_collisionMask);
		Utils.RegisterFunc(L, -1, "groundedDistance", _s_set_groundedDistance);
		Utils.RegisterFunc(L, -1, "surfaceDis", _s_set_surfaceDis);
		Utils.RegisterFunc(L, -1, "touchLayerChangedHandler", _s_set_touchLayerChangedHandler);
		Utils.RegisterFunc(L, -1, "angularSpeed", _s_set_angularSpeed);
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
				MovementData o = new MovementData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDestinationCalculatePath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Action<int>>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Vector3 val2);
				Action<int> stopCall = objectTranslator.GetDelegate<Action<int>>(L, 4);
				movementData.SetDestinationCalculatePath(val, val2, stopCall);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				objectTranslator.Get(L, 3, out Vector3 val4);
				movementData.SetDestinationCalculatePath(val3, val4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData.SetDestinationCalculatePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDestinationUnCalculate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<int>>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Action<int> stopCall = objectTranslator.GetDelegate<Action<int>>(L, 3);
				movementData.SetDestinationUnCalculate(val, stopCall);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				movementData.SetDestinationUnCalculate(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData.SetDestinationUnCalculate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NeedSetDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			bool value = movementData.NeedSetDestination(val, val2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopMove(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopMove();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopMoveByType(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int stopType = LuaRef.xlua_tointeger(L, 2);
			movementData.StopMoveByType(stopType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			movementData.RefreshDestination(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AlignAgentPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			Vector3 val3 = movementData.AlignAgentPosition(val, val2);
			objectTranslator.PushUnityEngineVector3(L, val3);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdataNextPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			movementData.UpdataNextPosition(val, deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdataNextRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			movementData.UpdataNextRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<int>>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Action<int> stopCall = objectTranslator.GetDelegate<Action<int>>(L, 3);
				movementData.SetDestination(val, stopCall);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				movementData.SetDestination(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData.SetDestination!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float maxDis = (float)LuaRef.lua_tonumber(L, 3);
				bool value = movementData.MoveTo(val, maxDis);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool value2 = movementData.MoveTo(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData.MoveTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Warp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float maxDis = (float)LuaRef.lua_tonumber(L, 3);
				bool value = movementData.Warp(val, maxDis);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool value2 = movementData.Warp(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MovementData.Warp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WarpRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			movementData.WarpRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeMoveMode(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int moveIndex = LuaRef.xlua_tointeger(L, 2);
			movementData.ChangeMoveMode(moveIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMoveMode(IntPtr L)
	{
		try
		{
			int moveMode = ((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMoveMode();
			LuaRef.xlua_pushinteger(L, moveMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateGravitySpeed(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float speed = (float)LuaRef.lua_tonumber(L, 2);
			float timeScale = (float)LuaRef.lua_tonumber(L, 3);
			float num = movementData.CalculateGravitySpeed(speed, timeScale);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeCollision(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			Transform transform = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			movementData.InitializeCollision(transform);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableCollision(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisableCollision();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllerHeight(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float controllerHeight = (float)LuaRef.lua_tonumber(L, 2);
			movementData.SetControllerHeight(controllerHeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllerRadius(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float controllerRadius = (float)LuaRef.lua_tonumber(L, 2);
			movementData.SetControllerRadius(controllerRadius);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFloatingForce(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float force = (float)LuaRef.lua_tonumber(L, 2);
			movementData.AddFloatingForce(force);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeightOffsetToFrame(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float heightOffset = (float)LuaRef.lua_tonumber(L, 2);
			int value = movementData.HeightOffsetToFrame(heightOffset);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			movementData.SetTargetRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopRotate(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopRotate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AlignNextRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			Quaternion val2 = movementData.AlignNextRotation(angularSpeed: (float)LuaRef.lua_tonumber(L, 3), next: val);
			objectTranslator.PushUnityEngineQuaternion(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			movementData.RefreshTargetRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_insId(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, movementData.insId);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.pathPending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathFinding(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.pathFinding);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathing(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.pathing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_destination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.destination);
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
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.steeringTarget);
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
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, movementData.path);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_approachDistance(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.approachDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, movementData.moveMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMoving(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isMoving);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controlVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.controlVelocity);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.speed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isControlMove(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isControlMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHorizontalControlMove(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isHorizontalControlMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curGravitySpeed(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.curGravitySpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groundDis(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.groundDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFallHigh(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isFallHigh);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFloating(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isFloating);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_touchLayer(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, movementData.touchLayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionNormal(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.collisionNormal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInSlope(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isInSlope);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isCollision(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isCollision);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetRotating(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.targetRotating);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, movementData.targetRotation);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.stoppingDistance);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.autoBraking);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.updatePosition);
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
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.nextPosition);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.updateRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, movementData.nextRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rootMotionVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, movementData.rootMotionVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseSpeed(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.baseSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fastRunRatio(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fastRunRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_longJumpRatio(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.longJumpRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFastRun(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isFastRun);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLongJump(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, movementData.isLongJump);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jumpStandardFrameCount(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.jumpStandardFrameCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jumpHeightStandardFrameCount(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.jumpHeightStandardFrameCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallAniStartFrame(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fallAniStartFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallAniEndFrame(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fallAniEndFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallAniMaxSpeed(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fallAniMaxSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallAniMinSpeed(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fallAniMinSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gravity(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.gravity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_resistance(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.resistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mass(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.mass);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_volume(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.volume);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterDensity(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.waterDensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallHighStart(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.fallHighStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, movementData.collisionMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groundedDistance(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.groundedDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_surfaceDis(IntPtr L)
	{
		try
		{
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.surfaceDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_touchLayerChangedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, movementData.touchLayerChangedHandler);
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
			MovementData movementData = (MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, movementData.angularSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isMoving(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isMoving = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_controlVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			movementData.controlVelocity = val;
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
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stoppingDistance = (float)LuaRef.lua_tonumber(L, 2);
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
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoBraking = LuaRef.lua_toboolean(L, 2);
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
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updatePosition = LuaRef.lua_toboolean(L, 2);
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
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			movementData.nextPosition = val;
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
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateRotation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nextRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			movementData.nextRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rootMotionVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			movementData.rootMotionVelocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseSpeed(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).baseSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fastRunRatio(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fastRunRatio = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_longJumpRatio(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).longJumpRatio = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFastRun(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFastRun = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLongJump(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLongJump = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jumpStandardFrameCount(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).jumpStandardFrameCount = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jumpHeightStandardFrameCount(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).jumpHeightStandardFrameCount = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallAniStartFrame(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallAniStartFrame = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallAniEndFrame(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallAniEndFrame = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallAniMaxSpeed(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallAniMaxSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallAniMinSpeed(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallAniMinSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gravity(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).gravity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_resistance(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).resistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mass(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mass = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_volume(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).volume = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waterDensity(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waterDensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallHighStart(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallHighStart = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collisionMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovementData movementData = (MovementData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LayerMask v);
			movementData.collisionMask = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groundedDistance(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groundedDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_surfaceDis(IntPtr L)
	{
		try
		{
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).surfaceDis = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_touchLayerChangedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MovementData)objectTranslator.FastGetCSObj(L, 1)).touchLayerChangedHandler = objectTranslator.GetDelegate<Action<int, int>>(L, 2);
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
			((MovementData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).angularSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

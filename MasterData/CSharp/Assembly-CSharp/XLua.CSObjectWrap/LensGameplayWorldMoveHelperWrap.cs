using System;
using Lens.Gameplay.World;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldMoveHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MoveHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "InputDirToVelocity", _m_InputDirToVelocity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ToDelta", _m_ToDelta_xlua_st_);
		Utils.RegisterFunc(L, -4, "VelocityToRotation", _m_VelocityToRotation_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeltaLinnerRotate", _m_DeltaLinnerRotate_xlua_st_);
		Utils.RegisterFunc(L, -4, "DampSpeedRateByRemainingDistance", _m_DampSpeedRateByRemainingDistance_xlua_st_);
		Utils.RegisterFunc(L, -4, "DampSpeedRateByDeflection", _m_DampSpeedRateByDeflection_xlua_st_);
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
				MoveHelper o = new MoveHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MoveHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InputDirToVelocity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector2>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMoveMode>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				float speed = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out EMoveMode v);
				Transform dirTran = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				Vector3 val2 = MoveHelper.InputDirToVelocity(val, speed, v, dirTran);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector2>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMoveMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector2 val3);
				float speed2 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out EMoveMode v2);
				Vector3 val4 = MoveHelper.InputDirToVelocity(val3, speed2, v2);
				objectTranslator.PushUnityEngineVector3(L, val4);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector2>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector2 val5);
				float speed3 = (float)LuaRef.lua_tonumber(L, 2);
				Vector3 val6 = MoveHelper.InputDirToVelocity(val5, speed3);
				objectTranslator.PushUnityEngineVector3(L, val6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MoveHelper.InputDirToVelocity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToDelta_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<EMoveMode>(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				objectTranslator.Get(L, 2, out EMoveMode v);
				Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				Vector3 val2 = MoveHelper.ToDelta(val, v, transform);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<EMoveMode>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector2 val3);
				objectTranslator.Get(L, 2, out EMoveMode v2);
				Vector3 val4 = MoveHelper.ToDelta(val3, v2);
				objectTranslator.PushUnityEngineVector3(L, val4);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector2>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector2 val5);
				Vector3 val6 = MoveHelper.ToDelta(val5);
				objectTranslator.PushUnityEngineVector3(L, val6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MoveHelper.ToDelta!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_VelocityToRotation_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<EMoveMode>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out EMoveMode v);
				Quaternion val2 = MoveHelper.VelocityToRotation(val, v);
				objectTranslator.PushUnityEngineQuaternion(L, val2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				Quaternion val4 = MoveHelper.VelocityToRotation(val3);
				objectTranslator.PushUnityEngineQuaternion(L, val4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MoveHelper.VelocityToRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeltaLinnerRotate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Quaternion>(L, 1) && objectTranslator.Assignable<Quaternion>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Quaternion val);
				objectTranslator.Get(L, 2, out Quaternion val2);
				float angularSpeed = (float)LuaRef.lua_tonumber(L, 3);
				Quaternion val3 = MoveHelper.DeltaLinnerRotate(val, val2, angularSpeed);
				objectTranslator.PushUnityEngineQuaternion(L, val3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EMoveMode>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				objectTranslator.Get(L, 2, out Vector3 val5);
				float angularSpeed2 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EMoveMode v);
				Vector3 val6 = MoveHelper.DeltaLinnerRotate(val4, val5, angularSpeed2, v);
				objectTranslator.PushUnityEngineVector3(L, val6);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val7);
				objectTranslator.Get(L, 2, out Vector3 val8);
				float angularSpeed3 = (float)LuaRef.lua_tonumber(L, 3);
				Vector3 val9 = MoveHelper.DeltaLinnerRotate(val7, val8, angularSpeed3);
				objectTranslator.PushUnityEngineVector3(L, val9);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.MoveHelper.DeltaLinnerRotate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DampSpeedRateByRemainingDistance_xlua_st_(IntPtr L)
	{
		try
		{
			float remainingSqrDistance = (float)LuaRef.lua_tonumber(L, 1);
			float approachDistance = (float)LuaRef.lua_tonumber(L, 2);
			float stoppingDistance = (float)LuaRef.lua_tonumber(L, 3);
			float num = MoveHelper.DampSpeedRateByRemainingDistance(remainingSqrDistance, approachDistance, stoppingDistance);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DampSpeedRateByDeflection_xlua_st_(IntPtr L)
	{
		try
		{
			float originalSpeed = (float)LuaRef.lua_tonumber(L, 1);
			float deflectionAngle = (float)LuaRef.lua_tonumber(L, 2);
			float num = MoveHelper.DampSpeedRateByDeflection(originalSpeed, deflectionAngle);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

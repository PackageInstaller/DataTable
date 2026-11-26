using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMoveSystemDoMoveStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DoMoveState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 18, 18);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "CurrentSpeed", _g_get_CurrentSpeed);
		Utils.RegisterFunc(L, -2, "TargetSpeed", _g_get_TargetSpeed);
		Utils.RegisterFunc(L, -2, "CurrentDirection", _g_get_CurrentDirection);
		Utils.RegisterFunc(L, -2, "TargetDirection", _g_get_TargetDirection);
		Utils.RegisterFunc(L, -2, "CurrentVelocity", _g_get_CurrentVelocity);
		Utils.RegisterFunc(L, -2, "TargetVelocity", _g_get_TargetVelocity);
		Utils.RegisterFunc(L, -2, "CurrentRotation", _g_get_CurrentRotation);
		Utils.RegisterFunc(L, -2, "TargetRotation", _g_get_TargetRotation);
		Utils.RegisterFunc(L, -2, "Destination", _g_get_Destination);
		Utils.RegisterFunc(L, -2, "NeedRotateWithRootOffset", _g_get_NeedRotateWithRootOffset);
		Utils.RegisterFunc(L, -2, "LocomotionX", _g_get_LocomotionX);
		Utils.RegisterFunc(L, -2, "LocomotionZ", _g_get_LocomotionZ);
		Utils.RegisterFunc(L, -2, "NeedPhysic", _g_get_NeedPhysic);
		Utils.RegisterFunc(L, -2, "TargetMoveType", _g_get_TargetMoveType);
		Utils.RegisterFunc(L, -2, "FsmStateType", _g_get_FsmStateType);
		Utils.RegisterFunc(L, -2, "LastFsmStateType", _g_get_LastFsmStateType);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -1, "CurrentSpeed", _s_set_CurrentSpeed);
		Utils.RegisterFunc(L, -1, "TargetSpeed", _s_set_TargetSpeed);
		Utils.RegisterFunc(L, -1, "CurrentDirection", _s_set_CurrentDirection);
		Utils.RegisterFunc(L, -1, "TargetDirection", _s_set_TargetDirection);
		Utils.RegisterFunc(L, -1, "CurrentVelocity", _s_set_CurrentVelocity);
		Utils.RegisterFunc(L, -1, "TargetVelocity", _s_set_TargetVelocity);
		Utils.RegisterFunc(L, -1, "CurrentRotation", _s_set_CurrentRotation);
		Utils.RegisterFunc(L, -1, "TargetRotation", _s_set_TargetRotation);
		Utils.RegisterFunc(L, -1, "Destination", _s_set_Destination);
		Utils.RegisterFunc(L, -1, "NeedRotateWithRootOffset", _s_set_NeedRotateWithRootOffset);
		Utils.RegisterFunc(L, -1, "LocomotionX", _s_set_LocomotionX);
		Utils.RegisterFunc(L, -1, "LocomotionZ", _s_set_LocomotionZ);
		Utils.RegisterFunc(L, -1, "NeedPhysic", _s_set_NeedPhysic);
		Utils.RegisterFunc(L, -1, "TargetMoveType", _s_set_TargetMoveType);
		Utils.RegisterFunc(L, -1, "FsmStateType", _s_set_FsmStateType);
		Utils.RegisterFunc(L, -1, "LastFsmStateType", _s_set_LastFsmStateType);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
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
				DoMoveState o = new DoMoveState();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MoveSystem.DoMoveState constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentSpeed(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, doMoveState.CurrentSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetSpeed(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, doMoveState.TargetSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, doMoveState.CurrentDirection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, doMoveState.TargetDirection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, doMoveState.CurrentVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, doMoveState.TargetVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, doMoveState.CurrentRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, doMoveState.TargetRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Destination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, doMoveState.Destination);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NeedRotateWithRootOffset(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, doMoveState.NeedRotateWithRootOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LocomotionX(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, doMoveState.LocomotionX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LocomotionZ(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, doMoveState.LocomotionZ);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NeedPhysic(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, doMoveState.NeedPhysic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, doMoveState.TargetMoveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FsmStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, doMoveState.FsmStateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastFsmStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, doMoveState.LastFsmStateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, doMoveState.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			DoMoveState doMoveState = (DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, doMoveState.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CurrentSpeed(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurrentSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TargetSpeed(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TargetSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CurrentDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			doMoveState.CurrentDirection = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TargetDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			doMoveState.TargetDirection = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CurrentVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			doMoveState.CurrentVelocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TargetVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			doMoveState.TargetVelocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CurrentRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			doMoveState.CurrentRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			doMoveState.TargetRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Destination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			doMoveState.Destination = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NeedRotateWithRootOffset(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NeedRotateWithRootOffset = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LocomotionX(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LocomotionX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LocomotionZ(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LocomotionZ = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NeedPhysic(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NeedPhysic = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TargetMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
			doMoveState.TargetMoveType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FsmStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			doMoveState.FsmStateType = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LastFsmStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveState doMoveState = (DoMoveState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			doMoveState.LastFsmStateType = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((DoMoveState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

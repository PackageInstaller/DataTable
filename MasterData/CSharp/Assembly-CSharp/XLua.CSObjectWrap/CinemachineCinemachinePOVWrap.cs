using System;
using Cinemachine;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachinePOVWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachinePOV);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 9, 6);
		Utils.RegisterFunc(L, -3, "UpdateInputAxisProvider", _m_UpdateInputAxisProvider);
		Utils.RegisterFunc(L, -3, "PrePipelineMutateCameraState", _m_PrePipelineMutateCameraState);
		Utils.RegisterFunc(L, -3, "MutateCameraState", _m_MutateCameraState);
		Utils.RegisterFunc(L, -3, "GetRecenterTarget", _m_GetRecenterTarget);
		Utils.RegisterFunc(L, -3, "ForceCameraPosition", _m_ForceCameraPosition);
		Utils.RegisterFunc(L, -3, "OnTransitionFromCamera", _m_OnTransitionFromCamera);
		Utils.RegisterFunc(L, -2, "IsValid", _g_get_IsValid);
		Utils.RegisterFunc(L, -2, "Stage", _g_get_Stage);
		Utils.RegisterFunc(L, -2, "RequiresUserInput", _g_get_RequiresUserInput);
		Utils.RegisterFunc(L, -2, "m_RecenterTarget", _g_get_m_RecenterTarget);
		Utils.RegisterFunc(L, -2, "m_VerticalAxis", _g_get_m_VerticalAxis);
		Utils.RegisterFunc(L, -2, "m_VerticalRecentering", _g_get_m_VerticalRecentering);
		Utils.RegisterFunc(L, -2, "m_HorizontalAxis", _g_get_m_HorizontalAxis);
		Utils.RegisterFunc(L, -2, "m_HorizontalRecentering", _g_get_m_HorizontalRecentering);
		Utils.RegisterFunc(L, -2, "m_ApplyBeforeBody", _g_get_m_ApplyBeforeBody);
		Utils.RegisterFunc(L, -1, "m_RecenterTarget", _s_set_m_RecenterTarget);
		Utils.RegisterFunc(L, -1, "m_VerticalAxis", _s_set_m_VerticalAxis);
		Utils.RegisterFunc(L, -1, "m_VerticalRecentering", _s_set_m_VerticalRecentering);
		Utils.RegisterFunc(L, -1, "m_HorizontalAxis", _s_set_m_HorizontalAxis);
		Utils.RegisterFunc(L, -1, "m_HorizontalRecentering", _s_set_m_HorizontalRecentering);
		Utils.RegisterFunc(L, -1, "m_ApplyBeforeBody", _s_set_m_ApplyBeforeBody);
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
				CinemachinePOV o = new CinemachinePOV();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachinePOV constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateInputAxisProvider(IntPtr L)
	{
		try
		{
			((CinemachinePOV)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateInputAxisProvider();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PrePipelineMutateCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraState v);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachinePOV.PrePipelineMutateCameraState(ref v, deltaTime);
			objectTranslator.Push(L, v);
			objectTranslator.Update(L, 2, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MutateCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraState v);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachinePOV.MutateCameraState(ref v, deltaTime);
			objectTranslator.Push(L, v);
			objectTranslator.Update(L, 2, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecenterTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 recenterTarget = ((CinemachinePOV)objectTranslator.FastGetCSObj(L, 1)).GetRecenterTarget();
			objectTranslator.PushUnityEngineVector2(L, recenterTarget);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceCameraPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			cinemachinePOV.ForceCameraPosition(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnTransitionFromCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera fromCam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			objectTranslator.Get(L, 3, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 4);
			objectTranslator.Get(L, 5, out CinemachineVirtualCameraBase.TransitionParams v);
			bool value = cinemachinePOV.OnTransitionFromCamera(fromCam, val, deltaTime, ref v);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, v);
			objectTranslator.Update(L, 5, v);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsValid(IntPtr L)
	{
		try
		{
			CinemachinePOV cinemachinePOV = (CinemachinePOV)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachinePOV.IsValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Stage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushCinemachineCinemachineCoreStage(L, cinemachinePOV.Stage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RequiresUserInput(IntPtr L)
	{
		try
		{
			CinemachinePOV cinemachinePOV = (CinemachinePOV)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachinePOV.RequiresUserInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_RecenterTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachinePOV.m_RecenterTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_VerticalAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachinePOV.m_VerticalAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_VerticalRecentering(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachinePOV.m_VerticalRecentering);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_HorizontalAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachinePOV.m_HorizontalAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_HorizontalRecentering(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachinePOV.m_HorizontalRecentering);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ApplyBeforeBody(IntPtr L)
	{
		try
		{
			CinemachinePOV cinemachinePOV = (CinemachinePOV)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachinePOV.m_ApplyBeforeBody);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_RecenterTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachinePOV.RecenterTargetMode v);
			cinemachinePOV.m_RecenterTarget = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_VerticalAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AxisState v);
			cinemachinePOV.m_VerticalAxis = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_VerticalRecentering(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AxisState.Recentering v);
			cinemachinePOV.m_VerticalRecentering = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_HorizontalAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AxisState v);
			cinemachinePOV.m_HorizontalAxis = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_HorizontalRecentering(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AxisState.Recentering v);
			cinemachinePOV.m_HorizontalRecentering = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ApplyBeforeBody(IntPtr L)
	{
		try
		{
			((CinemachinePOV)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ApplyBeforeBody = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

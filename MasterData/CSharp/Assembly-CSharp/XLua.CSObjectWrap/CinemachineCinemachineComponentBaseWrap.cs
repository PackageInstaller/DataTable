using System;
using Cinemachine;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineComponentBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachineComponentBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 16, 0);
		Utils.RegisterFunc(L, -3, "PrePipelineMutateCameraState", _m_PrePipelineMutateCameraState);
		Utils.RegisterFunc(L, -3, "MutateCameraState", _m_MutateCameraState);
		Utils.RegisterFunc(L, -3, "OnTransitionFromCamera", _m_OnTransitionFromCamera);
		Utils.RegisterFunc(L, -3, "OnTargetObjectWarped", _m_OnTargetObjectWarped);
		Utils.RegisterFunc(L, -3, "ForceCameraPosition", _m_ForceCameraPosition);
		Utils.RegisterFunc(L, -3, "GetMaxDampTime", _m_GetMaxDampTime);
		Utils.RegisterFunc(L, -2, "VirtualCamera", _g_get_VirtualCamera);
		Utils.RegisterFunc(L, -2, "FollowTarget", _g_get_FollowTarget);
		Utils.RegisterFunc(L, -2, "LookAtTarget", _g_get_LookAtTarget);
		Utils.RegisterFunc(L, -2, "AbstractFollowTargetGroup", _g_get_AbstractFollowTargetGroup);
		Utils.RegisterFunc(L, -2, "FollowTargetGroup", _g_get_FollowTargetGroup);
		Utils.RegisterFunc(L, -2, "FollowTargetPosition", _g_get_FollowTargetPosition);
		Utils.RegisterFunc(L, -2, "FollowTargetRotation", _g_get_FollowTargetRotation);
		Utils.RegisterFunc(L, -2, "AbstractLookAtTargetGroup", _g_get_AbstractLookAtTargetGroup);
		Utils.RegisterFunc(L, -2, "LookAtTargetGroup", _g_get_LookAtTargetGroup);
		Utils.RegisterFunc(L, -2, "LookAtTargetPosition", _g_get_LookAtTargetPosition);
		Utils.RegisterFunc(L, -2, "LookAtTargetRotation", _g_get_LookAtTargetRotation);
		Utils.RegisterFunc(L, -2, "VcamState", _g_get_VcamState);
		Utils.RegisterFunc(L, -2, "IsValid", _g_get_IsValid);
		Utils.RegisterFunc(L, -2, "Stage", _g_get_Stage);
		Utils.RegisterFunc(L, -2, "BodyAppliesAfterAim", _g_get_BodyAppliesAfterAim);
		Utils.RegisterFunc(L, -2, "RequiresUserInput", _g_get_RequiresUserInput);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Cinemachine.CinemachineComponentBase does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PrePipelineMutateCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraState v);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachineComponentBase.PrePipelineMutateCameraState(ref v, deltaTime);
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
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraState v);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachineComponentBase.MutateCameraState(ref v, deltaTime);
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
	private static int _m_OnTransitionFromCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera fromCam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			objectTranslator.Get(L, 3, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 4);
			objectTranslator.Get(L, 5, out CinemachineVirtualCameraBase.TransitionParams v);
			bool value = cinemachineComponentBase.OnTransitionFromCamera(fromCam, val, deltaTime, ref v);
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
	private static int _m_OnTargetObjectWarped(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			objectTranslator.Get(L, 3, out Vector3 val);
			cinemachineComponentBase.OnTargetObjectWarped(target, val);
			return 0;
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
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			cinemachineComponentBase.ForceCameraPosition(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxDampTime(IntPtr L)
	{
		try
		{
			float maxDampTime = ((CinemachineComponentBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxDampTime();
			LuaRef.lua_pushnumber(L, maxDampTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VirtualCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.VirtualCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FollowTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.FollowTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LookAtTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.LookAtTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AbstractFollowTargetGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, cinemachineComponentBase.AbstractFollowTargetGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FollowTargetGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.FollowTargetGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FollowTargetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cinemachineComponentBase.FollowTargetPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FollowTargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, cinemachineComponentBase.FollowTargetRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AbstractLookAtTargetGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, cinemachineComponentBase.AbstractLookAtTargetGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LookAtTargetGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.LookAtTargetGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LookAtTargetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cinemachineComponentBase.LookAtTargetPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LookAtTargetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, cinemachineComponentBase.LookAtTargetRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VcamState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineComponentBase.VcamState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsValid(IntPtr L)
	{
		try
		{
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineComponentBase.IsValid);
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
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushCinemachineCinemachineCoreStage(L, cinemachineComponentBase.Stage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BodyAppliesAfterAim(IntPtr L)
	{
		try
		{
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineComponentBase.BodyAppliesAfterAim);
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
			CinemachineComponentBase cinemachineComponentBase = (CinemachineComponentBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineComponentBase.RequiresUserInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

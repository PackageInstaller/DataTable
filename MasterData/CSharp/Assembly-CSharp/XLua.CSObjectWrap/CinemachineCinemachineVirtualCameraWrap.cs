using System;
using Cinemachine;
using Lens.Framework.Extension;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineVirtualCameraWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachineVirtualCamera);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 7, 6);
		Utils.RegisterFunc(L, -3, "GetMaxDampTime", _m_GetMaxDampTime);
		Utils.RegisterFunc(L, -3, "InternalUpdateCameraState", _m_InternalUpdateCameraState);
		Utils.RegisterFunc(L, -3, "InvalidateComponentPipeline", _m_InvalidateComponentPipeline);
		Utils.RegisterFunc(L, -3, "GetComponentOwner", _m_GetComponentOwner);
		Utils.RegisterFunc(L, -3, "GetComponentPipeline", _m_GetComponentPipeline);
		Utils.RegisterFunc(L, -3, "GetCinemachineComponent", _m_GetCinemachineComponent);
		Utils.RegisterFunc(L, -3, "OnTargetObjectWarped", _m_OnTargetObjectWarped);
		Utils.RegisterFunc(L, -3, "ForceCameraPosition", _m_ForceCameraPosition);
		Utils.RegisterFunc(L, -3, "OnTransitionFromCamera", _m_OnTransitionFromCamera);
		Utils.RegisterFunc(L, -3, "ResetTarget", _m_ResetTarget);
		Utils.RegisterFunc(L, -2, "State", _g_get_State);
		Utils.RegisterFunc(L, -2, "LookAt", _g_get_LookAt);
		Utils.RegisterFunc(L, -2, "Follow", _g_get_Follow);
		Utils.RegisterFunc(L, -2, "m_LookAt", _g_get_m_LookAt);
		Utils.RegisterFunc(L, -2, "m_Follow", _g_get_m_Follow);
		Utils.RegisterFunc(L, -2, "m_Lens", _g_get_m_Lens);
		Utils.RegisterFunc(L, -2, "m_Transitions", _g_get_m_Transitions);
		Utils.RegisterFunc(L, -1, "LookAt", _s_set_LookAt);
		Utils.RegisterFunc(L, -1, "Follow", _s_set_Follow);
		Utils.RegisterFunc(L, -1, "m_LookAt", _s_set_m_LookAt);
		Utils.RegisterFunc(L, -1, "m_Follow", _s_set_m_Follow);
		Utils.RegisterFunc(L, -1, "m_Lens", _s_set_m_Lens);
		Utils.RegisterFunc(L, -1, "m_Transitions", _s_set_m_Transitions);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 2, 2);
		Utils.RegisterObject(L, translator, -4, "PipelineName", "cm");
		Utils.RegisterFunc(L, -2, "CreatePipelineOverride", _g_get_CreatePipelineOverride);
		Utils.RegisterFunc(L, -2, "DestroyPipelineOverride", _g_get_DestroyPipelineOverride);
		Utils.RegisterFunc(L, -1, "CreatePipelineOverride", _s_set_CreatePipelineOverride);
		Utils.RegisterFunc(L, -1, "DestroyPipelineOverride", _s_set_DestroyPipelineOverride);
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
				CinemachineVirtualCamera o = new CinemachineVirtualCamera();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineVirtualCamera constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxDampTime(IntPtr L)
	{
		try
		{
			float maxDampTime = ((CinemachineVirtualCamera)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxDampTime();
			LuaRef.lua_pushnumber(L, maxDampTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InternalUpdateCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachineVirtualCamera.InternalUpdateCameraState(val, deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvalidateComponentPipeline(IntPtr L)
	{
		try
		{
			((CinemachineVirtualCamera)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvalidateComponentPipeline();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetComponentOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform componentOwner = ((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).GetComponentOwner();
			objectTranslator.Push(L, componentOwner);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetComponentPipeline(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineComponentBase[] componentPipeline = ((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).GetComponentPipeline();
			objectTranslator.Push(L, componentPipeline);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCinemachineComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineCore.Stage val);
			CinemachineComponentBase cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent(val);
			objectTranslator.Push(L, cinemachineComponent);
			return 1;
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
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			objectTranslator.Get(L, 3, out Vector3 val);
			cinemachineVirtualCamera.OnTargetObjectWarped(target, val);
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
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			cinemachineVirtualCamera.ForceCameraPosition(val, val2);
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
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera fromCam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			objectTranslator.Get(L, 3, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 4);
			cinemachineVirtualCamera.OnTransitionFromCamera(fromCam, val, deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera virCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
			{
				Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				virCamera.ResetTarget(target);
				return 0;
			}
			if (num == 1)
			{
				virCamera.ResetTarget();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineVirtualCamera.ResetTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_State(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.State);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LookAt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.LookAt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Follow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.Follow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_LookAt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.m_LookAt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Follow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.m_Follow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Lens(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.m_Lens);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Transitions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineVirtualCamera.m_Transitions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CreatePipelineOverride(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CinemachineVirtualCamera.CreatePipelineOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DestroyPipelineOverride(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CinemachineVirtualCamera.DestroyPipelineOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LookAt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).LookAt = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Follow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).Follow = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_LookAt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).m_LookAt = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Follow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1)).m_Follow = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Lens(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LensSettings v);
			cinemachineVirtualCamera.m_Lens = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Transitions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineVirtualCameraBase.TransitionParams v);
			cinemachineVirtualCamera.m_Transitions = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CreatePipelineOverride(IntPtr L)
	{
		try
		{
			CinemachineVirtualCamera.CreatePipelineOverride = ObjectTranslatorPool.Instance.Find(L).GetDelegate<CinemachineVirtualCamera.CreatePipelineDelegate>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DestroyPipelineOverride(IntPtr L)
	{
		try
		{
			CinemachineVirtualCamera.DestroyPipelineOverride = ObjectTranslatorPool.Instance.Find(L).GetDelegate<CinemachineVirtualCamera.DestroyPipelineDelegate>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

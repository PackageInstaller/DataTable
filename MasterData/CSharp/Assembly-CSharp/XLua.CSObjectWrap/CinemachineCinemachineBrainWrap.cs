using System;
using Cinemachine;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineBrainWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachineBrain);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 17, 12);
		Utils.RegisterFunc(L, -3, "ManualUpdate", _m_ManualUpdate);
		Utils.RegisterFunc(L, -3, "IsLiveInBlend", _m_IsLiveInBlend);
		Utils.RegisterFunc(L, -3, "SetCameraOverride", _m_SetCameraOverride);
		Utils.RegisterFunc(L, -3, "ReleaseCameraOverride", _m_ReleaseCameraOverride);
		Utils.RegisterFunc(L, -3, "ComputeCurrentBlend", _m_ComputeCurrentBlend);
		Utils.RegisterFunc(L, -3, "IsLive", _m_IsLive);
		Utils.RegisterFunc(L, -2, "OutputCamera", _g_get_OutputCamera);
		Utils.RegisterFunc(L, -2, "ControlledObject", _g_get_ControlledObject);
		Utils.RegisterFunc(L, -2, "DefaultWorldUp", _g_get_DefaultWorldUp);
		Utils.RegisterFunc(L, -2, "ActiveVirtualCamera", _g_get_ActiveVirtualCamera);
		Utils.RegisterFunc(L, -2, "IsBlending", _g_get_IsBlending);
		Utils.RegisterFunc(L, -2, "ActiveBlend", _g_get_ActiveBlend);
		Utils.RegisterFunc(L, -2, "CurrentCameraState", _g_get_CurrentCameraState);
		Utils.RegisterFunc(L, -2, "m_ShowDebugText", _g_get_m_ShowDebugText);
		Utils.RegisterFunc(L, -2, "m_ShowCameraFrustum", _g_get_m_ShowCameraFrustum);
		Utils.RegisterFunc(L, -2, "m_IgnoreTimeScale", _g_get_m_IgnoreTimeScale);
		Utils.RegisterFunc(L, -2, "m_WorldUpOverride", _g_get_m_WorldUpOverride);
		Utils.RegisterFunc(L, -2, "m_UpdateMethod", _g_get_m_UpdateMethod);
		Utils.RegisterFunc(L, -2, "m_BlendUpdateMethod", _g_get_m_BlendUpdateMethod);
		Utils.RegisterFunc(L, -2, "m_DefaultBlend", _g_get_m_DefaultBlend);
		Utils.RegisterFunc(L, -2, "m_CustomBlends", _g_get_m_CustomBlends);
		Utils.RegisterFunc(L, -2, "m_CameraCutEvent", _g_get_m_CameraCutEvent);
		Utils.RegisterFunc(L, -2, "m_CameraActivatedEvent", _g_get_m_CameraActivatedEvent);
		Utils.RegisterFunc(L, -1, "ControlledObject", _s_set_ControlledObject);
		Utils.RegisterFunc(L, -1, "ActiveBlend", _s_set_ActiveBlend);
		Utils.RegisterFunc(L, -1, "m_ShowDebugText", _s_set_m_ShowDebugText);
		Utils.RegisterFunc(L, -1, "m_ShowCameraFrustum", _s_set_m_ShowCameraFrustum);
		Utils.RegisterFunc(L, -1, "m_IgnoreTimeScale", _s_set_m_IgnoreTimeScale);
		Utils.RegisterFunc(L, -1, "m_WorldUpOverride", _s_set_m_WorldUpOverride);
		Utils.RegisterFunc(L, -1, "m_UpdateMethod", _s_set_m_UpdateMethod);
		Utils.RegisterFunc(L, -1, "m_BlendUpdateMethod", _s_set_m_BlendUpdateMethod);
		Utils.RegisterFunc(L, -1, "m_DefaultBlend", _s_set_m_DefaultBlend);
		Utils.RegisterFunc(L, -1, "m_CustomBlends", _s_set_m_CustomBlends);
		Utils.RegisterFunc(L, -1, "m_CameraCutEvent", _s_set_m_CameraCutEvent);
		Utils.RegisterFunc(L, -1, "m_CameraActivatedEvent", _s_set_m_CameraActivatedEvent);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 1, 1);
		Utils.RegisterFunc(L, -4, "GetSoloGUIColor", _m_GetSoloGUIColor_xlua_st_);
		Utils.RegisterFunc(L, -2, "SoloCamera", _g_get_SoloCamera);
		Utils.RegisterFunc(L, -1, "SoloCamera", _s_set_SoloCamera);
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
				CinemachineBrain o = new CinemachineBrain();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineBrain constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSoloGUIColor_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Color soloGUIColor = CinemachineBrain.GetSoloGUIColor();
			objectTranslator.PushUnityEngineColor(L, soloGUIColor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualUpdate(IntPtr L)
	{
		try
		{
			((CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ManualUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLiveInBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera vcam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			bool value = cinemachineBrain.IsLiveInBlend(vcam);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			int overrideId = LuaRef.xlua_tointeger(L, 2);
			ICinemachineCamera camA = (ICinemachineCamera)objectTranslator.GetObject(L, 3, typeof(ICinemachineCamera));
			ICinemachineCamera camB = (ICinemachineCamera)objectTranslator.GetObject(L, 4, typeof(ICinemachineCamera));
			float weightB = (float)LuaRef.lua_tonumber(L, 5);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 6);
			int value = cinemachineBrain.SetCameraOverride(overrideId, camA, camB, weightB, deltaTime);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseCameraOverride(IntPtr L)
	{
		try
		{
			CinemachineBrain cinemachineBrain = (CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int overrideId = LuaRef.xlua_tointeger(L, 2);
			cinemachineBrain.ReleaseCameraOverride(overrideId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ComputeCurrentBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			CinemachineBlend outputBlend = (CinemachineBlend)objectTranslator.GetObject(L, 2, typeof(CinemachineBlend));
			int numTopLayersToExclude = LuaRef.xlua_tointeger(L, 3);
			cinemachineBrain.ComputeCurrentBlend(ref outputBlend, numTopLayersToExclude);
			objectTranslator.Push(L, outputBlend);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ICinemachineCamera>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ICinemachineCamera vcam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
				bool dominantChildOnly = LuaRef.lua_toboolean(L, 3);
				bool value = cinemachineBrain.IsLive(vcam, dominantChildOnly);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<ICinemachineCamera>(L, 2))
			{
				ICinemachineCamera vcam2 = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
				bool value2 = cinemachineBrain.IsLive(vcam2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineBrain.IsLive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OutputCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.OutputCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ControlledObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.ControlledObject);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SoloCamera(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, CinemachineBrain.SoloCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultWorldUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cinemachineBrain.DefaultWorldUp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActiveVirtualCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, cinemachineBrain.ActiveVirtualCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsBlending(IntPtr L)
	{
		try
		{
			CinemachineBrain cinemachineBrain = (CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineBrain.IsBlending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActiveBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.ActiveBlend);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.CurrentCameraState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ShowDebugText(IntPtr L)
	{
		try
		{
			CinemachineBrain cinemachineBrain = (CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineBrain.m_ShowDebugText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ShowCameraFrustum(IntPtr L)
	{
		try
		{
			CinemachineBrain cinemachineBrain = (CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineBrain.m_ShowCameraFrustum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IgnoreTimeScale(IntPtr L)
	{
		try
		{
			CinemachineBrain cinemachineBrain = (CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineBrain.m_IgnoreTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_WorldUpOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_WorldUpOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_UpdateMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_UpdateMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BlendUpdateMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_BlendUpdateMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DefaultBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_DefaultBlend);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CustomBlends(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_CustomBlends);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CameraCutEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_CameraCutEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CameraActivatedEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineBrain.m_CameraActivatedEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ControlledObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).ControlledObject = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SoloCamera(IntPtr L)
	{
		try
		{
			CinemachineBrain.SoloCamera = (ICinemachineCamera)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(ICinemachineCamera));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ActiveBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).ActiveBlend = (CinemachineBlend)objectTranslator.GetObject(L, 2, typeof(CinemachineBlend));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ShowDebugText(IntPtr L)
	{
		try
		{
			((CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ShowDebugText = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ShowCameraFrustum(IntPtr L)
	{
		try
		{
			((CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ShowCameraFrustum = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IgnoreTimeScale(IntPtr L)
	{
		try
		{
			((CinemachineBrain)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IgnoreTimeScale = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_WorldUpOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).m_WorldUpOverride = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_UpdateMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineBrain.UpdateMethod v);
			cinemachineBrain.m_UpdateMethod = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BlendUpdateMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineBrain.BrainUpdateMethod v);
			cinemachineBrain.m_BlendUpdateMethod = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DefaultBlend(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain cinemachineBrain = (CinemachineBrain)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineBlendDefinition v);
			cinemachineBrain.m_DefaultBlend = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CustomBlends(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).m_CustomBlends = (CinemachineBlenderSettings)objectTranslator.GetObject(L, 2, typeof(CinemachineBlenderSettings));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CameraCutEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).m_CameraCutEvent = (CinemachineBrain.BrainEvent)objectTranslator.GetObject(L, 2, typeof(CinemachineBrain.BrainEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CameraActivatedEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CinemachineBrain)objectTranslator.FastGetCSObj(L, 1)).m_CameraActivatedEvent = (CinemachineBrain.VcamActivatedEvent)objectTranslator.GetObject(L, 2, typeof(CinemachineBrain.VcamActivatedEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

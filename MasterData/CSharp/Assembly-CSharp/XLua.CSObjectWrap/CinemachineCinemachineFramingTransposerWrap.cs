using System;
using Cinemachine;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineFramingTransposerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachineFramingTransposer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 37, 31);
		Utils.RegisterFunc(L, -3, "OnTargetObjectWarped", _m_OnTargetObjectWarped);
		Utils.RegisterFunc(L, -3, "ForceCameraPosition", _m_ForceCameraPosition);
		Utils.RegisterFunc(L, -3, "GetMaxDampTime", _m_GetMaxDampTime);
		Utils.RegisterFunc(L, -3, "OnTransitionFromCamera", _m_OnTransitionFromCamera);
		Utils.RegisterFunc(L, -3, "MutateCameraState", _m_MutateCameraState);
		Utils.RegisterFunc(L, -2, "IsValid", _g_get_IsValid);
		Utils.RegisterFunc(L, -2, "Stage", _g_get_Stage);
		Utils.RegisterFunc(L, -2, "BodyAppliesAfterAim", _g_get_BodyAppliesAfterAim);
		Utils.RegisterFunc(L, -2, "TrackedPoint", _g_get_TrackedPoint);
		Utils.RegisterFunc(L, -2, "LastBounds", _g_get_LastBounds);
		Utils.RegisterFunc(L, -2, "LastBoundsMatrix", _g_get_LastBoundsMatrix);
		Utils.RegisterFunc(L, -2, "m_TrackedObjectOffset", _g_get_m_TrackedObjectOffset);
		Utils.RegisterFunc(L, -2, "m_LookaheadTime", _g_get_m_LookaheadTime);
		Utils.RegisterFunc(L, -2, "m_LookaheadSmoothing", _g_get_m_LookaheadSmoothing);
		Utils.RegisterFunc(L, -2, "m_LookaheadIgnoreY", _g_get_m_LookaheadIgnoreY);
		Utils.RegisterFunc(L, -2, "m_XDamping", _g_get_m_XDamping);
		Utils.RegisterFunc(L, -2, "m_YDamping", _g_get_m_YDamping);
		Utils.RegisterFunc(L, -2, "m_ZDamping", _g_get_m_ZDamping);
		Utils.RegisterFunc(L, -2, "m_TargetMovementOnly", _g_get_m_TargetMovementOnly);
		Utils.RegisterFunc(L, -2, "m_ScreenX", _g_get_m_ScreenX);
		Utils.RegisterFunc(L, -2, "m_ScreenY", _g_get_m_ScreenY);
		Utils.RegisterFunc(L, -2, "m_CameraDistance", _g_get_m_CameraDistance);
		Utils.RegisterFunc(L, -2, "m_DeadZoneWidth", _g_get_m_DeadZoneWidth);
		Utils.RegisterFunc(L, -2, "m_DeadZoneHeight", _g_get_m_DeadZoneHeight);
		Utils.RegisterFunc(L, -2, "m_DeadZoneDepth", _g_get_m_DeadZoneDepth);
		Utils.RegisterFunc(L, -2, "m_UnlimitedSoftZone", _g_get_m_UnlimitedSoftZone);
		Utils.RegisterFunc(L, -2, "m_SoftZoneWidth", _g_get_m_SoftZoneWidth);
		Utils.RegisterFunc(L, -2, "m_SoftZoneHeight", _g_get_m_SoftZoneHeight);
		Utils.RegisterFunc(L, -2, "m_BiasX", _g_get_m_BiasX);
		Utils.RegisterFunc(L, -2, "m_BiasY", _g_get_m_BiasY);
		Utils.RegisterFunc(L, -2, "m_CenterOnActivate", _g_get_m_CenterOnActivate);
		Utils.RegisterFunc(L, -2, "m_GroupFramingMode", _g_get_m_GroupFramingMode);
		Utils.RegisterFunc(L, -2, "m_AdjustmentMode", _g_get_m_AdjustmentMode);
		Utils.RegisterFunc(L, -2, "m_GroupFramingSize", _g_get_m_GroupFramingSize);
		Utils.RegisterFunc(L, -2, "m_MaxDollyIn", _g_get_m_MaxDollyIn);
		Utils.RegisterFunc(L, -2, "m_MaxDollyOut", _g_get_m_MaxDollyOut);
		Utils.RegisterFunc(L, -2, "m_MinimumDistance", _g_get_m_MinimumDistance);
		Utils.RegisterFunc(L, -2, "m_MaximumDistance", _g_get_m_MaximumDistance);
		Utils.RegisterFunc(L, -2, "m_MinimumFOV", _g_get_m_MinimumFOV);
		Utils.RegisterFunc(L, -2, "m_MaximumFOV", _g_get_m_MaximumFOV);
		Utils.RegisterFunc(L, -2, "m_MinimumOrthoSize", _g_get_m_MinimumOrthoSize);
		Utils.RegisterFunc(L, -2, "m_MaximumOrthoSize", _g_get_m_MaximumOrthoSize);
		Utils.RegisterFunc(L, -1, "m_TrackedObjectOffset", _s_set_m_TrackedObjectOffset);
		Utils.RegisterFunc(L, -1, "m_LookaheadTime", _s_set_m_LookaheadTime);
		Utils.RegisterFunc(L, -1, "m_LookaheadSmoothing", _s_set_m_LookaheadSmoothing);
		Utils.RegisterFunc(L, -1, "m_LookaheadIgnoreY", _s_set_m_LookaheadIgnoreY);
		Utils.RegisterFunc(L, -1, "m_XDamping", _s_set_m_XDamping);
		Utils.RegisterFunc(L, -1, "m_YDamping", _s_set_m_YDamping);
		Utils.RegisterFunc(L, -1, "m_ZDamping", _s_set_m_ZDamping);
		Utils.RegisterFunc(L, -1, "m_TargetMovementOnly", _s_set_m_TargetMovementOnly);
		Utils.RegisterFunc(L, -1, "m_ScreenX", _s_set_m_ScreenX);
		Utils.RegisterFunc(L, -1, "m_ScreenY", _s_set_m_ScreenY);
		Utils.RegisterFunc(L, -1, "m_CameraDistance", _s_set_m_CameraDistance);
		Utils.RegisterFunc(L, -1, "m_DeadZoneWidth", _s_set_m_DeadZoneWidth);
		Utils.RegisterFunc(L, -1, "m_DeadZoneHeight", _s_set_m_DeadZoneHeight);
		Utils.RegisterFunc(L, -1, "m_DeadZoneDepth", _s_set_m_DeadZoneDepth);
		Utils.RegisterFunc(L, -1, "m_UnlimitedSoftZone", _s_set_m_UnlimitedSoftZone);
		Utils.RegisterFunc(L, -1, "m_SoftZoneWidth", _s_set_m_SoftZoneWidth);
		Utils.RegisterFunc(L, -1, "m_SoftZoneHeight", _s_set_m_SoftZoneHeight);
		Utils.RegisterFunc(L, -1, "m_BiasX", _s_set_m_BiasX);
		Utils.RegisterFunc(L, -1, "m_BiasY", _s_set_m_BiasY);
		Utils.RegisterFunc(L, -1, "m_CenterOnActivate", _s_set_m_CenterOnActivate);
		Utils.RegisterFunc(L, -1, "m_GroupFramingMode", _s_set_m_GroupFramingMode);
		Utils.RegisterFunc(L, -1, "m_AdjustmentMode", _s_set_m_AdjustmentMode);
		Utils.RegisterFunc(L, -1, "m_GroupFramingSize", _s_set_m_GroupFramingSize);
		Utils.RegisterFunc(L, -1, "m_MaxDollyIn", _s_set_m_MaxDollyIn);
		Utils.RegisterFunc(L, -1, "m_MaxDollyOut", _s_set_m_MaxDollyOut);
		Utils.RegisterFunc(L, -1, "m_MinimumDistance", _s_set_m_MinimumDistance);
		Utils.RegisterFunc(L, -1, "m_MaximumDistance", _s_set_m_MaximumDistance);
		Utils.RegisterFunc(L, -1, "m_MinimumFOV", _s_set_m_MinimumFOV);
		Utils.RegisterFunc(L, -1, "m_MaximumFOV", _s_set_m_MaximumFOV);
		Utils.RegisterFunc(L, -1, "m_MinimumOrthoSize", _s_set_m_MinimumOrthoSize);
		Utils.RegisterFunc(L, -1, "m_MaximumOrthoSize", _s_set_m_MaximumOrthoSize);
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
				CinemachineFramingTransposer o = new CinemachineFramingTransposer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineFramingTransposer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnTargetObjectWarped(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			objectTranslator.Get(L, 3, out Vector3 val);
			cinemachineFramingTransposer.OnTargetObjectWarped(target, val);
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
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			cinemachineFramingTransposer.ForceCameraPosition(val, val2);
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
			float maxDampTime = ((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxDampTime();
			LuaRef.lua_pushnumber(L, maxDampTime);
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
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera fromCam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			objectTranslator.Get(L, 3, out Vector3 val);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 4);
			objectTranslator.Get(L, 5, out CinemachineVirtualCameraBase.TransitionParams v);
			bool value = cinemachineFramingTransposer.OnTransitionFromCamera(fromCam, val, deltaTime, ref v);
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
	private static int _m_MutateCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraState v);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			cinemachineFramingTransposer.MutateCameraState(ref v, deltaTime);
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
	private static int _g_get_IsValid(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.IsValid);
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
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushCinemachineCinemachineCoreStage(L, cinemachineFramingTransposer.Stage);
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
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.BodyAppliesAfterAim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TrackedPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cinemachineFramingTransposer.TrackedPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastBounds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineBounds(L, cinemachineFramingTransposer.LastBounds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastBoundsMatrix(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineFramingTransposer.LastBoundsMatrix);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_TrackedObjectOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cinemachineFramingTransposer.m_TrackedObjectOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_LookaheadTime(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_LookaheadTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_LookaheadSmoothing(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_LookaheadSmoothing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_LookaheadIgnoreY(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.m_LookaheadIgnoreY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_XDamping(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_XDamping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_YDamping(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_YDamping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ZDamping(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_ZDamping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_TargetMovementOnly(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.m_TargetMovementOnly);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ScreenX(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_ScreenX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ScreenY(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_ScreenY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CameraDistance(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_CameraDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DeadZoneWidth(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_DeadZoneWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DeadZoneHeight(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_DeadZoneHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DeadZoneDepth(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_DeadZoneDepth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_UnlimitedSoftZone(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.m_UnlimitedSoftZone);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_SoftZoneWidth(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_SoftZoneWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_SoftZoneHeight(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_SoftZoneHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BiasX(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_BiasX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BiasY(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_BiasY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CenterOnActivate(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cinemachineFramingTransposer.m_CenterOnActivate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_GroupFramingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineFramingTransposer.m_GroupFramingMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_AdjustmentMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cinemachineFramingTransposer.m_AdjustmentMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_GroupFramingSize(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_GroupFramingSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MaxDollyIn(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MaxDollyIn);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MaxDollyOut(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MaxDollyOut);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MinimumDistance(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MinimumDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MaximumDistance(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MaximumDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MinimumFOV(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MinimumFOV);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MaximumFOV(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MaximumFOV);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MinimumOrthoSize(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MinimumOrthoSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MaximumOrthoSize(IntPtr L)
	{
		try
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cinemachineFramingTransposer.m_MaximumOrthoSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_TrackedObjectOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			cinemachineFramingTransposer.m_TrackedObjectOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_LookaheadTime(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_LookaheadTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_LookaheadSmoothing(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_LookaheadSmoothing = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_LookaheadIgnoreY(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_LookaheadIgnoreY = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_XDamping(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_XDamping = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_YDamping(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_YDamping = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ZDamping(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ZDamping = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_TargetMovementOnly(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_TargetMovementOnly = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ScreenX(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ScreenX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ScreenY(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ScreenY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CameraDistance(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_CameraDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DeadZoneWidth(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_DeadZoneWidth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DeadZoneHeight(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_DeadZoneHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DeadZoneDepth(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_DeadZoneDepth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_UnlimitedSoftZone(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_UnlimitedSoftZone = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_SoftZoneWidth(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_SoftZoneWidth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_SoftZoneHeight(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_SoftZoneHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BiasX(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_BiasX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BiasY(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_BiasY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CenterOnActivate(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_CenterOnActivate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_GroupFramingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineFramingTransposer.FramingMode v);
			cinemachineFramingTransposer.m_GroupFramingMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_AdjustmentMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer cinemachineFramingTransposer = (CinemachineFramingTransposer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CinemachineFramingTransposer.AdjustmentMode v);
			cinemachineFramingTransposer.m_AdjustmentMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_GroupFramingSize(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_GroupFramingSize = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MaxDollyIn(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MaxDollyIn = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MaxDollyOut(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MaxDollyOut = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MinimumDistance(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MinimumDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MaximumDistance(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MaximumDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MinimumFOV(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MinimumFOV = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MaximumFOV(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MaximumFOV = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MinimumOrthoSize(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MinimumOrthoSize = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MaximumOrthoSize(IntPtr L)
	{
		try
		{
			((CinemachineFramingTransposer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MaximumOrthoSize = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

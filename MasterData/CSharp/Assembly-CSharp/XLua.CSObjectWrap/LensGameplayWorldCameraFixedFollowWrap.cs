using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldCameraFixedFollowWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CameraFixedFollow);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 12, 9);
		Utils.RegisterFunc(L, -3, "SwitchControllingEntity", _m_SwitchControllingEntity);
		Utils.RegisterFunc(L, -3, "ZoomInWithTarget", _m_ZoomInWithTarget);
		Utils.RegisterFunc(L, -3, "ZoomOutWithTarget", _m_ZoomOutWithTarget);
		Utils.RegisterFunc(L, -3, "SetFaceOffset", _m_SetFaceOffset);
		Utils.RegisterFunc(L, -3, "PlayOffset", _m_PlayOffset);
		Utils.RegisterFunc(L, -3, "PlayFaceTargetFov", _m_PlayFaceTargetFov);
		Utils.RegisterFunc(L, -3, "PlayDistance", _m_PlayDistance);
		Utils.RegisterFunc(L, -3, "ApplyGamepadPinch", _m_ApplyGamepadPinch);
		Utils.RegisterFunc(L, -3, "ApplyGamepadRotate", _m_ApplyGamepadRotate);
		Utils.RegisterFunc(L, -3, "PlayZoomInAnim", _m_PlayZoomInAnim);
		Utils.RegisterFunc(L, -3, "PlayZoomOutAnim", _m_PlayZoomOutAnim);
		Utils.RegisterFunc(L, -3, "GetNormalCamOffsetConfig", _m_GetNormalCamOffsetConfig);
		Utils.RegisterFunc(L, -3, "GetFaceOffsetConfig", _m_GetFaceOffsetConfig);
		Utils.RegisterFunc(L, -3, "RefreshEntityHipOffset", _m_RefreshEntityHipOffset);
		Utils.RegisterFunc(L, -3, "SetEntityOffset", _m_SetEntityOffset);
		Utils.RegisterFunc(L, -2, "isInFace", _g_get_isInFace);
		Utils.RegisterFunc(L, -2, "normalOffset", _g_get_normalOffset);
		Utils.RegisterFunc(L, -2, "entityOffset", _g_get_entityOffset);
		Utils.RegisterFunc(L, -2, "faceDistanceSpeed", _g_get_faceDistanceSpeed);
		Utils.RegisterFunc(L, -2, "faceMaxDistance", _g_get_faceMaxDistance);
		Utils.RegisterFunc(L, -2, "faceMinDistance", _g_get_faceMinDistance);
		Utils.RegisterFunc(L, -2, "entityHipOffset", _g_get_entityHipOffset);
		Utils.RegisterFunc(L, -2, "faceFOV", _g_get_faceFOV);
		Utils.RegisterFunc(L, -2, "faceAnimTime", _g_get_faceAnimTime);
		Utils.RegisterFunc(L, -2, "delayZoomTime", _g_get_delayZoomTime);
		Utils.RegisterFunc(L, -2, "zoomInAction", _g_get_zoomInAction);
		Utils.RegisterFunc(L, -2, "zoomOutAction", _g_get_zoomOutAction);
		Utils.RegisterFunc(L, -1, "faceDistanceSpeed", _s_set_faceDistanceSpeed);
		Utils.RegisterFunc(L, -1, "faceMaxDistance", _s_set_faceMaxDistance);
		Utils.RegisterFunc(L, -1, "faceMinDistance", _s_set_faceMinDistance);
		Utils.RegisterFunc(L, -1, "entityHipOffset", _s_set_entityHipOffset);
		Utils.RegisterFunc(L, -1, "faceFOV", _s_set_faceFOV);
		Utils.RegisterFunc(L, -1, "faceAnimTime", _s_set_faceAnimTime);
		Utils.RegisterFunc(L, -1, "delayZoomTime", _s_set_delayZoomTime);
		Utils.RegisterFunc(L, -1, "zoomInAction", _s_set_zoomInAction);
		Utils.RegisterFunc(L, -1, "zoomOutAction", _s_set_zoomOutAction);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "FACE_MAX_FOV", 30f);
		Utils.RegisterObject(L, translator, -4, "FACE_MIN_FOV", 20f);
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
				CameraFixedFollow o = new CameraFixedFollow();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollow constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchControllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EEventType>(L, 2) && objectTranslator.Assignable<BaseEventArgs>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EEventType v);
				BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
				bool force = LuaRef.lua_toboolean(L, 4);
				cameraFixedFollow.SwitchControllingEntity(v, args, force);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EEventType>(L, 2) && objectTranslator.Assignable<BaseEventArgs>(L, 3))
			{
				objectTranslator.Get(L, 2, out EEventType v2);
				BaseEventArgs args2 = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
				cameraFixedFollow.SwitchControllingEntity(v2, args2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollow.SwitchControllingEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ZoomInWithTarget(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ZoomInWithTarget();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ZoomOutWithTarget(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool action = LuaRef.lua_toboolean(L, 2);
				cameraFixedFollow.ZoomOutWithTarget(action);
				return 0;
			}
			if (num == 1)
			{
				cameraFixedFollow.ZoomOutWithTarget();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollow.ZoomOutWithTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFaceOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			cameraFixedFollow.SetFaceOffset(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayOffset(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayOffset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayFaceTargetFov(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4))
			{
				float fov = (float)LuaRef.lua_tonumber(L, 2);
				float time = (float)LuaRef.lua_tonumber(L, 3);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				cameraFixedFollow.PlayFaceTargetFov(fov, time, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float fov2 = (float)LuaRef.lua_tonumber(L, 2);
				float time2 = (float)LuaRef.lua_tonumber(L, 3);
				cameraFixedFollow.PlayFaceTargetFov(fov2, time2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollow.PlayFaceTargetFov!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayDistance(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float dis = (float)LuaRef.lua_tonumber(L, 2);
				float time = (float)LuaRef.lua_tonumber(L, 3);
				cameraFixedFollow.PlayDistance(dis, time);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float dis2 = (float)LuaRef.lua_tonumber(L, 2);
				cameraFixedFollow.PlayDistance(dis2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollow.PlayDistance!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyGamepadPinch(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float stickY = (float)LuaRef.lua_tonumber(L, 2);
			cameraFixedFollow.ApplyGamepadPinch(stickY);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyGamepadRotate(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float stickX = (float)LuaRef.lua_tonumber(L, 2);
			float stickY = (float)LuaRef.lua_tonumber(L, 3);
			cameraFixedFollow.ApplyGamepadRotate(stickX, stickY);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayZoomInAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			float fov = (float)LuaRef.lua_tonumber(L, 2);
			float time = (float)LuaRef.lua_tonumber(L, 3);
			objectTranslator.Get(L, 4, out Vector3 val);
			float targetHorValue = (float)LuaRef.lua_tonumber(L, 5);
			float targetVecValue = (float)LuaRef.lua_tonumber(L, 6);
			float dis = (float)LuaRef.lua_tonumber(L, 7);
			cameraFixedFollow.PlayZoomInAnim(fov, time, val, targetHorValue, targetVecValue, dis);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayZoomOutAnim(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayZoomOutAnim();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNormalCamOffsetConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 normalCamOffsetConfig = ((CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1)).GetNormalCamOffsetConfig();
			objectTranslator.PushUnityEngineVector3(L, normalCamOffsetConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFaceOffsetConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 faceOffsetConfig = ((CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1)).GetFaceOffsetConfig();
			objectTranslator.PushUnityEngineVector3(L, faceOffsetConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshEntityHipOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			cameraFixedFollow.RefreshEntityHipOffset(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			cameraFixedFollow.SetEntityOffset(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInFace(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cameraFixedFollow.isInFace);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cameraFixedFollow.normalOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cameraFixedFollow.entityOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceDistanceSpeed(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.faceDistanceSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceMaxDistance(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.faceMaxDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceMinDistance(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.faceMinDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityHipOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, cameraFixedFollow.entityHipOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceFOV(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.faceFOV);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceAnimTime(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.faceAnimTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_delayZoomTime(IntPtr L)
	{
		try
		{
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollow.delayZoomTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomInAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cameraFixedFollow.zoomInAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomOutAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, cameraFixedFollow.zoomOutAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceDistanceSpeed(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).faceDistanceSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceMaxDistance(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).faceMaxDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceMinDistance(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).faceMinDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityHipOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow cameraFixedFollow = (CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			cameraFixedFollow.entityHipOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceFOV(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).faceFOV = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceAnimTime(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).faceAnimTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_delayZoomTime(IntPtr L)
	{
		try
		{
			((CameraFixedFollow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).delayZoomTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomInAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1)).zoomInAction = objectTranslator.GetDelegate<Action<float>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomOutAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CameraFixedFollow)objectTranslator.FastGetCSObj(L, 1)).zoomOutAction = objectTranslator.GetDelegate<Action<float>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

using System;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Story;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayStoryStoryCameraTacticsManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(StoryCameraTacticsManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "GetCameraPos", _m_GetCameraPos);
		Utils.RegisterFunc(L, -3, "SetCameraPos", _m_SetCameraPos);
		Utils.RegisterFunc(L, -3, "GetCameraEuler", _m_GetCameraEuler);
		Utils.RegisterFunc(L, -3, "SetCameraEuler", _m_SetCameraEuler);
		Utils.RegisterFunc(L, -3, "GetCameraQua", _m_GetCameraQua);
		Utils.RegisterFunc(L, -3, "SetCameraQua", _m_SetCameraQua);
		Utils.RegisterFunc(L, -3, "SetCameraDragActive", _m_SetCameraDragActive);
		Utils.RegisterFunc(L, -3, "GetCameraDragIsActive", _m_GetCameraDragIsActive);
		Utils.RegisterFunc(L, -3, "SetCameraActive", _m_SetCameraActive);
		Utils.RegisterFunc(L, -3, "SetCameraPosQua", _m_SetCameraPosQua);
		Utils.RegisterFunc(L, -3, "SetCameraInputDrag", _m_SetCameraInputDrag);
		Utils.RegisterFunc(L, -3, "SetCameraVHByPos", _m_SetCameraVHByPos);
		Utils.RegisterFunc(L, -3, "CopyFramingTransposerTransposerValue", _m_CopyFramingTransposerTransposerValue);
		Utils.RegisterFunc(L, -3, "CopyCinemachineVirtualCameraValue", _m_CopyCinemachineVirtualCameraValue);
		Utils.RegisterFunc(L, -3, "CopyCinemachinePOVValue", _m_CopyCinemachinePOVValue);
		Utils.RegisterFunc(L, -3, "ResetLookAt", _m_ResetLookAt);
		Utils.RegisterFunc(L, -3, "KillTween", _m_KillTween);
		Utils.RegisterFunc(L, -3, "PlayShake", _m_PlayShake);
		Utils.RegisterFunc(L, -3, "SetTargetPosQua", _m_SetTargetPosQua);
		Utils.RegisterFunc(L, -3, "SetFreeRotationCamera", _m_SetFreeRotationCamera);
		Utils.RegisterFunc(L, -3, "SetLookAtPosition", _m_SetLookAtPosition);
		Utils.RegisterFunc(L, -3, "GetLookAtTransfrom", _m_GetLookAtTransfrom);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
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
				StoryCameraTacticsManager o = new StoryCameraTacticsManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.StoryCameraTacticsManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				GameObject cameraPrefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v);
				bool isAutoDispose = LuaRef.lua_toboolean(L, 5);
				bool isSetParent = LuaRef.lua_toboolean(L, 6);
				storyCameraTacticsManager.Initialize(cameraPrefab, parent, v, isAutoDispose, isSetParent);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				GameObject cameraPrefab2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v2);
				bool isAutoDispose2 = LuaRef.lua_toboolean(L, 5);
				storyCameraTacticsManager.Initialize(cameraPrefab2, parent2, v2, isAutoDispose2, isSetParent: false);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.StoryCameraTacticsManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 cameraPos = ((StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1)).GetCameraPos();
			objectTranslator.PushUnityEngineVector3(L, cameraPos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			storyCameraTacticsManager.SetCameraPos(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraEuler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 cameraEuler = ((StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1)).GetCameraEuler();
			objectTranslator.PushUnityEngineVector3(L, cameraEuler);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraEuler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			storyCameraTacticsManager.SetCameraEuler(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraQua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Quaternion cameraQua = ((StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1)).GetCameraQua();
			objectTranslator.PushUnityEngineQuaternion(L, cameraQua);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraQua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			storyCameraTacticsManager.SetCameraQua(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDragActive(IntPtr L)
	{
		try
		{
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool cameraDragActive = LuaRef.lua_toboolean(L, 2);
			storyCameraTacticsManager.SetCameraDragActive(cameraDragActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraDragIsActive(IntPtr L)
	{
		try
		{
			bool cameraDragIsActive = ((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCameraDragIsActive();
			LuaRef.lua_pushboolean(L, cameraDragIsActive);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraActive(IntPtr L)
	{
		try
		{
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool cameraActive = LuaRef.lua_toboolean(L, 2);
			storyCameraTacticsManager.SetCameraActive(cameraActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraPosQua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			storyCameraTacticsManager.SetCameraPosQua(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraInputDrag(IntPtr L)
	{
		try
		{
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float x = (float)LuaRef.lua_tonumber(L, 2);
			float y = (float)LuaRef.lua_tonumber(L, 3);
			storyCameraTacticsManager.SetCameraInputDrag(x, y);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraVHByPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			objectTranslator.Get(L, 4, out Vector3 val3);
			storyCameraTacticsManager.SetCameraVHByPos(val, val2, val3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyFramingTransposerTransposerValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			CinemachineFramingTransposer framingTransposer = (CinemachineFramingTransposer)objectTranslator.GetObject(L, 2, typeof(CinemachineFramingTransposer));
			storyCameraTacticsManager.CopyFramingTransposerTransposerValue(framingTransposer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyCinemachineVirtualCameraValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			CinemachineVirtualCamera virtualCamera = (CinemachineVirtualCamera)objectTranslator.GetObject(L, 2, typeof(CinemachineVirtualCamera));
			storyCameraTacticsManager.CopyCinemachineVirtualCameraValue(virtualCamera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyCinemachinePOVValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			CinemachinePOV cinemachinePOV = (CinemachinePOV)objectTranslator.GetObject(L, 2, typeof(CinemachinePOV));
			storyCameraTacticsManager.CopyCinemachinePOVValue(cinemachinePOV);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLookAt(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLookAt();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KillTween(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).KillTween();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayShake(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				float time = (float)LuaRef.lua_tonumber(L, 2);
				float strength = (float)LuaRef.lua_tonumber(L, 3);
				Action callback = objectTranslator.GetDelegate<Action>(L, 4);
				storyCameraTacticsManager.PlayShake(time, strength, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float time2 = (float)LuaRef.lua_tonumber(L, 2);
				float strength2 = (float)LuaRef.lua_tonumber(L, 3);
				storyCameraTacticsManager.PlayShake(time2, strength2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float time3 = (float)LuaRef.lua_tonumber(L, 2);
				storyCameraTacticsManager.PlayShake(time3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.StoryCameraTacticsManager.PlayShake!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTargetPosQua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			float durationTime = (float)LuaRef.lua_tonumber(L, 4);
			int tweenStyle = LuaRef.xlua_tointeger(L, 5);
			Action callback = objectTranslator.GetDelegate<Action>(L, 6);
			storyCameraTacticsManager.SetTargetPosQua(val, val2, durationTime, tweenStyle, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFreeRotationCamera(IntPtr L)
	{
		try
		{
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float offsetY = (float)LuaRef.lua_tonumber(L, 2);
			float cameraDis = (float)LuaRef.lua_tonumber(L, 3);
			float verticalAxisMax = (float)LuaRef.lua_tonumber(L, 4);
			float verticalAxisMin = (float)LuaRef.lua_tonumber(L, 5);
			storyCameraTacticsManager.SetFreeRotationCamera(offsetY, cameraDis, verticalAxisMax, verticalAxisMin);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager storyCameraTacticsManager = (StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			storyCameraTacticsManager.SetLookAtPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLookAtTransfrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform lookAtTransfrom = ((StoryCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1)).GetLookAtTransfrom();
			objectTranslator.Push(L, lookAtTransfrom);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((StoryCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

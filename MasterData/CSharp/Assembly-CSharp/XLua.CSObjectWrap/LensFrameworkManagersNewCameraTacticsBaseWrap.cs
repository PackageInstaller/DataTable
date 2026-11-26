using System;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.Config;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersNewCameraTacticsBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NewCameraTacticsBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 65, 45, 23);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "RefreshLastFrameEnable", _m_RefreshLastFrameEnable);
		Utils.RegisterFunc(L, -3, "UpdateNode", _m_UpdateNode);
		Utils.RegisterFunc(L, -3, "UpdateLookAtNode", _m_UpdateLookAtNode);
		Utils.RegisterFunc(L, -3, "UpdateFollowNode", _m_UpdateFollowNode);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnSwitchEnter", _m_OnSwitchEnter);
		Utils.RegisterFunc(L, -3, "OnSwitchEnterFinish", _m_OnSwitchEnterFinish);
		Utils.RegisterFunc(L, -3, "OnSwitchExit", _m_OnSwitchExit);
		Utils.RegisterFunc(L, -3, "OnSwitchExitAndComplete", _m_OnSwitchExitAndComplete);
		Utils.RegisterFunc(L, -3, "OnSwitchExitFinish", _m_OnSwitchExitFinish);
		Utils.RegisterFunc(L, -3, "OnEnterBattle", _m_OnEnterBattle);
		Utils.RegisterFunc(L, -3, "OnExitBattle", _m_OnExitBattle);
		Utils.RegisterFunc(L, -3, "CanFlotGunFollow", _m_CanFlotGunFollow);
		Utils.RegisterFunc(L, -3, "OnSetFixFollowCameraOffset", _m_OnSetFixFollowCameraOffset);
		Utils.RegisterFunc(L, -3, "SetCameraPOVHV", _m_SetCameraPOVHV);
		Utils.RegisterFunc(L, -3, "SetCameraOwner", _m_SetCameraOwner);
		Utils.RegisterFunc(L, -3, "GetCameraPovH", _m_GetCameraPovH);
		Utils.RegisterFunc(L, -3, "GetCameraPovV", _m_GetCameraPovV);
		Utils.RegisterFunc(L, -3, "GetCameraTrackedObjectOffset", _m_GetCameraTrackedObjectOffset);
		Utils.RegisterFunc(L, -3, "GetCameraDis", _m_GetCameraDis);
		Utils.RegisterFunc(L, -3, "SetCameraPOVHorizontal", _m_SetCameraPOVHorizontal);
		Utils.RegisterFunc(L, -3, "SetCameraPOVVertical", _m_SetCameraPOVVertical);
		Utils.RegisterFunc(L, -3, "SetCameraSpeed", _m_SetCameraSpeed);
		Utils.RegisterFunc(L, -3, "SetCameraFov", _m_SetCameraFov);
		Utils.RegisterFunc(L, -3, "GetCameraFov", _m_GetCameraFov);
		Utils.RegisterFunc(L, -3, "SetDefaultParams", _m_SetDefaultParams);
		Utils.RegisterFunc(L, -3, "SetPovDefaultParams", _m_SetPovDefaultParams);
		Utils.RegisterFunc(L, -3, "SetCameraDefaultFov", _m_SetCameraDefaultFov);
		Utils.RegisterFunc(L, -3, "SetCameraDefaultOffset", _m_SetCameraDefaultOffset);
		Utils.RegisterFunc(L, -3, "SetCameraDis", _m_SetCameraDis);
		Utils.RegisterFunc(L, -3, "SetCameraMinDis", _m_SetCameraMinDis);
		Utils.RegisterFunc(L, -3, "SetCameraMaxDis", _m_SetCameraMaxDis);
		Utils.RegisterFunc(L, -3, "SetCameraScreen", _m_SetCameraScreen);
		Utils.RegisterFunc(L, -3, "RemoveColliderLayer", _m_RemoveColliderLayer);
		Utils.RegisterFunc(L, -3, "ResetColliderLayer", _m_ResetColliderLayer);
		Utils.RegisterFunc(L, -3, "SetCameraTrackedObjectOffset", _m_SetCameraTrackedObjectOffset);
		Utils.RegisterFunc(L, -3, "SetCameraDamping", _m_SetCameraDamping);
		Utils.RegisterFunc(L, -3, "SetDamping", _m_SetDamping);
		Utils.RegisterFunc(L, -3, "GetCameraDamping", _m_GetCameraDamping);
		Utils.RegisterFunc(L, -3, "SetCameraRotateX", _m_SetCameraRotateX);
		Utils.RegisterFunc(L, -3, "SetCameraRotateY", _m_SetCameraRotateY);
		Utils.RegisterFunc(L, -3, "SetCameraDutch", _m_SetCameraDutch);
		Utils.RegisterFunc(L, -3, "SetCameraControlWithMouse", _m_SetCameraControlWithMouse);
		Utils.RegisterFunc(L, -3, "SetFreezePinch", _m_SetFreezePinch);
		Utils.RegisterFunc(L, -3, "SetPriority", _m_SetPriority);
		Utils.RegisterFunc(L, -3, "SetEnabled", _m_SetEnabled);
		Utils.RegisterFunc(L, -3, "ShakeCamera", _m_ShakeCamera);
		Utils.RegisterFunc(L, -3, "StopShakeCamera", _m_StopShakeCamera);
		Utils.RegisterFunc(L, -3, "SetSoftZoneWidth", _m_SetSoftZoneWidth);
		Utils.RegisterFunc(L, -3, "SetSoftZoneHeight", _m_SetSoftZoneHeight);
		Utils.RegisterFunc(L, -3, "SetCameraState", _m_SetCameraState);
		Utils.RegisterFunc(L, -3, "GetPOV", _m_GetPOV);
		Utils.RegisterFunc(L, -3, "GetTransposer", _m_GetTransposer);
		Utils.RegisterFunc(L, -3, "GetVirtualCamera", _m_GetVirtualCamera);
		Utils.RegisterFunc(L, -3, "PlayBehavior", _m_PlayBehavior);
		Utils.RegisterFunc(L, -3, "ResetBehavior", _m_ResetBehavior);
		Utils.RegisterFunc(L, -3, "ResetAllBehavior", _m_ResetAllBehavior);
		Utils.RegisterFunc(L, -3, "StopBehavior", _m_StopBehavior);
		Utils.RegisterFunc(L, -3, "StopAllBehavior", _m_StopAllBehavior);
		Utils.RegisterFunc(L, -3, "CompleteAllBehavior", _m_CompleteAllBehavior);
		Utils.RegisterFunc(L, -3, "SwitchPlayOffset", _m_SwitchPlayOffset);
		Utils.RegisterFunc(L, -2, "enable", _g_get_enable);
		Utils.RegisterFunc(L, -2, "lastFrameEnable", _g_get_lastFrameEnable);
		Utils.RegisterFunc(L, -2, "editorIsBlending", _g_get_editorIsBlending);
		Utils.RegisterFunc(L, -2, "cameraState", _g_get_cameraState);
		Utils.RegisterFunc(L, -2, "CameraComponents", _g_get_CameraComponents);
		Utils.RegisterFunc(L, -2, "DefaultFOV", _g_get_DefaultFOV);
		Utils.RegisterFunc(L, -2, "DefaultDutch", _g_get_DefaultDutch);
		Utils.RegisterFunc(L, -2, "DefaultDis", _g_get_DefaultDis);
		Utils.RegisterFunc(L, -2, "DefaultDamping", _g_get_DefaultDamping);
		Utils.RegisterFunc(L, -2, "DefaultSoftZoneWidth", _g_get_DefaultSoftZoneWidth);
		Utils.RegisterFunc(L, -2, "DefaultSoftZoneHeight", _g_get_DefaultSoftZoneHeight);
		Utils.RegisterFunc(L, -2, "DefaultOffset", _g_get_DefaultOffset);
		Utils.RegisterFunc(L, -2, "DefaultCameraOffset", _g_get_DefaultCameraOffset);
		Utils.RegisterFunc(L, -2, "DefaultMinX", _g_get_DefaultMinX);
		Utils.RegisterFunc(L, -2, "DefaultMaxX", _g_get_DefaultMaxX);
		Utils.RegisterFunc(L, -2, "DefaultMinY", _g_get_DefaultMinY);
		Utils.RegisterFunc(L, -2, "DefaultMaxY", _g_get_DefaultMaxY);
		Utils.RegisterFunc(L, -2, "DefaultScreenX", _g_get_DefaultScreenX);
		Utils.RegisterFunc(L, -2, "DefaultScreenY", _g_get_DefaultScreenY);
		Utils.RegisterFunc(L, -2, "DefaultVerticalMaxSpeed", _g_get_DefaultVerticalMaxSpeed);
		Utils.RegisterFunc(L, -2, "DefaultHorizontalMaxSpeed", _g_get_DefaultHorizontalMaxSpeed);
		Utils.RegisterFunc(L, -2, "defaultColliderLayerMask", _g_get_defaultColliderLayerMask);
		Utils.RegisterFunc(L, -2, "DefaultCameraPriorityType", _g_get_DefaultCameraPriorityType);
		Utils.RegisterFunc(L, -2, "postion", _g_get_postion);
		Utils.RegisterFunc(L, -2, "rotation", _g_get_rotation);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "cameraTacticsId", _g_get_cameraTacticsId);
		Utils.RegisterFunc(L, -2, "cameraType", _g_get_cameraType);
		Utils.RegisterFunc(L, -2, "cameraPriorityType", _g_get_cameraPriorityType);
		Utils.RegisterFunc(L, -2, "cinemachineCameraPrefab", _g_get_cinemachineCameraPrefab);
		Utils.RegisterFunc(L, -2, "cineMachineCamera", _g_get_cineMachineCamera);
		Utils.RegisterFunc(L, -2, "pov", _g_get_pov);
		Utils.RegisterFunc(L, -2, "transposer", _g_get_transposer);
		Utils.RegisterFunc(L, -2, "inputProvider", _g_get_inputProvider);
		Utils.RegisterFunc(L, -2, "collider", _g_get_collider);
		Utils.RegisterFunc(L, -2, "cinemachineCameraOffset", _g_get_cinemachineCameraOffset);
		Utils.RegisterFunc(L, -2, "colliderProbe", _g_get_colliderProbe);
		Utils.RegisterFunc(L, -2, "freezePinch", _g_get_freezePinch);
		Utils.RegisterFunc(L, -2, "isBlending", _g_get_isBlending);
		Utils.RegisterFunc(L, -2, "defaultConfig", _g_get_defaultConfig);
		Utils.RegisterFunc(L, -2, "blendDefinitionCustom", _g_get_blendDefinitionCustom);
		Utils.RegisterFunc(L, -2, "blendHintDefinitionCustom", _g_get_blendHintDefinitionCustom);
		Utils.RegisterFunc(L, -2, "blendType", _g_get_blendType);
		Utils.RegisterFunc(L, -2, "canRotate", _g_get_canRotate);
		Utils.RegisterFunc(L, -1, "lastFrameEnable", _s_set_lastFrameEnable);
		Utils.RegisterFunc(L, -1, "DefaultCameraPriorityType", _s_set_DefaultCameraPriorityType);
		Utils.RegisterFunc(L, -1, "postion", _s_set_postion);
		Utils.RegisterFunc(L, -1, "rotation", _s_set_rotation);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "cameraTacticsId", _s_set_cameraTacticsId);
		Utils.RegisterFunc(L, -1, "cameraType", _s_set_cameraType);
		Utils.RegisterFunc(L, -1, "cameraPriorityType", _s_set_cameraPriorityType);
		Utils.RegisterFunc(L, -1, "cinemachineCameraPrefab", _s_set_cinemachineCameraPrefab);
		Utils.RegisterFunc(L, -1, "cineMachineCamera", _s_set_cineMachineCamera);
		Utils.RegisterFunc(L, -1, "pov", _s_set_pov);
		Utils.RegisterFunc(L, -1, "transposer", _s_set_transposer);
		Utils.RegisterFunc(L, -1, "inputProvider", _s_set_inputProvider);
		Utils.RegisterFunc(L, -1, "collider", _s_set_collider);
		Utils.RegisterFunc(L, -1, "cinemachineCameraOffset", _s_set_cinemachineCameraOffset);
		Utils.RegisterFunc(L, -1, "colliderProbe", _s_set_colliderProbe);
		Utils.RegisterFunc(L, -1, "freezePinch", _s_set_freezePinch);
		Utils.RegisterFunc(L, -1, "isBlending", _s_set_isBlending);
		Utils.RegisterFunc(L, -1, "defaultConfig", _s_set_defaultConfig);
		Utils.RegisterFunc(L, -1, "blendDefinitionCustom", _s_set_blendDefinitionCustom);
		Utils.RegisterFunc(L, -1, "blendHintDefinitionCustom", _s_set_blendHintDefinitionCustom);
		Utils.RegisterFunc(L, -1, "blendType", _s_set_blendType);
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
				NewCameraTacticsBase o = new NewCameraTacticsBase();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				GameObject cameraPrefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v);
				bool isAutoDispose = LuaRef.lua_toboolean(L, 5);
				bool isSetParent = LuaRef.lua_toboolean(L, 6);
				newCameraTacticsBase.Initialize(cameraPrefab, parent, v, isAutoDispose, isSetParent);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				GameObject cameraPrefab2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v2);
				bool isAutoDispose2 = LuaRef.lua_toboolean(L, 5);
				newCameraTacticsBase.Initialize(cameraPrefab2, parent2, v2, isAutoDispose2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshLastFrameEnable(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshLastFrameEnable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateNode(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateNode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLookAtNode(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateLookAtNode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateFollowNode(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateFollowNode();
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
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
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
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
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
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchEnter(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchEnter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchEnterFinish(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchEnterFinish();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchExit(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchExit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchExitAndComplete(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchExitAndComplete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchExitFinish(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchExitFinish();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterBattle(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitBattle(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanFlotGunFollow(IntPtr L)
	{
		try
		{
			bool value = ((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanFlotGunFollow();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetFixFollowCameraOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			newCameraTacticsBase.OnSetFixFollowCameraOffset(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraPOVHV(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float h = (float)LuaRef.lua_tonumber(L, 2);
			float v = (float)LuaRef.lua_tonumber(L, 3);
			newCameraTacticsBase.SetCameraPOVHV(h, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			Transform cameraOwner = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			newCameraTacticsBase.SetCameraOwner(cameraOwner);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraPovH(IntPtr L)
	{
		try
		{
			float cameraPovH = ((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCameraPovH();
			LuaRef.lua_pushnumber(L, cameraPovH);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraPovV(IntPtr L)
	{
		try
		{
			float cameraPovV = ((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCameraPovV();
			LuaRef.lua_pushnumber(L, cameraPovV);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraTrackedObjectOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 cameraTrackedObjectOffset = ((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).GetCameraTrackedObjectOffset();
			objectTranslator.PushUnityEngineVector3(L, cameraTrackedObjectOffset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraDis(IntPtr L)
	{
		try
		{
			float cameraDis = ((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCameraDis();
			LuaRef.lua_pushnumber(L, cameraDis);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraPOVHorizontal(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float cameraPOVHorizontal = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraPOVHorizontal(cameraPOVHorizontal);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraPOVVertical(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float cameraPOVVertical = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraPOVVertical(cameraPOVVertical);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraSpeed(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float num = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraSpeed(num);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraFov(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float cameraFov = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraFov(cameraFov);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraFov(IntPtr L)
	{
		try
		{
			float cameraFov = ((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCameraFov();
			LuaRef.lua_pushnumber(L, cameraFov);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDefaultParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			NewCameraTacticsBase defaultParams = (NewCameraTacticsBase)objectTranslator.GetObject(L, 2, typeof(NewCameraTacticsBase));
			newCameraTacticsBase.SetDefaultParams(defaultParams);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPovDefaultParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			NewCameraTacticsBase povDefaultParams = (NewCameraTacticsBase)objectTranslator.GetObject(L, 2, typeof(NewCameraTacticsBase));
			newCameraTacticsBase.SetPovDefaultParams(povDefaultParams);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDefaultFov(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float cameraDefaultFov = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraDefaultFov(cameraDefaultFov);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDefaultOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool isApply = LuaRef.lua_toboolean(L, 3);
			newCameraTacticsBase.SetCameraDefaultOffset(val, isApply);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDis(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float num2 = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsoult = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraDis(num2, isAbsoult);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float num3 = (float)LuaRef.lua_tonumber(L, 2);
				newCameraTacticsBase.SetCameraDis(num3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraDis!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraMinDis(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float num2 = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsoult = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraMinDis(num2, isAbsoult);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float num3 = (float)LuaRef.lua_tonumber(L, 2);
				newCameraTacticsBase.SetCameraMinDis(num3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraMinDis!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraMaxDis(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float num2 = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsoult = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraMaxDis(num2, isAbsoult);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float num3 = (float)LuaRef.lua_tonumber(L, 2);
				newCameraTacticsBase.SetCameraMaxDis(num3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraMaxDis!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraScreen(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float x = (float)LuaRef.lua_tonumber(L, 2);
				float y = (float)LuaRef.lua_tonumber(L, 3);
				bool isAbsoult = LuaRef.lua_toboolean(L, 4);
				newCameraTacticsBase.SetCameraScreen(x, y, isAbsoult);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float x2 = (float)LuaRef.lua_tonumber(L, 2);
				float y2 = (float)LuaRef.lua_tonumber(L, 3);
				newCameraTacticsBase.SetCameraScreen(x2, y2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraScreen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveColliderLayer(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layerName = Lua.lua_tostring(L, 2);
			newCameraTacticsBase.RemoveColliderLayer(layerName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetColliderLayer(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetColliderLayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraTrackedObjectOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool isAbsoult = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraTrackedObjectOffset(val, isAbsoult);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				newCameraTacticsBase.SetCameraTrackedObjectOffset(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraTrackedObjectOffset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDamping(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float percent = (float)LuaRef.lua_tonumber(L, 2);
				bool reset = LuaRef.lua_toboolean(L, 3);
				bool changeX = LuaRef.lua_toboolean(L, 4);
				newCameraTacticsBase.SetCameraDamping(percent, reset, changeX);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				newCameraTacticsBase.SetCameraDamping(val);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraDamping!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDamping(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float x = (float)LuaRef.lua_tonumber(L, 2);
			float y = (float)LuaRef.lua_tonumber(L, 3);
			float z = (float)LuaRef.lua_tonumber(L, 4);
			float upTime = (float)LuaRef.lua_tonumber(L, 5);
			float downTime = (float)LuaRef.lua_tonumber(L, 6);
			newCameraTacticsBase.SetDamping(x, y, z, upTime, downTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraDamping(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 cameraDamping = ((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).GetCameraDamping();
			objectTranslator.PushUnityEngineVector3(L, cameraDamping);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraRotateX(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float rotate = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsolute = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraRotateX(rotate, isAbsolute);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float rotate2 = (float)LuaRef.lua_tonumber(L, 2);
				newCameraTacticsBase.SetCameraRotateX(rotate2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraRotateX!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraRotateY(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float rotate = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsolute = LuaRef.lua_toboolean(L, 3);
				newCameraTacticsBase.SetCameraRotateY(rotate, isAbsolute);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float rotate2 = (float)LuaRef.lua_tonumber(L, 2);
				newCameraTacticsBase.SetCameraRotateY(rotate2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.SetCameraRotateY!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraDutch(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float cameraDutch = (float)LuaRef.lua_tonumber(L, 2);
			newCameraTacticsBase.SetCameraDutch(cameraDutch);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraControlWithMouse(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool cameraControlWithMouse = LuaRef.lua_toboolean(L, 2);
			newCameraTacticsBase.SetCameraControlWithMouse(cameraControlWithMouse);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFreezePinch(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool freezePinch = LuaRef.lua_toboolean(L, 2);
			newCameraTacticsBase.SetFreezePinch(freezePinch);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPriority(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int priority = LuaRef.xlua_tointeger(L, 2);
			newCameraTacticsBase.SetPriority(priority);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnabled(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enabled = LuaRef.lua_toboolean(L, 2);
			newCameraTacticsBase.SetEnabled(enabled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShakeCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<CameraShakeData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out CameraShakeData v);
				float time = (float)LuaRef.lua_tonumber(L, 3);
				newCameraTacticsBase.ShakeCamera(v, time);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CameraShakeData>(L, 2))
			{
				objectTranslator.Get(L, 2, out CameraShakeData v2);
				newCameraTacticsBase.ShakeCamera(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.ShakeCamera!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopShakeCamera(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopShakeCamera();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSoftZoneWidth(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float percent = (float)LuaRef.lua_tonumber(L, 2);
			bool reset = LuaRef.lua_toboolean(L, 3);
			newCameraTacticsBase.SetSoftZoneWidth(percent, reset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSoftZoneHeight(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float height = (float)LuaRef.lua_tonumber(L, 2);
			bool reset = LuaRef.lua_toboolean(L, 3);
			newCameraTacticsBase.SetSoftZoneHeight(height, reset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECameraState v);
			newCameraTacticsBase.SetCameraState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPOV(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachinePOV pOV = ((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).GetPOV();
			objectTranslator.Push(L, pOV);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTransposer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineFramingTransposer transposer = ((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).GetTransposer();
			objectTranslator.Push(L, transposer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVirtualCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCamera virtualCamera = ((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).GetVirtualCamera();
			objectTranslator.Push(L, virtualCamera);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayBehavior(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && objectTranslator.Assignable<Action<bool>>(L, 8))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v);
				bool isAbsolute = LuaRef.lua_toboolean(L, 3);
				float target = (float)LuaRef.lua_tonumber(L, 4);
				MyCurve fadeCurve = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				float time = (float)LuaRef.lua_tonumber(L, 6);
				bool unscaleTime = LuaRef.lua_toboolean(L, 7);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 8);
				int value = newCameraTacticsBase.PlayBehavior(v, isAbsolute, target, fadeCurve, time, unscaleTime, callback);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v2);
				bool isAbsolute2 = LuaRef.lua_toboolean(L, 3);
				float target2 = (float)LuaRef.lua_tonumber(L, 4);
				MyCurve fadeCurve2 = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				float time2 = (float)LuaRef.lua_tonumber(L, 6);
				bool unscaleTime2 = LuaRef.lua_toboolean(L, 7);
				int value2 = newCameraTacticsBase.PlayBehavior(v2, isAbsolute2, target2, fadeCurve2, time2, unscaleTime2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && objectTranslator.Assignable<Action<bool>>(L, 8))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v3);
				bool isAbsolute3 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val);
				MyCurve fadeCurve3 = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				float time3 = (float)LuaRef.lua_tonumber(L, 6);
				bool unscaleTime3 = LuaRef.lua_toboolean(L, 7);
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 8);
				int value3 = newCameraTacticsBase.PlayBehavior(v3, isAbsolute3, val, fadeCurve3, time3, unscaleTime3, callback2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v4);
				bool isAbsolute4 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val2);
				MyCurve fadeCurve4 = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				float time4 = (float)LuaRef.lua_tonumber(L, 6);
				bool unscaleTime4 = LuaRef.lua_toboolean(L, 7);
				int value4 = newCameraTacticsBase.PlayBehavior(v4, isAbsolute4, val2, fadeCurve4, time4, unscaleTime4);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.PlayBehavior!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetBehavior(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && objectTranslator.Assignable<MyCurve>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Action<bool>>(L, 6))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v);
				MyCurve fadeCurve = (MyCurve)objectTranslator.GetObject(L, 3, typeof(MyCurve));
				float time = (float)LuaRef.lua_tonumber(L, 4);
				bool unscaleTime = LuaRef.lua_toboolean(L, 5);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 6);
				newCameraTacticsBase.ResetBehavior(v, fadeCurve, time, unscaleTime, callback);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && objectTranslator.Assignable<MyCurve>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v2);
				MyCurve fadeCurve2 = (MyCurve)objectTranslator.GetObject(L, 3, typeof(MyCurve));
				float time2 = (float)LuaRef.lua_tonumber(L, 4);
				bool unscaleTime2 = LuaRef.lua_toboolean(L, 5);
				newCameraTacticsBase.ResetBehavior(v2, fadeCurve2, time2, unscaleTime2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.ResetBehavior!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAllBehavior(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
				newCameraTacticsBase.ResetAllBehavior();
				return 0;
			case 5:
				if (objectTranslator.Assignable<MyCurve>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<bool>>(L, 5))
				{
					MyCurve fadeCurve = (MyCurve)objectTranslator.GetObject(L, 2, typeof(MyCurve));
					float time = (float)LuaRef.lua_tonumber(L, 3);
					bool unscaleTime = LuaRef.lua_toboolean(L, 4);
					Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 5);
					newCameraTacticsBase.ResetAllBehavior(fadeCurve, time, unscaleTime, callback);
					return 0;
				}
				break;
			}
			if (num == 4 && objectTranslator.Assignable<MyCurve>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				MyCurve fadeCurve2 = (MyCurve)objectTranslator.GetObject(L, 2, typeof(MyCurve));
				float time2 = (float)LuaRef.lua_tonumber(L, 3);
				bool unscaleTime2 = LuaRef.lua_toboolean(L, 4);
				newCameraTacticsBase.ResetAllBehavior(fadeCurve2, time2, unscaleTime2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.ResetAllBehavior!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopBehavior(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v);
				int handle = LuaRef.xlua_tointeger(L, 3);
				newCameraTacticsBase.StopBehavior(v, handle);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CameraBehaviorComponent.BehaviorEnum>(L, 2))
			{
				objectTranslator.Get(L, 2, out CameraBehaviorComponent.BehaviorEnum v2);
				newCameraTacticsBase.StopBehavior(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.NewCameraTacticsBase.StopBehavior!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAllBehavior(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAllBehavior();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompleteAllBehavior(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CompleteAllBehavior();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchPlayOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			newCameraTacticsBase.SwitchPlayOffset(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enable(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.enable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastFrameEnable(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.lastFrameEnable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_editorIsBlending(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.editorIsBlending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cameraState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CameraComponents(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.CameraComponents);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultFOV(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultFOV);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultDutch(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultDutch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultDis(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultDamping(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newCameraTacticsBase.DefaultDamping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultSoftZoneWidth(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultSoftZoneWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultSoftZoneHeight(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultSoftZoneHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newCameraTacticsBase.DefaultOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultCameraOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newCameraTacticsBase.DefaultCameraOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultMinX(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultMinX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultMaxX(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultMaxX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultMinY(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultMinY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultMaxY(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultMaxY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultScreenX(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultScreenX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultScreenY(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultScreenY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultVerticalMaxSpeed(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultVerticalMaxSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultHorizontalMaxSpeed(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newCameraTacticsBase.DefaultHorizontalMaxSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultColliderLayerMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.defaultColliderLayerMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultCameraPriorityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.DefaultCameraPriorityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_postion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, newCameraTacticsBase.postion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, newCameraTacticsBase.rotation);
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
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, newCameraTacticsBase.objIndex);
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
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, newCameraTacticsBase.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraTacticsId(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, newCameraTacticsBase.cameraTacticsId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cameraType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraPriorityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cameraPriorityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cinemachineCameraPrefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cinemachineCameraPrefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cineMachineCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cineMachineCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pov(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.pov);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transposer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.transposer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.inputProvider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.collider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cinemachineCameraOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.cinemachineCameraOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colliderProbe(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.colliderProbe);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezePinch(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.freezePinch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isBlending(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.isBlending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.defaultConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendDefinitionCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.blendDefinitionCustom);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendHintDefinitionCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.blendHintDefinitionCustom);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newCameraTacticsBase.blendType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canRotate(IntPtr L)
	{
		try
		{
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, newCameraTacticsBase.canRotate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastFrameEnable(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastFrameEnable = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DefaultCameraPriorityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECameraPriorityType v);
			newCameraTacticsBase.DefaultCameraPriorityType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_postion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			newCameraTacticsBase.postion = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			newCameraTacticsBase.rotation = val;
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
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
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
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cameraTacticsId(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cameraTacticsId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cameraType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECameraType v);
			newCameraTacticsBase.cameraType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cameraPriorityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECameraPriorityType v);
			newCameraTacticsBase.cameraPriorityType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cinemachineCameraPrefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).cinemachineCameraPrefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cineMachineCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).cineMachineCamera = (CinemachineVirtualCamera)objectTranslator.GetObject(L, 2, typeof(CinemachineVirtualCamera));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pov(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).pov = (CinemachinePOV)objectTranslator.GetObject(L, 2, typeof(CinemachinePOV));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_transposer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).transposer = (CinemachineFramingTransposer)objectTranslator.GetObject(L, 2, typeof(CinemachineFramingTransposer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inputProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).inputProvider = (VirtualCameraInputProvider)objectTranslator.GetObject(L, 2, typeof(VirtualCameraInputProvider));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).collider = (WorldCinemachineCollider)objectTranslator.GetObject(L, 2, typeof(WorldCinemachineCollider));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cinemachineCameraOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).cinemachineCameraOffset = (CinemachineCameraOffset)objectTranslator.GetObject(L, 2, typeof(CinemachineCameraOffset));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_colliderProbe(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).colliderProbe = (ColliderProbe)objectTranslator.GetObject(L, 2, typeof(ColliderProbe));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_freezePinch(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).freezePinch = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isBlending(IntPtr L)
	{
		try
		{
			((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isBlending = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1)).defaultConfig = (CameraConfig)objectTranslator.GetObject(L, 2, typeof(CameraConfig));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendDefinitionCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out BlendDefinitionCustom v);
			newCameraTacticsBase.blendDefinitionCustom = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendHintDefinitionCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out BlendHintDefinitionCustom v);
			newCameraTacticsBase.blendHintDefinitionCustom = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase newCameraTacticsBase = (NewCameraTacticsBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EBlendType v);
			newCameraTacticsBase.blendType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

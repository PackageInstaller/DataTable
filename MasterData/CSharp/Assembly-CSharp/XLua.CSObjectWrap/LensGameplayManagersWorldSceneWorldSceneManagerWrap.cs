using System;
using System.Collections.Generic;
using Azur.Gameplay.World.BRG;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Managers.WorldScene.Retile;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersWorldSceneWorldSceneManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldSceneManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 1, 1);
		Utils.RegisterFunc(L, -3, "SetEffectGroupCapacity", _m_SetEffectGroupCapacity);
		Utils.RegisterFunc(L, -3, "RegisterWorldStreamingCmds", _m_RegisterWorldStreamingCmds);
		Utils.RegisterFunc(L, -3, "RegisterOldWorldStreamingCmds", _m_RegisterOldWorldStreamingCmds);
		Utils.RegisterFunc(L, -3, "SetModuleActive", _m_SetModuleActive);
		Utils.RegisterFunc(L, -3, "ActiveNewGPUTerrain", _m_ActiveNewGPUTerrain);
		Utils.RegisterFunc(L, -3, "IsModuleActive", _m_IsModuleActive);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetBillboardInstanceEnable", _m_SetBillboardInstanceEnable);
		Utils.RegisterFunc(L, -3, "RefreshPrefabRetile", _m_RefreshPrefabRetile);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "OnDrawGizmos", _m_OnDrawGizmos);
		Utils.RegisterFunc(L, -3, "SetCameraForGameWithoutGameplay", _m_SetCameraForGameWithoutGameplay);
		Utils.RegisterFunc(L, -3, "TogglePrefabDebugPanel", _m_TogglePrefabDebugPanel);
		Utils.RegisterFunc(L, -2, "m_tracePostion", _g_get_m_tracePostion);
		Utils.RegisterFunc(L, -1, "m_tracePostion", _s_set_m_tracePostion);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 64, 4, 0);
		Utils.RegisterFunc(L, -4, "OpenHLOD", _m_OpenHLOD_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBrgAoiDataProvider", _m_GetBrgAoiDataProvider_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeScene", _m_ChangeScene_xlua_st_);
		Utils.RegisterFunc(L, -4, "TestLoadWorldMap", _m_TestLoadWorldMap_xlua_st_);
		Utils.RegisterFunc(L, -4, "TeleportAndCheckLoading", _m_TeleportAndCheckLoading_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLoadReady", _m_SetLoadReady_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTraceTransform", _m_SetTraceTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "RetileByGlobalConfig", _m_RetileByGlobalConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "FillEmptyConfig", _m_FillEmptyConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnloadCurrentScene", _m_UnloadCurrentScene_xlua_st_);
		Utils.RegisterFunc(L, -4, "Clear", _m_Clear_xlua_st_);
		Utils.RegisterFunc(L, -4, "Enable", _m_Enable_xlua_st_);
		Utils.RegisterFunc(L, -4, "Disable", _m_Disable_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateCurrentPVSLights", _m_UpdateCurrentPVSLights_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterLightUpdate", _m_RegisterLightUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterLightUpdate", _m_UnregisterLightUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateLightIntensityByWeather", _m_UpdateLightIntensityByWeather_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLightContorlGroupEnabled", _m_GetLightContorlGroupEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLightContorlGroupEnabled", _m_SetLightContorlGroupEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRemainderColliderNum", _m_GetRemainderColliderNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPackColliderNum", _m_GetPackColliderNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetReleaseColliderNum", _m_GetReleaseColliderNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddPointColliderProbe", _m_AddPointColliderProbe_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddRayColliderProbe", _m_AddRayColliderProbe_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveColliderProbe", _m_RemoveColliderProbe_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLayeredPosition", _m_AddLayeredPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLayeredPosition", _m_RemoveLayeredPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInCollisionArea", _m_IsInCollisionArea_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSoundTagComponent", _m_GetSoundTagComponent_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeSceneLevel", _m_ChangeSceneLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceUpdateCollider", _m_ForceUpdateCollider_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterPlantCell", _m_RegisterPlantCell_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterPlantCell", _m_UnRegisterPlantCell_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterPlantCullingBounds", _m_RegisterPlantCullingBounds_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterPlantCullingBounds", _m_UnRegisterPlantCullingBounds_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnloadPlant", _m_UnloadPlant_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartFindPath", _m_StartFindPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindNearestNavPoint", _m_FindNearestNavPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindNearestNavPointWithTag", _m_FindNearestNavPointWithTag_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindNearestNavGroundPoint", _m_FindNearestNavGroundPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindNearestNavWaterSurfacePoint", _m_FindNearestNavWaterSurfacePoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTracePostion", _m_GetTracePostion_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPathFinder", _m_GetPathFinder_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSettingsActive", _m_SetSettingsActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSceneWeatherController", _m_GetSceneWeatherController_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLoadingComplete", _m_IsLoadingComplete_xlua_st_);
		Utils.RegisterFunc(L, -4, "Hide", _m_Hide_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsVisible", _m_IsVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "Show", _m_Show_xlua_st_);
		Utils.RegisterFunc(L, -4, "HideLight", _m_HideLight_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowLight", _m_ShowLight_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopUpdate", _m_StopUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResumeUpdate", _m_ResumeUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterSceneSetLayerEvent", _m_RegisterSceneSetLayerEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterSceneSetLayerEvent", _m_UnRegisterSceneSetLayerEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFootstepInfoIndex", _m_GetFootstepInfoIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDefaultLayer", _m_SetDefaultLayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPositionHeight", _m_GetPositionHeight_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAltitudeLimit", _m_GetAltitudeLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPositionHeightIgnoreWaterDepth", _m_GetPositionHeightIgnoreWaterDepth_xlua_st_);
		Utils.RegisterFunc(L, -4, "HaveHeightInfoFile", _m_HaveHeightInfoFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetFrameRate", _m_SetFrameRate_xlua_st_);
		Utils.RegisterFunc(L, -2, "HlodEnable", _g_get_HlodEnable);
		Utils.RegisterFunc(L, -2, "currrentSceneName", _g_get_currrentSceneName);
		Utils.RegisterFunc(L, -2, "currentPlatform", _g_get_currentPlatform);
		Utils.RegisterFunc(L, -2, "BRGProvider", _g_get_BRGProvider);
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
				WorldSceneManager o = new WorldSceneManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEffectGroupCapacity(IntPtr L)
	{
		try
		{
			WorldSceneManager worldSceneManager = (WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int capacity = LuaRef.xlua_tointeger(L, 3);
			worldSceneManager.SetEffectGroupCapacity(index, capacity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterWorldStreamingCmds(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterWorldStreamingCmds();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterOldWorldStreamingCmds(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterOldWorldStreamingCmds();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetModuleActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldSceneManager worldSceneManager = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldSceneManager.Module v);
			bool active = LuaRef.lua_toboolean(L, 3);
			worldSceneManager.SetModuleActive(v, active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveNewGPUTerrain(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldSceneManager worldSceneManager = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldSceneManager.Module v);
			bool active = LuaRef.lua_toboolean(L, 3);
			worldSceneManager.ActiveNewGPUTerrain(v, active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsModuleActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldSceneManager worldSceneManager = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldSceneManager.Module v);
			bool value = worldSceneManager.IsModuleActive(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenHLOD_xlua_st_(IntPtr L)
	{
		try
		{
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldSceneManager worldSceneManager = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<WorldSceneManager>.Options>(L, 2))
			{
				Singleton<WorldSceneManager>.Options options = (Singleton<WorldSceneManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<WorldSceneManager>.Options));
				worldSceneManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				worldSceneManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBillboardInstanceEnable(IntPtr L)
	{
		try
		{
			_ = (WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_toboolean(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBrgAoiDataProvider_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BRGProvider brgAoiDataProvider = WorldSceneManager.GetBrgAoiDataProvider();
			objectTranslator.Push(L, brgAoiDataProvider);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeScene_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lua.lua_tostring(L, 1);
			_ = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			objectTranslator.GetDelegate<Action<float>>(L, 3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TestLoadWorldMap_xlua_st_(IntPtr L)
	{
		try
		{
			LuaRef.xlua_tointeger(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TeleportAndCheckLoading_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
			objectTranslator.GetDelegate<Action<float>>(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLoadReady_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.SetLoadReady();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTraceTransform_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.SetTraceTransform((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RetileByGlobalConfig_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.RetileByGlobalConfig();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillEmptyConfig_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.FillEmptyConfig((RetileConfigs)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RetileConfigs)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPrefabRetile(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshPrefabRetile();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnloadCurrentScene_xlua_st_(IntPtr L)
	{
		try
		{
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<float>>(L, 1))
			{
				WorldSceneManager.Clear(objectTranslator.GetDelegate<Action<float>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				WorldSceneManager.Clear();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.Clear!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Enable_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.Enable();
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
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disable_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.Disable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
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
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCurrentPVSLights_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldSceneManager.UpdateCurrentPVSLights();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterLightUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, Dictionary<int, LightRender.LightData>> o = WorldSceneManager.RegisterLightUpdate(objectTranslator.GetDelegate<Action<int, Dictionary<int, LightRender.LightData>>>(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterLightUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UnregisterLightUpdate(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<int, Dictionary<int, LightRender.LightData>>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLightIntensityByWeather_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UpdateLightIntensityByWeather((float[])ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(float[])));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLightContorlGroupEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			bool lightContorlGroupEnabled = WorldSceneManager.GetLightContorlGroupEnabled(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, lightContorlGroupEnabled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLightContorlGroupEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			int controlGroupId = LuaRef.xlua_tointeger(L, 1);
			bool enabled = LuaRef.lua_toboolean(L, 2);
			WorldSceneManager.SetLightContorlGroupEnabled(controlGroupId, enabled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRemainderColliderNum_xlua_st_(IntPtr L)
	{
		try
		{
			int remainderColliderNum = WorldSceneManager.GetRemainderColliderNum();
			LuaRef.xlua_pushinteger(L, remainderColliderNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPackColliderNum_xlua_st_(IntPtr L)
	{
		try
		{
			int packColliderNum = WorldSceneManager.GetPackColliderNum();
			LuaRef.xlua_pushinteger(L, packColliderNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReleaseColliderNum_xlua_st_(IntPtr L)
	{
		try
		{
			int releaseColliderNum = WorldSceneManager.GetReleaseColliderNum();
			LuaRef.xlua_pushinteger(L, releaseColliderNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPointColliderProbe_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Transform transform = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
				float length = (float)LuaRef.lua_tonumber(L, 2);
				WorldSceneManager.AddPointColliderProbe(transform, length);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Transform>(L, 1))
			{
				WorldSceneManager.AddPointColliderProbe((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.AddPointColliderProbe!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRayColliderProbe_xlua_st_(IntPtr L)
	{
		try
		{
			Transform transform = (Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform));
			float length = (float)LuaRef.lua_tonumber(L, 2);
			WorldSceneManager.AddRayColliderProbe(transform, length);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveColliderProbe_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.RemoveColliderProbe((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLayeredPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			int layerMask = LuaRef.xlua_tointeger(L, 2);
			long n = WorldSceneManager.AddLayeredPosition(val, layerMask);
			LuaRef.lua_pushint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLayeredPosition_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.RemoveLayeredPosition(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInCollisionArea_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Transform>(L, 1))
			{
				bool value = WorldSceneManager.IsInCollisionArea((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)));
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				bool value2 = WorldSceneManager.IsInCollisionArea(val);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.IsInCollisionArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSoundTagComponent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent((Collider)objectTranslator.GetObject(L, 1, typeof(Collider)));
			objectTranslator.Push(L, soundTagComponent);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSceneLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string levelName = Lua.lua_tostring(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			Action<bool, string> callback = objectTranslator.GetDelegate<Action<bool, string>>(L, 3);
			WorldSceneManager.ChangeSceneLevel(levelName, visible, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceUpdateCollider_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.ForceUpdateCollider();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPlantCell_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int id = LuaRef.xlua_tointeger(L, 1);
			PlantPrefabData prefabData = (PlantPrefabData)objectTranslator.GetObject(L, 2, typeof(PlantPrefabData));
			WorldSceneManager.RegisterPlantCell(id, prefabData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterPlantCell_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UnRegisterPlantCell(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPlantCullingBounds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Bounds val);
			int value = WorldSceneManager.RegisterPlantCullingBounds(val);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterPlantCullingBounds_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UnRegisterPlantCullingBounds(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnloadPlant_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UnloadPlant();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartFindPath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 9 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<PathFinder.GraphType>(L, 7) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				Action<List<Vector3>> onPathFound = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind = objectTranslator.GetDelegate<Action>(L, 4);
				float radius = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out PathFinder.GraphType v);
				objectTranslator.Get(L, 8, out PathFinder.ETagFlag v2);
				bool optimizedPath = LuaRef.lua_toboolean(L, 9);
				int value = WorldSceneManager.StartFindPath(val, val2, onPathFound, onPathNotFind, radius, agentWadeDepth, v, v2, optimizedPath);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<PathFinder.GraphType>(L, 7) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 8))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				Action<List<Vector3>> onPathFound2 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind2 = objectTranslator.GetDelegate<Action>(L, 4);
				float radius2 = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth2 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out PathFinder.GraphType v3);
				objectTranslator.Get(L, 8, out PathFinder.ETagFlag v4);
				int value2 = WorldSceneManager.StartFindPath(val3, val4, onPathFound2, onPathNotFind2, radius2, agentWadeDepth2, v3, v4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<PathFinder.GraphType>(L, 7))
			{
				objectTranslator.Get(L, 1, out Vector3 val5);
				objectTranslator.Get(L, 2, out Vector3 val6);
				Action<List<Vector3>> onPathFound3 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind3 = objectTranslator.GetDelegate<Action>(L, 4);
				float radius3 = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth3 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out PathFinder.GraphType v5);
				int value3 = WorldSceneManager.StartFindPath(val5, val6, onPathFound3, onPathNotFind3, radius3, agentWadeDepth3, v5);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out Vector3 val7);
				objectTranslator.Get(L, 2, out Vector3 val8);
				Action<List<Vector3>> onPathFound4 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind4 = objectTranslator.GetDelegate<Action>(L, 4);
				float radius4 = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth4 = (float)LuaRef.lua_tonumber(L, 6);
				int value4 = WorldSceneManager.StartFindPath(val7, val8, onPathFound4, onPathNotFind4, radius4, agentWadeDepth4);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val9);
				objectTranslator.Get(L, 2, out Vector3 val10);
				Action<List<Vector3>> onPathFound5 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind5 = objectTranslator.GetDelegate<Action>(L, 4);
				float radius5 = (float)LuaRef.lua_tonumber(L, 5);
				int value5 = WorldSceneManager.StartFindPath(val9, val10, onPathFound5, onPathNotFind5, radius5);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val11);
				objectTranslator.Get(L, 2, out Vector3 val12);
				Action<List<Vector3>> onPathFound6 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind6 = objectTranslator.GetDelegate<Action>(L, 4);
				int value6 = WorldSceneManager.StartFindPath(val11, val12, onPathFound6, onPathNotFind6);
				LuaRef.xlua_pushinteger(L, value6);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val13);
				objectTranslator.Get(L, 2, out Vector3 val14);
				Action<List<Vector3>> onPathFound7 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				int value7 = WorldSceneManager.StartFindPath(val13, val14, onPathFound7);
				LuaRef.xlua_pushinteger(L, value7);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.StartFindPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindNearestNavPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float radius = (float)LuaRef.lua_tonumber(L, 2);
				float heightRange = (float)LuaRef.lua_tonumber(L, 3);
				int mask = LuaRef.xlua_tointeger(L, 4);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 5);
				bool value = WorldSceneManager.FindNearestNavPoint(val, out var _nearest, radius, heightRange, mask, agentWadeDepth);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, _nearest);
				return 2;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float radius2 = (float)LuaRef.lua_tonumber(L, 2);
				float heightRange2 = (float)LuaRef.lua_tonumber(L, 3);
				int mask2 = LuaRef.xlua_tointeger(L, 4);
				bool value2 = WorldSceneManager.FindNearestNavPoint(val2, out var _nearest2, radius2, heightRange2, mask2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, _nearest2);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				float radius3 = (float)LuaRef.lua_tonumber(L, 2);
				float heightRange3 = (float)LuaRef.lua_tonumber(L, 3);
				bool value3 = WorldSceneManager.FindNearestNavPoint(val3, out var _nearest3, radius3, heightRange3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, _nearest3);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				float radius4 = (float)LuaRef.lua_tonumber(L, 2);
				bool value4 = WorldSceneManager.FindNearestNavPoint(val4, out var _nearest4, radius4);
				LuaRef.lua_pushboolean(L, value4);
				objectTranslator.PushUnityEngineVector3(L, _nearest4);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val5);
				bool value5 = WorldSceneManager.FindNearestNavPoint(val5, out var _nearest5);
				LuaRef.lua_pushboolean(L, value5);
				objectTranslator.PushUnityEngineVector3(L, _nearest5);
				return 2;
			}
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<PathFinder.GraphType>(L, 4) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out Vector3 val6);
				float radius5 = (float)LuaRef.lua_tonumber(L, 2);
				bool onlyXZ = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out PathFinder.GraphType v);
				objectTranslator.Get(L, 5, out PathFinder.ETagFlag v2);
				float agentWadeDepth2 = (float)LuaRef.lua_tonumber(L, 6);
				bool value6 = WorldSceneManager.FindNearestNavPoint(val6, out var nearest, radius5, onlyXZ, v, v2, agentWadeDepth2);
				LuaRef.lua_pushboolean(L, value6);
				objectTranslator.PushUnityEngineVector3(L, nearest);
				return 2;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<PathFinder.GraphType>(L, 4) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val7);
				float radius6 = (float)LuaRef.lua_tonumber(L, 2);
				bool onlyXZ2 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out PathFinder.GraphType v3);
				objectTranslator.Get(L, 5, out PathFinder.ETagFlag v4);
				bool value7 = WorldSceneManager.FindNearestNavPoint(val7, out var nearest2, radius6, onlyXZ2, v3, v4);
				LuaRef.lua_pushboolean(L, value7);
				objectTranslator.PushUnityEngineVector3(L, nearest2);
				return 2;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<PathFinder.GraphType>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val8);
				float radius7 = (float)LuaRef.lua_tonumber(L, 2);
				bool onlyXZ3 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out PathFinder.GraphType v5);
				bool value8 = WorldSceneManager.FindNearestNavPoint(val8, out var nearest3, radius7, onlyXZ3, v5);
				LuaRef.lua_pushboolean(L, value8);
				objectTranslator.PushUnityEngineVector3(L, nearest3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.FindNearestNavPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindNearestNavPointWithTag_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float radius = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out PathFinder.ETagFlag v);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 4);
				bool value = WorldSceneManager.FindNearestNavPointWithTag(val, out var nearestPos, radius, v, agentWadeDepth);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, nearestPos);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PathFinder.ETagFlag>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float radius2 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out PathFinder.ETagFlag v2);
				bool value2 = WorldSceneManager.FindNearestNavPointWithTag(val2, out var nearestPos2, radius2, v2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, nearestPos2);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				float radius3 = (float)LuaRef.lua_tonumber(L, 2);
				bool value3 = WorldSceneManager.FindNearestNavPointWithTag(val3, out var nearestPos3, radius3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, nearestPos3);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				bool value4 = WorldSceneManager.FindNearestNavPointWithTag(val4, out var nearestPos4);
				LuaRef.lua_pushboolean(L, value4);
				objectTranslator.PushUnityEngineVector3(L, nearestPos4);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.FindNearestNavPointWithTag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindNearestNavGroundPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float radius = (float)LuaRef.lua_tonumber(L, 2);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 3);
				bool value = WorldSceneManager.FindNearestNavGroundPoint(val, out var nearestPos, radius, agentWadeDepth);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, nearestPos);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float radius2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = WorldSceneManager.FindNearestNavGroundPoint(val2, out var nearestPos2, radius2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, nearestPos2);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				bool value3 = WorldSceneManager.FindNearestNavGroundPoint(val3, out var nearestPos3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, nearestPos3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.FindNearestNavGroundPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindNearestNavWaterSurfacePoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float radius = (float)LuaRef.lua_tonumber(L, 2);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 3);
				bool value = WorldSceneManager.FindNearestNavWaterSurfacePoint(val, out var nearestPos, radius, agentWadeDepth);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, nearestPos);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float radius2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = WorldSceneManager.FindNearestNavWaterSurfacePoint(val2, out var nearestPos2, radius2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, nearestPos2);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				bool value3 = WorldSceneManager.FindNearestNavWaterSurfacePoint(val3, out var nearestPos3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, nearestPos3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.FindNearestNavWaterSurfacePoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTracePostion_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPathFinder_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PathFinder pathFinder = WorldSceneManager.GetPathFinder();
			objectTranslator.Push(L, pathFinder);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSettingsActive_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.SetSettingsActive(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSceneWeatherController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController sceneWeatherController = WorldSceneManager.GetSceneWeatherController();
			objectTranslator.Push(L, sceneWeatherController);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLoadingComplete_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldSceneManager.IsLoadingComplete((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Hide_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.Hide();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsVisible_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldSceneManager.IsVisible();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Show_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.Show();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideLight_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.HideLight();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowLight_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.ShowLight();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.StopUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.ResumeUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterSceneSetLayerEvent_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.RegisterSceneSetLayerEvent(ObjectTranslatorPool.Instance.Find(L).GetDelegate<SceneSetLayerEvent>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterSceneSetLayerEvent_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.UnRegisterSceneSetLayerEvent(ObjectTranslatorPool.Instance.Find(L).GetDelegate<SceneSetLayerEvent>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFootstepInfoIndex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			WorldSceneManager.GetFootstepInfoIndex(val, out var footstepIndex, out var footGrassIndex);
			LuaRef.xlua_pushuint(L, footstepIndex);
			LuaRef.xlua_pushuint(L, footGrassIndex);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDrawGizmos(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDrawGizmos();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDefaultLayer_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.SetDefaultLayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPositionHeight_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				WorldSceneManager.GetPositionHeight(val, out var height, out var waterDepth);
				LuaRef.lua_pushnumber(L, height);
				LuaRef.lua_pushnumber(L, waterDepth);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				WorldSceneManager.GetPositionHeight(val2, out var height2, out var waterDepth2, out var normal);
				LuaRef.lua_pushnumber(L, height2);
				LuaRef.lua_pushnumber(L, waterDepth2);
				objectTranslator.PushUnityEngineVector3(L, normal);
				return 3;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.WorldSceneManager.GetPositionHeight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAltitudeLimit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			float altitudeLimit = WorldSceneManager.GetAltitudeLimit(val);
			LuaRef.lua_pushnumber(L, altitudeLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPositionHeightIgnoreWaterDepth_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(val);
			LuaRef.lua_pushnumber(L, positionHeightIgnoreWaterDepth);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveHeightInfoFile_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldSceneManager.HaveHeightInfoFile();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFrameRate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldSceneManager.SetFrameRate(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraForGameWithoutGameplay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldSceneManager worldSceneManager = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			Camera cameraForGameWithoutGameplay = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			worldSceneManager.SetCameraForGameWithoutGameplay(cameraForGameWithoutGameplay);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TogglePrefabDebugPanel(IntPtr L)
	{
		try
		{
			((WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TogglePrefabDebugPanel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HlodEnable(IntPtr L)
	{
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currrentSceneName(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, WorldSceneManager.currrentSceneName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentPlatform(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, WorldSceneManager.currentPlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BRGProvider(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, WorldSceneManager.BRGProvider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_tracePostion(IntPtr L)
	{
		try
		{
			_ = (WorldSceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_tracePostion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (WorldSceneManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 _);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

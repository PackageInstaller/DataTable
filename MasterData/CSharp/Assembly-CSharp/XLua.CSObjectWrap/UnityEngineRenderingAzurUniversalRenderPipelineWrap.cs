using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurUniversalRenderPipelineWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UniversalRenderPipeline);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 1, 0);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -2, "defaultSettings", _g_get_defaultSettings);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 24, 23, 16);
		Utils.RegisterFunc(L, -4, "CaptureFrame", _m_CaptureFrame_xlua_st_);
		Utils.RegisterFunc(L, -4, "SwitchUiSceneType", _m_SwitchUiSceneType_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCaptureSMAA", _m_SetCaptureSMAA_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPhotoCaptureRtSize", _m_SetPhotoCaptureRtSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetShadowForceUpdate", _m_SetShadowForceUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMobilePunctualLight", _m_SetMobilePunctualLight_xlua_st_);
		Utils.RegisterFunc(L, -4, "GamePlayEnterStory", _m_GamePlayEnterStory_xlua_st_);
		Utils.RegisterFunc(L, -4, "GamePlayEnterMiniScene", _m_GamePlayEnterMiniScene_xlua_st_);
		Utils.RegisterFunc(L, -4, "InitializeLightConstants_Common", _m_InitializeLightConstants_Common_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceUpdateAsm", _m_ForceUpdateAsm_xlua_st_);
		Utils.RegisterFunc(L, -4, "RestartApplicationUseDx12", _m_RestartApplicationUseDx12_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetQuality", _m_SetQuality_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsGameCamera", _m_IsGameCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLightAttenuationAndSpotDirection", _m_GetLightAttenuationAndSpotDirection_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "k_ShaderTagName", "UniversalPipeline");
		Utils.RegisterObject(L, translator, -4, "DEFAULT_LIGHT_POSITION", UniversalRenderPipeline.DEFAULT_LIGHT_POSITION);
		Utils.RegisterObject(L, translator, -4, "DEFAULT_LIGHT_COLOR", UniversalRenderPipeline.DEFAULT_LIGHT_COLOR);
		Utils.RegisterObject(L, translator, -4, "UE_4DEFAULT_LIGHT_ATTENUATION", UniversalRenderPipeline.UE_4DEFAULT_LIGHT_ATTENUATION);
		Utils.RegisterObject(L, translator, -4, "DEFAULT_LIGHT_ATTENUATION", UniversalRenderPipeline.DEFAULT_LIGHT_ATTENUATION);
		Utils.RegisterObject(L, translator, -4, "DEFAULT_LIGHT_SPOT_DIRECTION", UniversalRenderPipeline.DEFAULT_LIGHT_SPOT_DIRECTION);
		Utils.RegisterObject(L, translator, -4, "DEFAULT_LIGHTS_PROBE_CHANNEL", UniversalRenderPipeline.DEFAULT_LIGHTS_PROBE_CHANNEL);
		Utils.RegisterObject(L, translator, -4, "captureParameters", UniversalRenderPipeline.captureParameters);
		Utils.RegisterFunc(L, -2, "maxNumIterationsEnclosingSphere", _g_get_maxNumIterationsEnclosingSphere);
		Utils.RegisterFunc(L, -2, "maxVisibleAdditionalLights", _g_get_maxVisibleAdditionalLights);
		Utils.RegisterFunc(L, -2, "asset", _g_get_asset);
		Utils.RegisterFunc(L, -2, "maxShadowBias", _g_get_maxShadowBias);
		Utils.RegisterFunc(L, -2, "maxPerObjectLights", _g_get_maxPerObjectLights);
		Utils.RegisterFunc(L, -2, "rootNode", _g_get_rootNode);
		Utils.RegisterFunc(L, -2, "qualityType", _g_get_qualityType);
		Utils.RegisterFunc(L, -2, "isHighQualityUIBuffer", _g_get_isHighQualityUIBuffer);
		Utils.RegisterFunc(L, -2, "supportsDynamicBatching", _g_get_supportsDynamicBatching);
		Utils.RegisterFunc(L, -2, "isLinearOutput", _g_get_isLinearOutput);
		Utils.RegisterFunc(L, -2, "relativeRendering", _g_get_relativeRendering);
		Utils.RegisterFunc(L, -2, "enableLowDepth", _g_get_enableLowDepth);
		Utils.RegisterFunc(L, -2, "supportsHDR", _g_get_supportsHDR);
		Utils.RegisterFunc(L, -2, "useSRPBatcher", _g_get_useSRPBatcher);
		Utils.RegisterFunc(L, -2, "renderScale", _g_get_renderScale);
		Utils.RegisterFunc(L, -2, "uiRenderScale", _g_get_uiRenderScale);
		Utils.RegisterFunc(L, -2, "msaaSampleCount", _g_get_msaaSampleCount);
		Utils.RegisterFunc(L, -2, "reflectProbeUseSceneRenderer", _g_get_reflectProbeUseSceneRenderer);
		Utils.RegisterFunc(L, -2, "rootRelativeSpace", _g_get_rootRelativeSpace);
		Utils.RegisterFunc(L, -2, "renderTargetCache", _g_get_renderTargetCache);
		Utils.RegisterFunc(L, -2, "from", _g_get_from);
		Utils.RegisterFunc(L, -2, "UISceneType", _g_get_UISceneType);
		Utils.RegisterFunc(L, -2, "Tod", _g_get_Tod);
		Utils.RegisterFunc(L, -1, "isHighQualityUIBuffer", _s_set_isHighQualityUIBuffer);
		Utils.RegisterFunc(L, -1, "supportsDynamicBatching", _s_set_supportsDynamicBatching);
		Utils.RegisterFunc(L, -1, "isLinearOutput", _s_set_isLinearOutput);
		Utils.RegisterFunc(L, -1, "relativeRendering", _s_set_relativeRendering);
		Utils.RegisterFunc(L, -1, "enableLowDepth", _s_set_enableLowDepth);
		Utils.RegisterFunc(L, -1, "supportsHDR", _s_set_supportsHDR);
		Utils.RegisterFunc(L, -1, "useSRPBatcher", _s_set_useSRPBatcher);
		Utils.RegisterFunc(L, -1, "renderScale", _s_set_renderScale);
		Utils.RegisterFunc(L, -1, "uiRenderScale", _s_set_uiRenderScale);
		Utils.RegisterFunc(L, -1, "msaaSampleCount", _s_set_msaaSampleCount);
		Utils.RegisterFunc(L, -1, "reflectProbeUseSceneRenderer", _s_set_reflectProbeUseSceneRenderer);
		Utils.RegisterFunc(L, -1, "rootRelativeSpace", _s_set_rootRelativeSpace);
		Utils.RegisterFunc(L, -1, "renderTargetCache", _s_set_renderTargetCache);
		Utils.RegisterFunc(L, -1, "from", _s_set_from);
		Utils.RegisterFunc(L, -1, "UISceneType", _s_set_UISceneType);
		Utils.RegisterFunc(L, -1, "Tod", _s_set_Tod);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<UniversalRenderPipelineAsset>(L, 2))
			{
				UniversalRenderPipeline o = new UniversalRenderPipeline((UniversalRenderPipelineAsset)objectTranslator.GetObject(L, 2, typeof(UniversalRenderPipelineAsset)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.UniversalRenderPipeline constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((UniversalRenderPipeline)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrame_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<Camera>(L, 1) && objectTranslator.Assignable<RenderTexture>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<UnityAction>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
				RenderTexture target = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
				bool capture3D = LuaRef.lua_toboolean(L, 3);
				bool linear = LuaRef.lua_toboolean(L, 4);
				UnityAction onCapture = objectTranslator.GetDelegate<UnityAction>(L, 5);
				bool ignoreTop = LuaRef.lua_toboolean(L, 6);
				UniversalRenderPipeline.CaptureFrame(camera, target, capture3D, linear, onCapture, ignoreTop);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<Camera>(L, 1) && objectTranslator.Assignable<RenderTexture>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<UnityAction>(L, 5))
			{
				Camera camera2 = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
				RenderTexture target2 = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
				bool capture3D2 = LuaRef.lua_toboolean(L, 3);
				bool linear2 = LuaRef.lua_toboolean(L, 4);
				UnityAction onCapture2 = objectTranslator.GetDelegate<UnityAction>(L, 5);
				UniversalRenderPipeline.CaptureFrame(camera2, target2, capture3D2, linear2, onCapture2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.UniversalRenderPipeline.CaptureFrame!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchUiSceneType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out UniversalRenderPipeline.EUISceneType v);
			UniversalRenderPipeline.SwitchUiSceneType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCaptureSMAA_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.SetCaptureSMAA(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPhotoCaptureRtSize_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out RenderTextureDescriptor v);
			UniversalRenderPipeline.SetPhotoCaptureRtSize(ref v);
			objectTranslator.Push(L, v);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShadowForceUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.SetShadowForceUpdate(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMobilePunctualLight_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.SetMobilePunctualLight(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GamePlayEnterStory_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.GamePlayEnterStory(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GamePlayEnterMiniScene_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.GamePlayEnterMiniScene(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeLightConstants_Common_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<NativeArray<VisibleLight>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out NativeArray<VisibleLight> v);
				int lightIndex = LuaRef.xlua_tointeger(L, 2);
				UniversalRenderPipeline.InitializeLightConstants_Common(v, lightIndex, out var lightPos, out var lightColor, out var lightAttenuation, out var lightSpotDir, out var lightOcclusionProbeChannel);
				objectTranslator.PushUnityEngineVector4(L, lightPos);
				objectTranslator.PushUnityEngineVector4(L, lightColor);
				objectTranslator.PushUnityEngineVector4(L, lightAttenuation);
				objectTranslator.PushUnityEngineVector4(L, lightSpotDir);
				objectTranslator.PushUnityEngineVector4(L, lightOcclusionProbeChannel);
				return 5;
			}
			if (num == 3 && objectTranslator.Assignable<NativeArray<VisibleLight>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out NativeArray<VisibleLight> v2);
				int lightIndex2 = LuaRef.xlua_tointeger(L, 2);
				bool useUe4Attenuation = LuaRef.lua_toboolean(L, 3);
				UniversalRenderPipeline.InitializeLightConstants_Common(v2, lightIndex2, out var _lightPos, out var _lightColor, out var _lightAttenuation, out var _lightSpotDir, out var _lightOcclusionProbeChannel, useUe4Attenuation);
				objectTranslator.PushUnityEngineVector4(L, _lightPos);
				objectTranslator.PushUnityEngineVector4(L, _lightColor);
				objectTranslator.PushUnityEngineVector4(L, _lightAttenuation);
				objectTranslator.PushUnityEngineVector4(L, _lightSpotDir);
				objectTranslator.PushUnityEngineVector4(L, _lightOcclusionProbeChannel);
				return 5;
			}
			if (num == 2 && objectTranslator.Assignable<NativeArray<VisibleLight>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out NativeArray<VisibleLight> v3);
				int lightIndex3 = LuaRef.xlua_tointeger(L, 2);
				UniversalRenderPipeline.InitializeLightConstants_Common(v3, lightIndex3, out var lightPos2, out var lightColor2, out var lightAttenuation2, out var lightSpotDir2, out var lightOcclusionProbeChannel2);
				objectTranslator.PushUnityEngineVector4(L, lightPos2);
				objectTranslator.PushUnityEngineVector4(L, lightColor2);
				objectTranslator.PushUnityEngineVector4(L, lightAttenuation2);
				objectTranslator.PushUnityEngineVector4(L, lightSpotDir2);
				objectTranslator.PushUnityEngineVector4(L, lightOcclusionProbeChannel2);
				return 5;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.UniversalRenderPipeline.InitializeLightConstants_Common!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceUpdateAsm_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.ForceUpdateAsm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RestartApplicationUseDx12_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.RestartApplicationUseDx12();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetQuality_xlua_st_(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.SetQuality(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGameCamera_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UniversalRenderPipeline.IsGameCamera((Camera)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Camera)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLightAttenuationAndSpotDirection_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<LightType>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Matrix4x4>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<float?>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out LightType v);
				float lightRange = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out Matrix4x4 v2);
				float spotAngle = (float)LuaRef.lua_tonumber(L, 4);
				objectTranslator.Get(L, 5, out float? v3);
				bool useUe4Attenuation = LuaRef.lua_toboolean(L, 6);
				UniversalRenderPipeline.GetLightAttenuationAndSpotDirection(v, lightRange, v2, spotAngle, v3, out var lightAttenuation, out var lightSpotDir, useUe4Attenuation);
				objectTranslator.PushUnityEngineVector4(L, lightAttenuation);
				objectTranslator.PushUnityEngineVector4(L, lightSpotDir);
				return 2;
			}
			if (num == 5 && objectTranslator.Assignable<LightType>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Matrix4x4>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<float?>(L, 5))
			{
				objectTranslator.Get(L, 1, out LightType v4);
				float lightRange2 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out Matrix4x4 v5);
				float spotAngle2 = (float)LuaRef.lua_tonumber(L, 4);
				objectTranslator.Get(L, 5, out float? v6);
				UniversalRenderPipeline.GetLightAttenuationAndSpotDirection(v4, lightRange2, v5, spotAngle2, v6, out var lightAttenuation2, out var lightSpotDir2);
				objectTranslator.PushUnityEngineVector4(L, lightAttenuation2);
				objectTranslator.PushUnityEngineVector4(L, lightSpotDir2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.UniversalRenderPipeline.GetLightAttenuationAndSpotDirection!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxNumIterationsEnclosingSphere(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, UniversalRenderPipeline.maxNumIterationsEnclosingSphere);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxVisibleAdditionalLights(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, UniversalRenderPipeline.maxVisibleAdditionalLights);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultSettings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UniversalRenderPipeline universalRenderPipeline = (UniversalRenderPipeline)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, universalRenderPipeline.defaultSettings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_asset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.asset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxShadowBias(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, UniversalRenderPipeline.maxShadowBias);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxPerObjectLights(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, UniversalRenderPipeline.maxPerObjectLights);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rootNode(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.rootNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_qualityType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.qualityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHighQualityUIBuffer(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.isHighQualityUIBuffer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_supportsDynamicBatching(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.supportsDynamicBatching);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLinearOutput(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.isLinearOutput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_relativeRendering(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.relativeRendering);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableLowDepth(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.enableLowDepth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_supportsHDR(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.supportsHDR);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useSRPBatcher(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.useSRPBatcher);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, UniversalRenderPipeline.renderScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiRenderScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, UniversalRenderPipeline.uiRenderScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_msaaSampleCount(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.msaaSampleCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_reflectProbeUseSceneRenderer(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.reflectProbeUseSceneRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rootRelativeSpace(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.rootRelativeSpace);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderTargetCache(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.renderTargetCache);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_from(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.from);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UISceneType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UniversalRenderPipeline.UISceneType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Tod(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UniversalRenderPipeline.Tod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isHighQualityUIBuffer(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.isHighQualityUIBuffer = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_supportsDynamicBatching(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.supportsDynamicBatching = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLinearOutput(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.isLinearOutput = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_relativeRendering(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.relativeRendering = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableLowDepth(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.enableLowDepth = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_supportsHDR(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.supportsHDR = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useSRPBatcher(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.useSRPBatcher = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderScale(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.renderScale = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uiRenderScale(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.uiRenderScale = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_msaaSampleCount(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MSAASamples v);
			UniversalRenderPipeline.msaaSampleCount = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_reflectProbeUseSceneRenderer(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.reflectProbeUseSceneRenderer = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rootRelativeSpace(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.rootRelativeSpace = (Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderTargetCache(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.renderTargetCache = (RendererCache)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RendererCache));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_from(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out RenderTargetIdentifier v);
			UniversalRenderPipeline.from = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UISceneType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out UniversalRenderPipeline.EUISceneType v);
			UniversalRenderPipeline.UISceneType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Tod(IntPtr L)
	{
		try
		{
			UniversalRenderPipeline.Tod = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

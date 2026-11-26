using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityLuaUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 55, 0, 0);
		Utils.RegisterFunc(L, -4, "ExistsAsset", _m_ExistsAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadGameObjectAsync", _m_LoadGameObjectAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadGameObjectSync", _m_LoadGameObjectSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "InstantiateAsync", _m_InstantiateAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadBytes", _m_LoadBytes_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadText", _m_LoadText_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadTextSync", _m_LoadTextSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadRawTextSync", _m_LoadRawTextSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadBytesSync", _m_LoadBytesSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyObject", _m_DestroyObject_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyTextAsset", _m_DestroyTextAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadSceneAsyncAdditive", _m_LoadSceneAsyncAdditive_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnloadSceneAsync", _m_UnloadSceneAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "ErrorTrack", _m_ErrorTrack_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExcuteGC", _m_ExcuteGC_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadMaterialAsync", _m_LoadMaterialAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadNavMeshData", _m_LoadNavMeshData_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyNavmeshData", _m_DestroyNavmeshData_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAnimatorController", _m_LoadAnimatorController_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyAnimatorController", _m_DestroyAnimatorController_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAnimatorConfig", _m_LoadAnimatorConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAniNameConfig", _m_LoadAniNameConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadTimelineAsset", _m_LoadTimelineAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyTimelineAsset", _m_DestroyTimelineAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReleaseTimelineAsset", _m_ReleaseTimelineAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAniClipTemplate", _m_LoadAniClipTemplate_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadPlayableController", _m_LoadPlayableController_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadPlayableControllerAsync", _m_LoadPlayableControllerAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReleasePlayableController", _m_ReleasePlayableController_xlua_st_);
		Utils.RegisterFunc(L, -4, "RecipeAnimatorOverrideControllerClip", _m_RecipeAnimatorOverrideControllerClip_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadTexture", _m_LoadTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAtlasTextureAsync", _m_LoadAtlasTextureAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyAnimatorConfig", _m_DestroyAnimatorConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadBattleConfig", _m_LoadBattleConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadBattleCinemachineBlenderSettingsConfig", _m_LoadBattleCinemachineBlenderSettingsConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyBattleConfig", _m_DestroyBattleConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyBattleCinemachineBlenderSettingsConfig", _m_DestroyBattleCinemachineBlenderSettingsConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseHtmlStringColor", _m_ParseHtmlStringColor_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAnimationClip", _m_LoadAnimationClip_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyAnimationClip", _m_DestroyAnimationClip_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyAniClipTemplate", _m_DestroyAniClipTemplate_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadTexts", _m_LoadTexts_xlua_st_);
		Utils.RegisterFunc(L, -4, "StringLength", _m_StringLength_xlua_st_);
		Utils.RegisterFunc(L, -4, "StringSub", _m_StringSub_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRootNode", _m_GetRootNode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRootTransformPoint", _m_GetRootTransformPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGrounderIKWeight", _m_SetGrounderIKWeight_xlua_st_);
		Utils.RegisterFunc(L, -4, "PointInBounds", _m_PointInBounds_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRangeMonsterSpecialTypeSet", _m_GetRangeMonsterSpecialTypeSet_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDynamicBinds", _m_SetDynamicBinds_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAtlasLoadAtlasTextureSync", _m_LoadAtlasLoadAtlasTextureSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "RayCast", _m_RayCast_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnableEntityGrounderIK", _m_EnableEntityGrounderIK_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckIsInSwitchHero", _m_CheckIsInSwitchHero_xlua_st_);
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
				LuaUtility o = new LuaUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExistsAsset_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LuaUtility.ExistsAsset(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadGameObjectAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<GameObject> callback = objectTranslator.GetDelegate<Action<GameObject>>(L, 2);
			LuaUtility.AsyncOperationHandleGameObject asyncOperationHandleGameObject = LuaUtility.LoadGameObjectAsync(key, callback);
			objectTranslator.Push(L, asyncOperationHandleGameObject);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadGameObjectSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaUtility.AsyncOperationHandleGameObject asyncOperationHandleGameObject = LuaUtility.LoadGameObjectSync(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, asyncOperationHandleGameObject);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InstantiateAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<GameObject>>(L, 2) && objectTranslator.Assignable<Transform>(L, 3) && objectTranslator.Assignable<LoadPriority>(L, 4))
			{
				string key = Lua.lua_tostring(L, 1);
				Action<GameObject> callback = objectTranslator.GetDelegate<Action<GameObject>>(L, 2);
				Transform parent = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				objectTranslator.Get(L, 4, out LoadPriority v);
				LuaUtility.AsyncOperationHandleGameObjectInstance asyncOperationHandleGameObjectInstance = LuaUtility.InstantiateAsync(key, callback, parent, v);
				objectTranslator.Push(L, asyncOperationHandleGameObjectInstance);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<GameObject>>(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
			{
				string key2 = Lua.lua_tostring(L, 1);
				Action<GameObject> callback2 = objectTranslator.GetDelegate<Action<GameObject>>(L, 2);
				Transform parent2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				LuaUtility.AsyncOperationHandleGameObjectInstance asyncOperationHandleGameObjectInstance2 = LuaUtility.InstantiateAsync(key2, callback2, parent2);
				objectTranslator.Push(L, asyncOperationHandleGameObjectInstance2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<GameObject>>(L, 2))
			{
				string key3 = Lua.lua_tostring(L, 1);
				Action<GameObject> callback3 = objectTranslator.GetDelegate<Action<GameObject>>(L, 2);
				LuaUtility.AsyncOperationHandleGameObjectInstance asyncOperationHandleGameObjectInstance3 = LuaUtility.InstantiateAsync(key3, callback3);
				objectTranslator.Push(L, asyncOperationHandleGameObjectInstance3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.InstantiateAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBytes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				byte[] str = LuaUtility.LoadBytes(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<byte[]>>(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				Action<byte[]> callback = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
				LuaUtility.AsyncOperationHandleTextAsset asyncOperationHandleTextAsset = LuaUtility.LoadBytes(key, callback);
				objectTranslator.Push(L, asyncOperationHandleTextAsset);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.LoadBytes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				byte[] str = LuaUtility.LoadText(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				Action<string> callback = objectTranslator.GetDelegate<Action<string>>(L, 2);
				LuaUtility.AsyncOperationHandleTextAsset asyncOperationHandleTextAsset = LuaUtility.LoadText(key, callback);
				objectTranslator.Push(L, asyncOperationHandleTextAsset);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.LoadText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTextSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaUtility.AsyncOperationHandleTextAsset asyncOperationHandleTextAsset = LuaUtility.LoadTextSync(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, asyncOperationHandleTextAsset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadRawTextSync_xlua_st_(IntPtr L)
	{
		try
		{
			string str = LuaUtility.LoadRawTextSync(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBytesSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaUtility.AsyncOperationHandleTextAsset asyncOperationHandleTextAsset = LuaUtility.LoadBytesSync(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, asyncOperationHandleTextAsset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyObject_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleGameObject>(L, 1))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleGameObject v);
				LuaUtility.DestroyObject(v);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleGameObjectInstance>(L, 1))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleGameObjectInstance v2);
				LuaUtility.DestroyObject(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.DestroyObject!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyTextAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out LuaUtility.AsyncOperationHandleTextAsset v);
			LuaUtility.DestroyTextAsset(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadSceneAsyncAdditive_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<Scene> callback = objectTranslator.GetDelegate<Action<Scene>>(L, 2);
			LuaUtility.AsyncOperationHandleSceneInstance asyncOperationHandleSceneInstance = LuaUtility.LoadSceneAsyncAdditive(key, callback);
			objectTranslator.Push(L, asyncOperationHandleSceneInstance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnloadSceneAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleSceneInstance v);
			Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			LuaUtility.UnloadSceneAsync(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ErrorTrack_xlua_st_(IntPtr L)
	{
		try
		{
			LuaUtility.ErrorTrack(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExcuteGC_xlua_st_(IntPtr L)
	{
		try
		{
			LuaUtility.ExcuteGC();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadMaterialAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			Action<Material> callback = objectTranslator.GetDelegate<Action<Material>>(L, 2);
			LuaUtility.AsyncOperationHandleMat asyncOperationHandleMat = LuaUtility.LoadMaterialAsync(path, callback);
			objectTranslator.Push(L, asyncOperationHandleMat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadNavMeshData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<NavMeshData> callback = objectTranslator.GetDelegate<Action<NavMeshData>>(L, 2);
			LuaUtility.AsyncOperationHandleNavMeshData asyncOperationHandleNavMeshData = LuaUtility.LoadNavMeshData(key, callback);
			objectTranslator.Push(L, asyncOperationHandleNavMeshData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyNavmeshData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleNavMeshData v);
			Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			LuaUtility.DestroyNavmeshData(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAnimatorController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<RuntimeAnimatorController> callback = objectTranslator.GetDelegate<Action<RuntimeAnimatorController>>(L, 2);
			LuaUtility.AsyncOperationHandleAnimatorController asyncOperationHandleAnimatorController = LuaUtility.LoadAnimatorController(key, callback);
			objectTranslator.Push(L, asyncOperationHandleAnimatorController);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAnimatorController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorController v);
			Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			LuaUtility.DestroyAnimatorController(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAnimatorConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				LuaUtility.AsyncOperationHandleAnimatorConfig asyncOperationHandleAnimatorConfig = LuaUtility.LoadAnimatorConfig(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, asyncOperationHandleAnimatorConfig);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<AnimatorConfig>>(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				Action<AnimatorConfig> callback = objectTranslator.GetDelegate<Action<AnimatorConfig>>(L, 2);
				LuaUtility.AsyncOperationHandleAnimatorConfig asyncOperationHandleAnimatorConfig2 = LuaUtility.LoadAnimatorConfig(key, callback);
				objectTranslator.Push(L, asyncOperationHandleAnimatorConfig2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.LoadAnimatorConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAniNameConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<AniNameConfig> callback = objectTranslator.GetDelegate<Action<AniNameConfig>>(L, 2);
			LuaUtility.AsyncOperationHandleAniNameConfig asyncOperationHandleAniNameConfig = LuaUtility.LoadAniNameConfig(key, callback);
			objectTranslator.Push(L, asyncOperationHandleAniNameConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTimelineAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<TimelineAsset>>(L, 2) && objectTranslator.Assignable<LoadPriority>(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				Action<TimelineAsset> callback = objectTranslator.GetDelegate<Action<TimelineAsset>>(L, 2);
				objectTranslator.Get(L, 3, out LoadPriority v);
				LuaUtility.AsyncOperationHandleTimelineAsset asyncOperationHandleTimelineAsset = LuaUtility.LoadTimelineAsset(key, callback, v);
				objectTranslator.Push(L, asyncOperationHandleTimelineAsset);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<TimelineAsset>>(L, 2))
			{
				string key2 = Lua.lua_tostring(L, 1);
				Action<TimelineAsset> callback2 = objectTranslator.GetDelegate<Action<TimelineAsset>>(L, 2);
				LuaUtility.AsyncOperationHandleTimelineAsset asyncOperationHandleTimelineAsset2 = LuaUtility.LoadTimelineAsset(key2, callback2);
				objectTranslator.Push(L, asyncOperationHandleTimelineAsset2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.LoadTimelineAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyTimelineAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleTimelineAsset>(L, 1) && objectTranslator.Assignable<Action<bool>>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleTimelineAsset v);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
				bool isForceDisposeImi = LuaRef.lua_toboolean(L, 3);
				LuaUtility.DestroyTimelineAsset(v, callback, isForceDisposeImi);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleTimelineAsset>(L, 1) && objectTranslator.Assignable<Action<bool>>(L, 2))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleTimelineAsset v2);
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 2);
				LuaUtility.DestroyTimelineAsset(v2, callback2);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleTimelineAsset>(L, 1))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleTimelineAsset v3);
				LuaUtility.DestroyTimelineAsset(v3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.DestroyTimelineAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseTimelineAsset_xlua_st_(IntPtr L)
	{
		try
		{
			LuaUtility.ReleaseTimelineAsset((TimelineAsset)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(TimelineAsset)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAniClipTemplate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<AniClipTemplate> callback = objectTranslator.GetDelegate<Action<AniClipTemplate>>(L, 2);
			LuaUtility.AsyncOperationHandleAniClipTemplate asyncOperationHandleAniClipTemplate = LuaUtility.LoadAniClipTemplate(key, callback);
			objectTranslator.Push(L, asyncOperationHandleAniClipTemplate);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadPlayableController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			string[] loadStateNames = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
			LuaUtility.AsyncOperationHandlePlayableController o = LuaUtility.LoadPlayableController(key, loadStateNames);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadPlayableControllerAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Action<LuaUtility.AsyncOperationHandlePlayableController>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string key = Lua.lua_tostring(L, 1);
				string[] loadStateNames = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Action<LuaUtility.AsyncOperationHandlePlayableController> callback = objectTranslator.GetDelegate<Action<LuaUtility.AsyncOperationHandlePlayableController>>(L, 3);
				bool isHighPriority = LuaRef.lua_toboolean(L, 4);
				AssetOperation assetOperation = LuaUtility.LoadPlayableControllerAsync(key, loadStateNames, callback, isHighPriority);
				objectTranslator.Push(L, assetOperation);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Action<LuaUtility.AsyncOperationHandlePlayableController>>(L, 3))
			{
				string key2 = Lua.lua_tostring(L, 1);
				string[] loadStateNames2 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Action<LuaUtility.AsyncOperationHandlePlayableController> callback2 = objectTranslator.GetDelegate<Action<LuaUtility.AsyncOperationHandlePlayableController>>(L, 3);
				AssetOperation assetOperation2 = LuaUtility.LoadPlayableControllerAsync(key2, loadStateNames2, callback2);
				objectTranslator.Push(L, assetOperation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.LoadPlayableControllerAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleasePlayableController_xlua_st_(IntPtr L)
	{
		try
		{
			LuaUtility.ReleasePlayableController((LuaUtility.AsyncOperationHandlePlayableController)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaUtility.AsyncOperationHandlePlayableController)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecipeAnimatorOverrideControllerClip_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorOverrideController controller = (AnimatorOverrideController)objectTranslator.GetObject(L, 1, typeof(AnimatorOverrideController));
			AnimationClip oldClip = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
			AnimationClip newClip = (AnimationClip)objectTranslator.GetObject(L, 3, typeof(AnimationClip));
			LuaUtility.RecipeAnimatorOverrideControllerClip(controller, oldClip, newClip);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<Texture> callback = objectTranslator.GetDelegate<Action<Texture>>(L, 2);
			AssetOperation assetOperation = LuaUtility.LoadTexture(key, callback);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAtlasTextureAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string spritePath = Lua.lua_tostring(L, 1);
			Action<Texture, Vector4, Vector4> callback = objectTranslator.GetDelegate<Action<Texture, Vector4, Vector4>>(L, 2);
			AssetOperation assetOperation = LuaUtility.LoadAtlasTextureAsync(spritePath, callback);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAnimatorConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleAnimatorConfig>(L, 1))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
				LuaUtility.DestroyAnimatorConfig(v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LuaUtility.AsyncOperationHandleAnimatorConfig>(L, 1) && objectTranslator.Assignable<Action<bool>>(L, 2))
			{
				objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v2);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
				LuaUtility.DestroyAnimatorConfig(v2, callback);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.DestroyAnimatorConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBattleConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaUtility.AsyncOperationHandleBattleConfig asyncOperationHandleBattleConfig = LuaUtility.LoadBattleConfig(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, asyncOperationHandleBattleConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBattleCinemachineBlenderSettingsConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaUtility.AsyncOperationHandleCinemachineBlenderSettings asyncOperationHandleCinemachineBlenderSettings = LuaUtility.LoadBattleCinemachineBlenderSettingsConfig(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, asyncOperationHandleCinemachineBlenderSettings);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBattleConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
			LuaUtility.DestroyBattleConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBattleCinemachineBlenderSettingsConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out LuaUtility.AsyncOperationHandleCinemachineBlenderSettings v);
			LuaUtility.DestroyBattleCinemachineBlenderSettingsConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseHtmlStringColor_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Color val = LuaUtility.ParseHtmlStringColor(Lua.lua_tostring(L, 1));
			objectTranslator.PushUnityEngineColor(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAnimationClip_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Action<AnimationClip> callback = objectTranslator.GetDelegate<Action<AnimationClip>>(L, 2);
			LuaUtility.AsyncOperationHandleAnimationClipData asyncOperationHandleAnimationClipData = LuaUtility.LoadAnimationClip(key, callback);
			objectTranslator.Push(L, asyncOperationHandleAnimationClipData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAnimationClip_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out LuaUtility.AsyncOperationHandleAnimationClipData v);
			LuaUtility.DestroyAnimationClip(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAniClipTemplate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out LuaUtility.AsyncOperationHandleAniClipTemplate v);
			LuaUtility.DestroyAniClipTemplate(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTexts_xlua_st_(IntPtr L)
	{
		try
		{
			string str = LuaUtility.LoadTexts(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StringLength_xlua_st_(IntPtr L)
	{
		try
		{
			int value = LuaUtility.StringLength(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StringSub_xlua_st_(IntPtr L)
	{
		try
		{
			string text = Lua.lua_tostring(L, 1);
			int startIndex = LuaRef.xlua_tointeger(L, 2);
			int length = LuaRef.xlua_tointeger(L, 3);
			string str = LuaUtility.StringSub(text, startIndex, length);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootNode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform rootNode = LuaUtility.GetRootNode();
			objectTranslator.Push(L, rootNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootTransformPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float x = (float)LuaRef.lua_tonumber(L, 1);
				float y = (float)LuaRef.lua_tonumber(L, 2);
				float z = (float)LuaRef.lua_tonumber(L, 3);
				LuaUtility.GetRootTransformPoint(x, y, z, out var x2, out var y2, out var z2);
				LuaRef.lua_pushnumber(L, x2);
				LuaRef.lua_pushnumber(L, y2);
				LuaRef.lua_pushnumber(L, z2);
				return 3;
			}
			if (num == 1 && objectTranslator.Assignable<Transform>(L, 1))
			{
				LuaUtility.GetRootTransformPoint((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)), out var x3, out var y3, out var z3);
				LuaRef.lua_pushnumber(L, x3);
				LuaRef.lua_pushnumber(L, y3);
				LuaRef.lua_pushnumber(L, z3);
				return 3;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.GetRootTransformPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGrounderIKWeight_xlua_st_(IntPtr L)
	{
		try
		{
			GameObject obj = (GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject));
			float weight = (float)LuaRef.lua_tonumber(L, 2);
			LuaUtility.SetGrounderIKWeight(obj, weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PointInBounds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			objectTranslator.Get(L, 2, out Vector3 val2);
			objectTranslator.Get(L, 3, out Vector3 val3);
			bool value = LuaUtility.PointInBounds(val, val2, val3);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRangeMonsterSpecialTypeSet_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float range = (float)LuaRef.lua_tonumber(L, 1);
			List<int> specialTypes = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			int rangeMonsterSpecialTypeSet = LuaUtility.GetRangeMonsterSpecialTypeSet(range, ref specialTypes);
			LuaRef.xlua_pushinteger(L, rangeMonsterSpecialTypeSet);
			objectTranslator.Push(L, specialTypes);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDynamicBinds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Animator petAnim = (Animator)objectTranslator.GetObject(L, 2, typeof(Animator));
			Animator uiAnim = (Animator)objectTranslator.GetObject(L, 3, typeof(Animator));
			GameObject petRoot = (GameObject)objectTranslator.GetObject(L, 4, typeof(GameObject));
			GameObject cameraRoot = (GameObject)objectTranslator.GetObject(L, 5, typeof(GameObject));
			LuaUtility.SetDynamicBinds(director, petAnim, uiAnim, petRoot, cameraRoot);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAtlasLoadAtlasTextureSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string spritePath = Lua.lua_tostring(L, 1);
			Action<Texture> callback = objectTranslator.GetDelegate<Action<Texture>>(L, 2);
			AssetOperation assetOperation = LuaUtility.LoadAtlasLoadAtlasTextureSync(spritePath, callback);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RayCast_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			objectTranslator.Get(L, 2, out Vector3 val2);
			bool value = LuaUtility.RayCast(distance: (float)LuaRef.lua_tonumber(L, 3), layerNames: (string[])objectTranslator.GetObject(L, 4, typeof(string[])), ignoreTrigger: LuaRef.lua_toboolean(L, 5), start: val, direction: val2, hitInfo: out var hitInfo);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, hitInfo);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableEntityGrounderIK_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entityHandle = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			bool isOn = LuaRef.lua_toboolean(L, 2);
			LuaUtility.EnableEntityGrounderIK(entityHandle, isOn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsInSwitchHero_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LuaUtility.CheckIsInSwitchHero();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

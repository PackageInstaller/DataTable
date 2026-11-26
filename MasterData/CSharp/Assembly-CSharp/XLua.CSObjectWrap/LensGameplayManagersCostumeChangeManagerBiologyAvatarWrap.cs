using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersCostumeChangeManagerBiologyAvatarWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BiologyAvatar);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 62, 39, 5);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "MonoUpdate", _m_MonoUpdate);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "OnLateUpdate", _m_OnLateUpdate);
		Utils.RegisterFunc(L, -3, "ResetData", _m_ResetData);
		Utils.RegisterFunc(L, -3, "UpdateFaceDirection", _m_UpdateFaceDirection);
		Utils.RegisterFunc(L, -3, "AddMatParamAsset", _m_AddMatParamAsset);
		Utils.RegisterFunc(L, -3, "UpdateMatParamDict", _m_UpdateMatParamDict);
		Utils.RegisterFunc(L, -3, "UpdateMatParamData", _m_UpdateMatParamData);
		Utils.RegisterFunc(L, -3, "ChangeColor", _m_ChangeColor);
		Utils.RegisterFunc(L, -3, "GetRenderers", _m_GetRenderers);
		Utils.RegisterFunc(L, -3, "GetRenderersByType", _m_GetRenderersByType);
		Utils.RegisterFunc(L, -3, "GetAvatarPartsByType", _m_GetAvatarPartsByType);
		Utils.RegisterFunc(L, -3, "GetRenderer", _m_GetRenderer);
		Utils.RegisterFunc(L, -3, "UpdateAllPart", _m_UpdateAllPart);
		Utils.RegisterFunc(L, -3, "AddPart", _m_AddPart);
		Utils.RegisterFunc(L, -3, "RemovePart", _m_RemovePart);
		Utils.RegisterFunc(L, -3, "ClearAllPart", _m_ClearAllPart);
		Utils.RegisterFunc(L, -3, "ClearAdditionBone", _m_ClearAdditionBone);
		Utils.RegisterFunc(L, -3, "AddCustomMatParamAsset", _m_AddCustomMatParamAsset);
		Utils.RegisterFunc(L, -3, "AddCustomMatParamAssetWithOverrideColor", _m_AddCustomMatParamAssetWithOverrideColor);
		Utils.RegisterFunc(L, -3, "AddCustomMatParamAssetWithOverrideFloat", _m_AddCustomMatParamAssetWithOverrideFloat);
		Utils.RegisterFunc(L, -3, "RemoveCustomMatParamAsset", _m_RemoveCustomMatParamAsset);
		Utils.RegisterFunc(L, -3, "ClearCustomMatParamAsset", _m_ClearCustomMatParamAsset);
		Utils.RegisterFunc(L, -3, "AddEyeMatParamAsset", _m_AddEyeMatParamAsset);
		Utils.RegisterFunc(L, -3, "AddEyeMatParamAssetWithOverrideColor", _m_AddEyeMatParamAssetWithOverrideColor);
		Utils.RegisterFunc(L, -3, "RemoveEyeMatParamAsset", _m_RemoveEyeMatParamAsset);
		Utils.RegisterFunc(L, -3, "ClearEyeMatParamAsset", _m_ClearEyeMatParamAsset);
		Utils.RegisterFunc(L, -3, "ResetAllPartBlockData", _m_ResetAllPartBlockData);
		Utils.RegisterFunc(L, -3, "ResetDefaultBoneAndDefaultBlendShape", _m_ResetDefaultBoneAndDefaultBlendShape);
		Utils.RegisterFunc(L, -3, "InitClothesCtrl", _m_InitClothesCtrl);
		Utils.RegisterFunc(L, -3, "GetOrCreateAvatarController", _m_GetOrCreateAvatarController);
		Utils.RegisterFunc(L, -3, "SetMagicaClothParam_OnlyUI", _m_SetMagicaClothParam_OnlyUI);
		Utils.RegisterFunc(L, -3, "ResetMagicaClothParam_OnlyUI", _m_ResetMagicaClothParam_OnlyUI);
		Utils.RegisterFunc(L, -3, "SetAssetLoadPriority", _m_SetAssetLoadPriority);
		Utils.RegisterFunc(L, -3, "AddPartUpdateListener", _m_AddPartUpdateListener);
		Utils.RegisterFunc(L, -3, "RemovePartUpdateListener", _m_RemovePartUpdateListener);
		Utils.RegisterFunc(L, -3, "AddAllPartUpdateListener", _m_AddAllPartUpdateListener);
		Utils.RegisterFunc(L, -3, "RemoveAllPartUpdateListener", _m_RemoveAllPartUpdateListener);
		Utils.RegisterFunc(L, -3, "AddAllMagicaAssembledListener", _m_AddAllMagicaAssembledListener);
		Utils.RegisterFunc(L, -3, "RemoveAllMagicaAssembledListener", _m_RemoveAllMagicaAssembledListener);
		Utils.RegisterFunc(L, -3, "AddBoneUpdatedListener", _m_AddBoneUpdatedListener);
		Utils.RegisterFunc(L, -3, "RemoveBoneUpdatedListener", _m_RemoveBoneUpdatedListener);
		Utils.RegisterFunc(L, -3, "SetStarColor", _m_SetStarColor);
		Utils.RegisterFunc(L, -3, "SetTheoryLodLv", _m_SetTheoryLodLv);
		Utils.RegisterFunc(L, -3, "SetIndividualMaxLodLv", _m_SetIndividualMaxLodLv);
		Utils.RegisterFunc(L, -3, "SetLodPreOffset", _m_SetLodPreOffset);
		Utils.RegisterFunc(L, -3, "SetLodAfterOffset", _m_SetLodAfterOffset);
		Utils.RegisterFunc(L, -3, "CancelLod", _m_CancelLod);
		Utils.RegisterFunc(L, -3, "UsePreviewLodLevelByInt", _m_UsePreviewLodLevelByInt);
		Utils.RegisterFunc(L, -3, "UseEditorLodLevelByInt", _m_UseEditorLodLevelByInt);
		Utils.RegisterFunc(L, -3, "UsePreviewLevel", _m_UsePreviewLevel);
		Utils.RegisterFunc(L, -3, "CancelPreviewLevel", _m_CancelPreviewLevel);
		Utils.RegisterFunc(L, -3, "SetTheoryShadowLodLv", _m_SetTheoryShadowLodLv);
		Utils.RegisterFunc(L, -3, "GetListPart", _m_GetListPart);
		Utils.RegisterFunc(L, -3, "GetAllBones", _m_GetAllBones);
		Utils.RegisterFunc(L, -3, "AddBone", _m_AddBone);
		Utils.RegisterFunc(L, -3, "GetBones", _m_GetBones);
		Utils.RegisterFunc(L, -3, "GetBone", _m_GetBone);
		Utils.RegisterFunc(L, -3, "GetBoneByIndex", _m_GetBoneByIndex);
		Utils.RegisterFunc(L, -3, "GetAllBlendShapeAndRenderer", _m_GetAllBlendShapeAndRenderer);
		Utils.RegisterFunc(L, -3, "SetUpdateWhenOffscreen", _m_SetUpdateWhenOffscreen);
		Utils.RegisterFunc(L, -2, "boneModel", _g_get_boneModel);
		Utils.RegisterFunc(L, -2, "lodModel", _g_get_lodModel);
		Utils.RegisterFunc(L, -2, "rendererModel", _g_get_rendererModel);
		Utils.RegisterFunc(L, -2, "partModel", _g_get_partModel);
		Utils.RegisterFunc(L, -2, "customMaterialModel", _g_get_customMaterialModel);
		Utils.RegisterFunc(L, -2, "shadowModel", _g_get_shadowModel);
		Utils.RegisterFunc(L, -2, "magicaCloth2Model", _g_get_magicaCloth2Model);
		Utils.RegisterFunc(L, -2, "ikModel", _g_get_ikModel);
		Utils.RegisterFunc(L, -2, "faceDirectionModel", _g_get_faceDirectionModel);
		Utils.RegisterFunc(L, -2, "decorateControlModel", _g_get_decorateControlModel);
		Utils.RegisterFunc(L, -2, "antiHXModel", _g_get_antiHXModel);
		Utils.RegisterFunc(L, -2, "animatorModel", _g_get_animatorModel);
		Utils.RegisterFunc(L, -2, "colorfulModel", _g_get_colorfulModel);
		Utils.RegisterFunc(L, -2, "avatarController", _g_get_avatarController);
		Utils.RegisterFunc(L, -2, "halfHeight", _g_get_halfHeight);
		Utils.RegisterFunc(L, -2, "animator", _g_get_animator);
		Utils.RegisterFunc(L, -2, "capsuleAOIntensity", _g_get_capsuleAOIntensity);
		Utils.RegisterFunc(L, -2, "capsuleCompress", _g_get_capsuleCompress);
		Utils.RegisterFunc(L, -2, "raceType", _g_get_raceType);
		Utils.RegisterFunc(L, -2, "bone", _g_get_bone);
		Utils.RegisterFunc(L, -2, "part", _g_get_part);
		Utils.RegisterFunc(L, -2, "skinRenderer", _g_get_skinRenderer);
		Utils.RegisterFunc(L, -2, "material", _g_get_material);
		Utils.RegisterFunc(L, -2, "magicaCloth2", _g_get_magicaCloth2);
		Utils.RegisterFunc(L, -2, "lod", _g_get_lod);
		Utils.RegisterFunc(L, -2, "shadow", _g_get_shadow);
		Utils.RegisterFunc(L, -2, "addition", _g_get_addition);
		Utils.RegisterFunc(L, -2, "isSync", _g_get_isSync);
		Utils.RegisterFunc(L, -2, "magicaClothActive", _g_get_magicaClothActive);
		Utils.RegisterFunc(L, -2, "enableSelfShadow", _g_get_enableSelfShadow);
		Utils.RegisterFunc(L, -2, "assetLoadPriority", _g_get_assetLoadPriority);
		Utils.RegisterFunc(L, -2, "modelControl", _g_get_modelControl);
		Utils.RegisterFunc(L, -2, "allRenderersNoGC", _g_get_allRenderersNoGC);
		Utils.RegisterFunc(L, -2, "allRenderers", _g_get_allRenderers);
		Utils.RegisterFunc(L, -2, "headRoot", _g_get_headRoot);
		Utils.RegisterFunc(L, -2, "globalRoot", _g_get_globalRoot);
		Utils.RegisterFunc(L, -2, "hipsRoot", _g_get_hipsRoot);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "gizmoData", _g_get_gizmoData);
		Utils.RegisterFunc(L, -1, "isSync", _s_set_isSync);
		Utils.RegisterFunc(L, -1, "magicaClothActive", _s_set_magicaClothActive);
		Utils.RegisterFunc(L, -1, "enableSelfShadow", _s_set_enableSelfShadow);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "gizmoData", _s_set_gizmoData);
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
				BiologyAvatar o = new BiologyAvatar();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MonoUpdate(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MonoUpdate();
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
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateUpdate(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float dt = (float)LuaRef.lua_tonumber(L, 2);
			biologyAvatar.OnLateUpdate(dt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetData(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateFaceDirection(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateFaceDirection();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddMatParamAsset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			CustomMatParamAsset matParamAsset = (CustomMatParamAsset)objectTranslator.GetObject(L, 2, typeof(CustomMatParamAsset));
			biologyAvatar.AddMatParamAsset(matParamAsset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateMatParamDict(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateMatParamDict();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateMatParamData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			CustomMatParam matParam = (CustomMatParam)objectTranslator.GetObject(L, 2, typeof(CustomMatParam));
			biologyAvatar.UpdateMatParamData(matParam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Renderer renderer = (Renderer)objectTranslator.GetObject(L, 2, typeof(Renderer));
			string key = Lua.lua_tostring(L, 3);
			objectTranslator.Get(L, 4, out Color val);
			biologyAvatar.ChangeColor(renderer, key, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			List<SkinnedMeshRenderer> renderers = (List<SkinnedMeshRenderer>)objectTranslator.GetObject(L, 2, typeof(List<SkinnedMeshRenderer>));
			biologyAvatar.GetRenderers(renderers);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderersByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			List<SkinnedMeshRenderer> renderers = (List<SkinnedMeshRenderer>)objectTranslator.GetObject(L, 2, typeof(List<SkinnedMeshRenderer>));
			objectTranslator.Get(L, 3, out PartAsset.PartType v);
			biologyAvatar.GetRenderersByType(renderers, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAvatarPartsByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			List<AvatarPart> avatarParts = (List<AvatarPart>)objectTranslator.GetObject(L, 2, typeof(List<AvatarPart>));
			objectTranslator.Get(L, 3, out PartAsset.PartType v);
			biologyAvatar.GetAvatarPartsByType(avatarParts, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			string rendererName = Lua.lua_tostring(L, 2);
			SkinnedMeshRenderer renderer = biologyAvatar.GetRenderer(rendererName);
			objectTranslator.Push(L, renderer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateAllPart(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isPreLoad = LuaRef.lua_toboolean(L, 2);
				biologyAvatar.UpdateAllPart(isPreLoad);
				return 0;
			}
			if (num == 1)
			{
				biologyAvatar.UpdateAllPart();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.UpdateAllPart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPart(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string partName = Lua.lua_tostring(L, 2);
			biologyAvatar.AddPart(partName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePart(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string partName = Lua.lua_tostring(L, 2);
			biologyAvatar.RemovePart(partName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllPart(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllPart();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAdditionBone(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAdditionBone();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCustomMatParamAsset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			biologyAvatar.AddCustomMatParamAsset(matAssetName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCustomMatParamAssetWithOverrideColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			IReadOnlyList<Color> colorIds = (IReadOnlyList<Color>)objectTranslator.GetObject(L, 3, typeof(IReadOnlyList<Color>));
			biologyAvatar.AddCustomMatParamAssetWithOverrideColor(matAssetName, colorIds);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCustomMatParamAssetWithOverrideFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			IReadOnlyList<float> floatIds = (IReadOnlyList<float>)objectTranslator.GetObject(L, 3, typeof(IReadOnlyList<float>));
			biologyAvatar.AddCustomMatParamAssetWithOverrideFloat(matAssetName, floatIds);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCustomMatParamAsset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			biologyAvatar.RemoveCustomMatParamAsset(matAssetName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCustomMatParamAsset(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCustomMatParamAsset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEyeMatParamAsset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			biologyAvatar.AddEyeMatParamAsset(matAssetName, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEyeMatParamAssetWithOverrideColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			string matAssetName = Lua.lua_tostring(L, 2);
			IReadOnlyList<int> colorIds = (IReadOnlyList<int>)objectTranslator.GetObject(L, 3, typeof(IReadOnlyList<int>));
			biologyAvatar.AddEyeMatParamAssetWithOverrideColor(matAssetName, colorIds);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEyeMatParamAsset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.RemoveEyeMatParamAsset(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearEyeMatParamAsset(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEyeMatParamAsset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAllPartBlockData(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAllPartBlockData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDefaultBoneAndDefaultBlendShape(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDefaultBoneAndDefaultBlendShape();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitClothesCtrl(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitClothesCtrl();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOrCreateAvatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int heroConfigId = LuaRef.xlua_tointeger(L, 2);
			AvatarController orCreateAvatarController = biologyAvatar.GetOrCreateAvatarController(heroConfigId);
			objectTranslator.Push(L, orCreateAvatarController);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMagicaClothParam_OnlyUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMagicClothType v);
			objectTranslator.Get(L, 3, out BiologyAvatar.MagicaClothParamType v2);
			float targetValue = (float)LuaRef.lua_tonumber(L, 4);
			biologyAvatar.SetMagicaClothParam_OnlyUI(v, v2, targetValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMagicaClothParam_OnlyUI(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMagicaClothParam_OnlyUI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAssetLoadPriority(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int assetLoadPriority = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetAssetLoadPriority(assetLoadPriority);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPartUpdateListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action<PartAsset.PartType, PartAsset.LodLv> listener = objectTranslator.GetDelegate<Action<PartAsset.PartType, PartAsset.LodLv>>(L, 2);
			biologyAvatar.AddPartUpdateListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePartUpdateListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action<PartAsset.PartType, PartAsset.LodLv> listener = objectTranslator.GetDelegate<Action<PartAsset.PartType, PartAsset.LodLv>>(L, 2);
			biologyAvatar.RemovePartUpdateListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAllPartUpdateListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action listener = objectTranslator.GetDelegate<Action>(L, 2);
			biologyAvatar.AddAllPartUpdateListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllPartUpdateListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action listener = objectTranslator.GetDelegate<Action>(L, 2);
			biologyAvatar.RemoveAllPartUpdateListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAllMagicaAssembledListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action listener = objectTranslator.GetDelegate<Action>(L, 2);
			biologyAvatar.AddAllMagicaAssembledListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllMagicaAssembledListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			Action listener = objectTranslator.GetDelegate<Action>(L, 2);
			biologyAvatar.RemoveAllMagicaAssembledListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBoneUpdatedListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<BiologyAvatar, bool> listener = objectTranslator.GetDelegate<UnityAction<BiologyAvatar, bool>>(L, 2);
			biologyAvatar.AddBoneUpdatedListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBoneUpdatedListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<BiologyAvatar, bool> listener = objectTranslator.GetDelegate<UnityAction<BiologyAvatar, bool>>(L, 2);
			biologyAvatar.RemoveBoneUpdatedListener(listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStarColor(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int starColor = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetStarColor(starColor);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTheoryLodLv(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PartAsset.LodLv v);
			objectTranslator.Get(L, 3, out ELodLayer v2);
			biologyAvatar.SetTheoryLodLv(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIndividualMaxLodLv(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int individualMaxLodLv = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetIndividualMaxLodLv(individualMaxLodLv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLodPreOffset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int lodPreOffset = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetLodPreOffset(lodPreOffset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLodAfterOffset(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int lodAfterOffset = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetLodAfterOffset(lodAfterOffset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelLod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ELodLayer v);
			biologyAvatar.CancelLod(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UsePreviewLodLevelByInt(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int lodLevel = LuaRef.xlua_tointeger(L, 2);
				bool isOffset = LuaRef.lua_toboolean(L, 3);
				biologyAvatar.UsePreviewLodLevelByInt(lodLevel, isOffset);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int lodLevel2 = LuaRef.xlua_tointeger(L, 2);
				biologyAvatar.UsePreviewLodLevelByInt(lodLevel2);
				return 0;
			}
			if (num == 1)
			{
				biologyAvatar.UsePreviewLodLevelByInt();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.UsePreviewLodLevelByInt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UseEditorLodLevelByInt(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int lodLevel = LuaRef.xlua_tointeger(L, 2);
				bool setShadow = LuaRef.lua_toboolean(L, 3);
				bool useOffset = LuaRef.lua_toboolean(L, 4);
				biologyAvatar.UseEditorLodLevelByInt(lodLevel, setShadow, useOffset);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int lodLevel2 = LuaRef.xlua_tointeger(L, 2);
				bool setShadow2 = LuaRef.lua_toboolean(L, 3);
				biologyAvatar.UseEditorLodLevelByInt(lodLevel2, setShadow2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int lodLevel3 = LuaRef.xlua_tointeger(L, 2);
				biologyAvatar.UseEditorLodLevelByInt(lodLevel3);
				return 0;
			}
			if (num == 1)
			{
				biologyAvatar.UseEditorLodLevelByInt();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.UseEditorLodLevelByInt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UsePreviewLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PartAsset.LodLv>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out PartAsset.LodLv v);
				bool isOffset = LuaRef.lua_toboolean(L, 3);
				biologyAvatar.UsePreviewLevel(v, isOffset);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PartAsset.LodLv>(L, 2))
			{
				objectTranslator.Get(L, 2, out PartAsset.LodLv v2);
				biologyAvatar.UsePreviewLevel(v2);
				return 0;
			}
			if (num == 1)
			{
				biologyAvatar.UsePreviewLevel();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.UsePreviewLevel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelPreviewLevel(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelPreviewLevel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTheoryShadowLodLv(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int theoryShadowLodLv = LuaRef.xlua_tointeger(L, 2);
			biologyAvatar.SetTheoryShadowLodLv(theoryShadowLodLv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListPart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<AvatarPart> listPart = ((BiologyAvatar)objectTranslator.FastGetCSObj(L, 1)).GetListPart();
			objectTranslator.Push(L, listPart);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBones(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			List<Transform> trans = (List<Transform>)objectTranslator.GetObject(L, 2, typeof(List<Transform>));
			biologyAvatar.GetAllBones(trans);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<BoneData>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				BoneData boneData = (BoneData)objectTranslator.GetObject(L, 2, typeof(BoneData));
				bool isBaseBone = LuaRef.lua_toboolean(L, 3);
				bool isUpdateBonePos = LuaRef.lua_toboolean(L, 4);
				biologyAvatar.AddBone(boneData, isBaseBone, isUpdateBonePos);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<BoneData>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				BoneData boneData2 = (BoneData)objectTranslator.GetObject(L, 2, typeof(BoneData));
				bool isBaseBone2 = LuaRef.lua_toboolean(L, 3);
				biologyAvatar.AddBone(boneData2, isBaseBone2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BoneData>(L, 2))
			{
				BoneData boneData3 = (BoneData)objectTranslator.GetObject(L, 2, typeof(BoneData));
				biologyAvatar.AddBone(boneData3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.AddBone!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBones(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int[] boneHashes = (int[])objectTranslator.GetObject(L, 2, typeof(int[]));
			bool bones = biologyAvatar.GetBones(boneHashes, out var trans);
			LuaRef.lua_pushboolean(L, bones);
			objectTranslator.Push(L, trans);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int boneHash = LuaRef.xlua_tointeger(L, 2);
				Transform bone = biologyAvatar.GetBone(boneHash);
				objectTranslator.Push(L, bone);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int boneHash2 = LuaRef.xlua_tointeger(L, 2);
				bool bone2 = biologyAvatar.GetBone(boneHash2, out var tran);
				LuaRef.lua_pushboolean(L, bone2);
				objectTranslator.Push(L, tran);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.BiologyAvatar.GetBone!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBoneByIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Transform boneByIndex = biologyAvatar.GetBoneByIndex(index);
			objectTranslator.Push(L, boneByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBlendShapeAndRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			List<AvatarBlendShapeInfo> blendShapeInfos = (List<AvatarBlendShapeInfo>)objectTranslator.GetObject(L, 2, typeof(List<AvatarBlendShapeInfo>));
			List<SkinnedMeshRenderer> skinnedMeshRenderers = (List<SkinnedMeshRenderer>)objectTranslator.GetObject(L, 3, typeof(List<SkinnedMeshRenderer>));
			biologyAvatar.GetAllBlendShapeAndRenderer(blendShapeInfos, skinnedMeshRenderers);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdateWhenOffscreen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			bool val = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EUpdateWhenOffscreenLayer v);
			biologyAvatar.SetUpdateWhenOffscreen(val, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_boneModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.boneModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lodModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.lodModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rendererModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.rendererModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_partModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.partModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customMaterialModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.customMaterialModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shadowModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.shadowModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_magicaCloth2Model(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.magicaCloth2Model);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ikModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.ikModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceDirectionModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.faceDirectionModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_decorateControlModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.decorateControlModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_antiHXModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.antiHXModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animatorModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.animatorModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colorfulModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.colorfulModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.avatarController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_halfHeight(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, biologyAvatar.halfHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.animator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_capsuleAOIntensity(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, biologyAvatar.capsuleAOIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_capsuleCompress(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, biologyAvatar.capsuleCompress);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_raceType(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, biologyAvatar.raceType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.bone);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_part(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.part);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skinRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.skinRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.material);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_magicaCloth2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.magicaCloth2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.lod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shadow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.shadow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_addition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.addition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isSync(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, biologyAvatar.isSync);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_magicaClothActive(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, biologyAvatar.magicaClothActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableSelfShadow(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, biologyAvatar.enableSelfShadow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_assetLoadPriority(IntPtr L)
	{
		try
		{
			BiologyAvatar biologyAvatar = (BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, biologyAvatar.assetLoadPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_modelControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.modelControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allRenderersNoGC(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.allRenderersNoGC);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allRenderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, biologyAvatar.allRenderers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_headRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.headRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.globalRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hipsRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.hipsRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gizmoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, biologyAvatar.gizmoData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isSync(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isSync = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_magicaClothActive(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).magicaClothActive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableSelfShadow(IntPtr L)
	{
		try
		{
			((BiologyAvatar)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableSelfShadow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BiologyAvatar)objectTranslator.FastGetCSObj(L, 1)).data = (AvatarSerializeData)objectTranslator.GetObject(L, 2, typeof(AvatarSerializeData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gizmoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BiologyAvatar)objectTranslator.FastGetCSObj(L, 1)).gizmoData = (AvatarGizmoData)objectTranslator.GetObject(L, 2, typeof(AvatarGizmoData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

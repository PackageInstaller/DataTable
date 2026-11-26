using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersCostumeChangeManagerAvatarPartWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarPart);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 18, 8);
		Utils.RegisterFunc(L, -3, "IsValid", _m_IsValid);
		Utils.RegisterFunc(L, -3, "UpdateLod", _m_UpdateLod);
		Utils.RegisterFunc(L, -3, "UpdateMaterialData", _m_UpdateMaterialData);
		Utils.RegisterFunc(L, -3, "GetAllInsMaterialNoAlloc", _m_GetAllInsMaterialNoAlloc);
		Utils.RegisterFunc(L, -3, "ResetAllRendererBlockData", _m_ResetAllRendererBlockData);
		Utils.RegisterFunc(L, -3, "UpdateBlockData", _m_UpdateBlockData);
		Utils.RegisterFunc(L, -3, "RefreshBlendShapeCount", _m_RefreshBlendShapeCount);
		Utils.RegisterFunc(L, -3, "ClearBlendShape", _m_ClearBlendShape);
		Utils.RegisterFunc(L, -3, "UpdateBone", _m_UpdateBone);
		Utils.RegisterFunc(L, -3, "ResetBonePosAndRotate", _m_ResetBonePosAndRotate);
		Utils.RegisterFunc(L, -3, "SetDirection", _m_SetDirection);
		Utils.RegisterFunc(L, -3, "ClearColor", _m_ClearColor);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -2, "tempCachedLodMap", _g_get_tempCachedLodMap);
		Utils.RegisterFunc(L, -2, "partAsset", _g_get_partAsset);
		Utils.RegisterFunc(L, -2, "meshDatas", _g_get_meshDatas);
		Utils.RegisterFunc(L, -2, "theoryLodLv", _g_get_theoryLodLv);
		Utils.RegisterFunc(L, -2, "practicalLodLv", _g_get_practicalLodLv);
		Utils.RegisterFunc(L, -2, "rendererUsedCount", _g_get_rendererUsedCount);
		Utils.RegisterFunc(L, -2, "isLoading", _g_get_isLoading);
		Utils.RegisterFunc(L, -2, "isLoaded", _g_get_isLoaded);
		Utils.RegisterFunc(L, -2, "customMatParamList", _g_get_customMatParamList);
		Utils.RegisterFunc(L, -2, "currentBlendShapeCount", _g_get_currentBlendShapeCount);
		Utils.RegisterFunc(L, -2, "partType", _g_get_partType);
		Utils.RegisterFunc(L, -2, "partName", _g_get_partName);
		Utils.RegisterFunc(L, -2, "isUpdateBone", _g_get_isUpdateBone);
		Utils.RegisterFunc(L, -2, "renderers", _g_get_renderers);
		Utils.RegisterFunc(L, -2, "biologyAvatar", _g_get_biologyAvatar);
		Utils.RegisterFunc(L, -2, "onPartPreUpdated", _g_get_onPartPreUpdated);
		Utils.RegisterFunc(L, -2, "onPartUpdated", _g_get_onPartUpdated);
		Utils.RegisterFunc(L, -1, "partType", _s_set_partType);
		Utils.RegisterFunc(L, -1, "partName", _s_set_partName);
		Utils.RegisterFunc(L, -1, "isUpdateBone", _s_set_isUpdateBone);
		Utils.RegisterFunc(L, -1, "renderers", _s_set_renderers);
		Utils.RegisterFunc(L, -1, "biologyAvatar", _s_set_biologyAvatar);
		Utils.RegisterFunc(L, -1, "onPartPreUpdated", _s_set_onPartPreUpdated);
		Utils.RegisterFunc(L, -1, "onPartUpdated", _s_set_onPartUpdated);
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
			if (LuaRef.lua_gettop(L) == 3 && objectTranslator.Assignable<BiologyAvatar>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.GetObject(L, 2, typeof(BiologyAvatar));
				string partName = Lua.lua_tostring(L, 3);
				AvatarPart o = new AvatarPart(biologyAvatar, partName);
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.AvatarPart constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsValid(IntPtr L)
	{
		try
		{
			bool value = ((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsValid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PartAsset.LodLv>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out PartAsset.LodLv v);
				bool isSync = LuaRef.lua_toboolean(L, 3);
				bool value = avatarPart.UpdateLod(v, isSync);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<PartAsset.LodLv>(L, 2))
			{
				objectTranslator.Get(L, 2, out PartAsset.LodLv v2);
				bool value2 = avatarPart.UpdateLod(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.AvatarPart.UpdateLod!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateMaterialData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			List<CustomBase> paramList = (List<CustomBase>)objectTranslator.GetObject(L, 2, typeof(List<CustomBase>));
			avatarPart.UpdateMaterialData(paramList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllInsMaterialNoAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			List<Material> list = (List<Material>)objectTranslator.GetObject(L, 2, typeof(List<Material>));
			avatarPart.GetAllInsMaterialNoAlloc(list);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAllRendererBlockData(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAllRendererBlockData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBlockData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			RendererData rendererData = (RendererData)objectTranslator.GetObject(L, 2, typeof(RendererData));
			avatarPart.UpdateBlockData(rendererData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshBlendShapeCount(IntPtr L)
	{
		try
		{
			int value = ((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshBlendShapeCount();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBlendShape(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBlendShape();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBone(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateBone();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetBonePosAndRotate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			BoneSerializeData boneSerializeData = (BoneSerializeData)objectTranslator.GetObject(L, 2, typeof(BoneSerializeData));
			avatarPart.ResetBonePosAndRotate(boneSerializeData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			avatarPart.SetDirection(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearColor(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearColor();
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
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool useForceUnload = LuaRef.lua_toboolean(L, 2);
				avatarPart.Dispose(useForceUnload);
				return 0;
			}
			if (num == 1)
			{
				avatarPart.Dispose();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.AvatarPart.Dispose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tempCachedLodMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.tempCachedLodMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_partAsset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.partAsset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_meshDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.meshDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_theoryLodLv(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.theoryLodLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_practicalLodLv(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.practicalLodLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rendererUsedCount(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, avatarPart.rendererUsedCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLoading(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarPart.isLoading);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLoaded(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarPart.isLoaded);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customMatParamList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.customMatParamList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentBlendShapeCount(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, avatarPart.currentBlendShapeCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_partType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.partType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_partName(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarPart.partName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isUpdateBone(IntPtr L)
	{
		try
		{
			AvatarPart avatarPart = (AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarPart.isUpdateBone);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.renderers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_biologyAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.biologyAvatar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPartPreUpdated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.onPartPreUpdated);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPartUpdated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarPart.onPartUpdated);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_partType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarPart avatarPart = (AvatarPart)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PartAsset.PartType v);
			avatarPart.partType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_partName(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).partName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isUpdateBone(IntPtr L)
	{
		try
		{
			((AvatarPart)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isUpdateBone = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarPart)objectTranslator.FastGetCSObj(L, 1)).renderers = (List<RendererData>)objectTranslator.GetObject(L, 2, typeof(List<RendererData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_biologyAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarPart)objectTranslator.FastGetCSObj(L, 1)).biologyAvatar = (BiologyAvatar)objectTranslator.GetObject(L, 2, typeof(BiologyAvatar));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPartPreUpdated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarPart)objectTranslator.FastGetCSObj(L, 1)).onPartPreUpdated = objectTranslator.GetDelegate<Action<AvatarPart>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPartUpdated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarPart)objectTranslator.FastGetCSObj(L, 1)).onPartUpdated = objectTranslator.GetDelegate<Action<AvatarPart>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

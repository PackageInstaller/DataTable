using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class EffectMaterialHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EffectMaterialHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 14, 12);
		Utils.RegisterFunc(L, -3, "ReTarget", _m_ReTarget);
		Utils.RegisterFunc(L, -3, "GetCharacterRoot", _m_GetCharacterRoot);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetFade", _m_SetFade);
		Utils.RegisterFunc(L, -3, "CollectRenderer", _m_CollectRenderer);
		Utils.RegisterFunc(L, -2, "IsTimelineMainCharacter", _g_get_IsTimelineMainCharacter);
		Utils.RegisterFunc(L, -2, "insMaterial", _g_get_insMaterial);
		Utils.RegisterFunc(L, -2, "characterRoot", _g_get_characterRoot);
		Utils.RegisterFunc(L, -2, "useSelfRoot", _g_get_useSelfRoot);
		Utils.RegisterFunc(L, -2, "renderers", _g_get_renderers);
		Utils.RegisterFunc(L, -2, "cullings", _g_get_cullings);
		Utils.RegisterFunc(L, -2, "material", _g_get_material);
		Utils.RegisterFunc(L, -2, "removeNullMat", _g_get_removeNullMat);
		Utils.RegisterFunc(L, -2, "useSharedMaterial", _g_get_useSharedMaterial);
		Utils.RegisterFunc(L, -2, "UseCharacterFade", _g_get_UseCharacterFade);
		Utils.RegisterFunc(L, -2, "renderersfade", _g_get_renderersfade);
		Utils.RegisterFunc(L, -2, "targets", _g_get_targets);
		Utils.RegisterFunc(L, -2, "visibility", _g_get_visibility);
		Utils.RegisterFunc(L, -2, "materialIDs", _g_get_materialIDs);
		Utils.RegisterFunc(L, -1, "characterRoot", _s_set_characterRoot);
		Utils.RegisterFunc(L, -1, "useSelfRoot", _s_set_useSelfRoot);
		Utils.RegisterFunc(L, -1, "renderers", _s_set_renderers);
		Utils.RegisterFunc(L, -1, "cullings", _s_set_cullings);
		Utils.RegisterFunc(L, -1, "material", _s_set_material);
		Utils.RegisterFunc(L, -1, "removeNullMat", _s_set_removeNullMat);
		Utils.RegisterFunc(L, -1, "useSharedMaterial", _s_set_useSharedMaterial);
		Utils.RegisterFunc(L, -1, "UseCharacterFade", _s_set_UseCharacterFade);
		Utils.RegisterFunc(L, -1, "renderersfade", _s_set_renderersfade);
		Utils.RegisterFunc(L, -1, "visibility", _s_set_visibility);
		Utils.RegisterFunc(L, -1, "materialIDs", _s_set_materialIDs);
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
				EffectMaterialHelper o = new EffectMaterialHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to EffectMaterialHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			GameObject newTarget = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			effectMaterialHelper.ReTarget(newTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject characterRoot = ((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).GetCharacterRoot();
			objectTranslator.Push(L, characterRoot);
			return 1;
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
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFade(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float fade = (float)LuaRef.lua_tonumber(L, 2);
			effectMaterialHelper.SetFade(fade);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectRenderer(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CollectRenderer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsTimelineMainCharacter(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectMaterialHelper.IsTimelineMainCharacter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_insMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.insMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.characterRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useSelfRoot(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectMaterialHelper.useSelfRoot);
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
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.renderers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cullings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.cullings);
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
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.material);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_removeNullMat(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectMaterialHelper.removeNullMat);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useSharedMaterial(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectMaterialHelper.useSharedMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UseCharacterFade(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectMaterialHelper.UseCharacterFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderersfade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.renderersfade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.targets);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_visibility(IntPtr L)
	{
		try
		{
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectMaterialHelper.visibility);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_materialIDs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectMaterialHelper effectMaterialHelper = (EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectMaterialHelper.materialIDs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).characterRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useSelfRoot(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useSelfRoot = LuaRef.lua_toboolean(L, 2);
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
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).renderers = (List<SkinnedMeshRenderer>)objectTranslator.GetObject(L, 2, typeof(List<SkinnedMeshRenderer>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cullings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).cullings = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_removeNullMat(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).removeNullMat = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useSharedMaterial(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useSharedMaterial = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UseCharacterFade(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UseCharacterFade = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderersfade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).renderersfade = (Renderer[])objectTranslator.GetObject(L, 2, typeof(Renderer[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_visibility(IntPtr L)
	{
		try
		{
			((EffectMaterialHelper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).visibility = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_materialIDs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectMaterialHelper)objectTranslator.FastGetCSObj(L, 1)).materialIDs = (List<int?>)objectTranslator.GetObject(L, 2, typeof(List<int?>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

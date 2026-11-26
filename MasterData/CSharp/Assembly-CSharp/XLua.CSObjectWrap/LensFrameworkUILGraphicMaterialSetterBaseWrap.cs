using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILGraphicMaterialSetterBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LGraphicMaterialSetterBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 1, 1);
		Utils.RegisterFunc(L, -3, "SetChildrenDirty", _m_SetChildrenDirty);
		Utils.RegisterFunc(L, -3, "SetMaterialDirty", _m_SetMaterialDirty);
		Utils.RegisterFunc(L, -3, "GetModifiedMaterial", _m_GetModifiedMaterial);
		Utils.RegisterFunc(L, -3, "AddFollow", _m_AddFollow);
		Utils.RegisterFunc(L, -3, "RemoveFollow", _m_RemoveFollow);
		Utils.RegisterFunc(L, -3, "CreateModifiedMaterial", _m_CreateModifiedMaterial);
		Utils.RegisterFunc(L, -3, "ReleaseModifiedMaterial", _m_ReleaseModifiedMaterial);
		Utils.RegisterFunc(L, -2, "ApplyChildren", _g_get_ApplyChildren);
		Utils.RegisterFunc(L, -1, "ApplyChildren", _s_set_ApplyChildren);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.LGraphicMaterialSetterBase does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChildrenDirty(IntPtr L)
	{
		try
		{
			((LGraphicMaterialSetterBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetChildrenDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMaterialDirty(IntPtr L)
	{
		try
		{
			((LGraphicMaterialSetterBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetMaterialDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModifiedMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)objectTranslator.FastGetCSObj(L, 1);
			Material baseMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			Material modifiedMaterial = lGraphicMaterialSetterBase.GetModifiedMaterial(baseMaterial);
			objectTranslator.Push(L, modifiedMaterial);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFollow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)objectTranslator.FastGetCSObj(L, 1);
			LGraphicMaterialFollowSetter setter = (LGraphicMaterialFollowSetter)objectTranslator.GetObject(L, 2, typeof(LGraphicMaterialFollowSetter));
			lGraphicMaterialSetterBase.AddFollow(setter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveFollow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)objectTranslator.FastGetCSObj(L, 1);
			LGraphicMaterialFollowSetter setter = (LGraphicMaterialFollowSetter)objectTranslator.GetObject(L, 2, typeof(LGraphicMaterialFollowSetter));
			lGraphicMaterialSetterBase.RemoveFollow(setter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateModifiedMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)objectTranslator.FastGetCSObj(L, 1);
			Material baseMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			Material o = lGraphicMaterialSetterBase.CreateModifiedMaterial(baseMaterial);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseModifiedMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)objectTranslator.FastGetCSObj(L, 1);
			Material baseMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			lGraphicMaterialSetterBase.ReleaseModifiedMaterial(baseMaterial);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApplyChildren(IntPtr L)
	{
		try
		{
			LGraphicMaterialSetterBase lGraphicMaterialSetterBase = (LGraphicMaterialSetterBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGraphicMaterialSetterBase.ApplyChildren);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ApplyChildren(IntPtr L)
	{
		try
		{
			((LGraphicMaterialSetterBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ApplyChildren = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

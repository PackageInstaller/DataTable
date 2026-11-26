using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class EffectAutoMultiColWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EffectAutoMultiCol);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 8, 8);
		Utils.RegisterFunc(L, -3, "FillMaterial", _m_FillMaterial);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "BindTarget", _m_BindTarget);
		Utils.RegisterFunc(L, -3, "UnBindTarget", _m_UnBindTarget);
		Utils.RegisterFunc(L, -3, "RefreshMat", _m_RefreshMat);
		Utils.RegisterFunc(L, -3, "CollectRenderer", _m_CollectRenderer);
		Utils.RegisterFunc(L, -2, "characterRoot", _g_get_characterRoot);
		Utils.RegisterFunc(L, -2, "renderers", _g_get_renderers);
		Utils.RegisterFunc(L, -2, "cullings", _g_get_cullings);
		Utils.RegisterFunc(L, -2, "isCullingBodyEffectMesh", _g_get_isCullingBodyEffectMesh);
		Utils.RegisterFunc(L, -2, "enableEffectMultiColor", _g_get_enableEffectMultiColor);
		Utils.RegisterFunc(L, -2, "effectMultiColor", _g_get_effectMultiColor);
		Utils.RegisterFunc(L, -2, "effectFadeControl", _g_get_effectFadeControl);
		Utils.RegisterFunc(L, -2, "fadeClip", _g_get_fadeClip);
		Utils.RegisterFunc(L, -1, "characterRoot", _s_set_characterRoot);
		Utils.RegisterFunc(L, -1, "renderers", _s_set_renderers);
		Utils.RegisterFunc(L, -1, "cullings", _s_set_cullings);
		Utils.RegisterFunc(L, -1, "isCullingBodyEffectMesh", _s_set_isCullingBodyEffectMesh);
		Utils.RegisterFunc(L, -1, "enableEffectMultiColor", _s_set_enableEffectMultiColor);
		Utils.RegisterFunc(L, -1, "effectMultiColor", _s_set_effectMultiColor);
		Utils.RegisterFunc(L, -1, "effectFadeControl", _s_set_effectFadeControl);
		Utils.RegisterFunc(L, -1, "fadeClip", _s_set_fadeClip);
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
				EffectAutoMultiCol o = new EffectAutoMultiCol();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to EffectAutoMultiCol constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			Renderer renderer = (Renderer)objectTranslator.GetObject(L, 2, typeof(Renderer));
			effectAutoMultiCol.FillMaterial(renderer);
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
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			IModel model = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
			effectAutoMultiCol.BindTarget(model);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnBindTarget(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnBindTarget();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshMat(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshMat();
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
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CollectRenderer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectAutoMultiCol.characterRoot);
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
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectAutoMultiCol.renderers);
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
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectAutoMultiCol.cullings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isCullingBodyEffectMesh(IntPtr L)
	{
		try
		{
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectAutoMultiCol.isCullingBodyEffectMesh);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableEffectMultiColor(IntPtr L)
	{
		try
		{
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectAutoMultiCol.enableEffectMultiColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectMultiColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, effectAutoMultiCol.effectMultiColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectFadeControl(IntPtr L)
	{
		try
		{
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectAutoMultiCol.effectFadeControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fadeClip(IntPtr L)
	{
		try
		{
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectAutoMultiCol.fadeClip);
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
			((EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1)).characterRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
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
			((EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1)).renderers = (List<Renderer>)objectTranslator.GetObject(L, 2, typeof(List<Renderer>));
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
			((EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1)).cullings = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isCullingBodyEffectMesh(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isCullingBodyEffectMesh = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableEffectMultiColor(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableEffectMultiColor = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectMultiColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectAutoMultiCol effectAutoMultiCol = (EffectAutoMultiCol)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			effectAutoMultiCol.effectMultiColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectFadeControl(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).effectFadeControl = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fadeClip(IntPtr L)
	{
		try
		{
			((EffectAutoMultiCol)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fadeClip = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

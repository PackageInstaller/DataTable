using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIUIBindingBindConfigWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIBinding.BindConfig);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 4, 4);
		Utils.RegisterFunc(L, -2, "binderType", _g_get_binderType);
		Utils.RegisterFunc(L, -2, "obj", _g_get_obj);
		Utils.RegisterFunc(L, -2, "attributeType", _g_get_attributeType);
		Utils.RegisterFunc(L, -2, "orderId", _g_get_orderId);
		Utils.RegisterFunc(L, -1, "binderType", _s_set_binderType);
		Utils.RegisterFunc(L, -1, "obj", _s_set_obj);
		Utils.RegisterFunc(L, -1, "attributeType", _s_set_attributeType);
		Utils.RegisterFunc(L, -1, "orderId", _s_set_orderId);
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
				UIBinding.BindConfig o = new UIBinding.BindConfig();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.UIBinding.BindConfig constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_binderType(IntPtr L)
	{
		try
		{
			UIBinding.BindConfig bindConfig = (UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, bindConfig.binderType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding.BindConfig bindConfig = (UIBinding.BindConfig)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, bindConfig.obj);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attributeType(IntPtr L)
	{
		try
		{
			UIBinding.BindConfig bindConfig = (UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, bindConfig.attributeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_orderId(IntPtr L)
	{
		try
		{
			UIBinding.BindConfig bindConfig = (UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, bindConfig.orderId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_binderType(IntPtr L)
	{
		try
		{
			((UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).binderType = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_obj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIBinding.BindConfig)objectTranslator.FastGetCSObj(L, 1)).obj = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attributeType(IntPtr L)
	{
		try
		{
			((UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).attributeType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_orderId(IntPtr L)
	{
		try
		{
			((UIBinding.BindConfig)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).orderId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

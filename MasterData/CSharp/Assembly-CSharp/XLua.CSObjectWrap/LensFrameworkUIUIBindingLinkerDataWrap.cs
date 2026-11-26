using System;
using Lens.Framework.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIUIBindingLinkerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIBinding.LinkerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 2, 2);
		Utils.RegisterFunc(L, -2, "label", _g_get_label);
		Utils.RegisterFunc(L, -2, "attributeType", _g_get_attributeType);
		Utils.RegisterFunc(L, -1, "label", _s_set_label);
		Utils.RegisterFunc(L, -1, "attributeType", _s_set_attributeType);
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
				UIBinding.LinkerData o = new UIBinding.LinkerData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.UIBinding.LinkerData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_label(IntPtr L)
	{
		try
		{
			UIBinding.LinkerData linkerData = (UIBinding.LinkerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, linkerData.label);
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
			UIBinding.LinkerData linkerData = (UIBinding.LinkerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, linkerData.attributeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_label(IntPtr L)
	{
		try
		{
			((UIBinding.LinkerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).label = Lua.lua_tostring(L, 2);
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
			((UIBinding.LinkerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).attributeType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

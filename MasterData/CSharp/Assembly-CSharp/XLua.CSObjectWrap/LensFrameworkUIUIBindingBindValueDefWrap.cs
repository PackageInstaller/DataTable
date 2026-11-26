using System;
using Lens.Framework.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIUIBindingBindValueDefWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIBinding.BindValueDef);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 2, 0);
		Utils.RegisterFunc(L, -2, "bindName", _g_get_bindName);
		Utils.RegisterFunc(L, -2, "value", _g_get_value);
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
	private static int _g_get_bindName(IntPtr L)
	{
		try
		{
			UIBinding.BindValueDef bindValueDef = (UIBinding.BindValueDef)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, bindValueDef.bindName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_value(IntPtr L)
	{
		try
		{
			UIBinding.BindValueDef bindValueDef = (UIBinding.BindValueDef)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (bindValueDef.valueType)
			{
			case UIBinding.BindValueType.Int:
				LuaRef.xlua_pushinteger(L, bindValueDef.intValue);
				break;
			case UIBinding.BindValueType.Float:
				LuaRef.lua_pushnumber(L, bindValueDef.floatValue);
				break;
			case UIBinding.BindValueType.Bool:
				LuaRef.lua_pushboolean(L, bindValueDef.boolValue);
				break;
			case UIBinding.BindValueType.String:
				Lua.lua_pushstring(L, bindValueDef.stringValue);
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

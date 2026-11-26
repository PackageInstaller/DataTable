using System;
using Lens.Framework.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILTextShowToolWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LTextShowToolWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "SwitchOpen", _m_SwitchOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSHowText", _m_IsSHowText_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddTmpString", _m_AddTmpString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetShowText", _m_GetShowText_xlua_st_);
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
				LTextShowToolWrapper o = new LTextShowToolWrapper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LTextShowToolWrapper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchOpen_xlua_st_(IntPtr L)
	{
		try
		{
			LTextShowToolWrapper.SwitchOpen(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSHowText_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LTextShowToolWrapper.IsSHowText();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTmpString_xlua_st_(IntPtr L)
	{
		try
		{
			string text = Lua.lua_tostring(L, 1);
			string key = Lua.lua_tostring(L, 2);
			LTextShowToolWrapper.AddTmpString(text, key);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowText_xlua_st_(IntPtr L)
	{
		try
		{
			string showText = LTextShowToolWrapper.GetShowText(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, showText);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

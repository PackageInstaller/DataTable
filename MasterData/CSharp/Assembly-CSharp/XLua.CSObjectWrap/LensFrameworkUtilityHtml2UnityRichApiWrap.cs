using System;
using System.Collections.Generic;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityHtml2UnityRichApiWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Html2UnityRichApi);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "ReplaceStartEnBlank", _m_ReplaceStartEnBlank_xlua_st_);
		Utils.RegisterFunc(L, -4, "ToUnityRichText", _m_ToUnityRichText_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "NON_BREAK_SPACE", '\u00a0');
		Utils.RegisterObject(L, translator, -4, "HALF_WIDTH_SPACE", ' ');
		Utils.RegisterObject(L, translator, -4, "CHINESE_SPACE", '\u3000');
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
				Html2UnityRichApi o = new Html2UnityRichApi();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.Html2UnityRichApi constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReplaceStartEnBlank_xlua_st_(IntPtr L)
	{
		try
		{
			string str = Html2UnityRichApi.ReplaceStartEnBlank(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToUnityRichText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<Html2UnityRichApi.HtmlToUnityRichData> o = Html2UnityRichApi.ToUnityRichText(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

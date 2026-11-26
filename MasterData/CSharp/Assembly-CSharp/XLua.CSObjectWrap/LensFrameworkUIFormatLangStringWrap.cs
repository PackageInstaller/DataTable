using System;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIFormatLangStringWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FormatLangString);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 3, 0);
		Utils.RegisterFunc(L, -3, "SetLangString", _m_SetLangString);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -2, "LangKey", _g_get_LangKey);
		Utils.RegisterFunc(L, -2, "Group", _g_get_Group);
		Utils.RegisterFunc(L, -2, "Value", _g_get_Value);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "Get", _m_Get_xlua_st_);
		Utils.RegisterFunc(L, -4, "LuaCast", _m_LuaCast_xlua_st_);
		Utils.RegisterFunc(L, -4, "Free", _m_Free_xlua_st_);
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
				FormatLangString o = new FormatLangString();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.FormatLangString constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 0)
			{
				FormatLangString o = FormatLangString.Get();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num >= 1 && objectTranslator.Assignable<LangString>(L, 1) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
			{
				LangString ls = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object[] param = objectTranslator.GetParams<object>(L, 2);
				FormatLangString o2 = FormatLangString.Get(ls, param);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				LangString ls2 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param2 = objectTranslator.GetObject(L, 2, typeof(object));
				object param3 = objectTranslator.GetObject(L, 3, typeof(object));
				object param4 = objectTranslator.GetObject(L, 4, typeof(object));
				object param5 = objectTranslator.GetObject(L, 5, typeof(object));
				object param6 = objectTranslator.GetObject(L, 6, typeof(object));
				object param7 = objectTranslator.GetObject(L, 7, typeof(object));
				FormatLangString o3 = FormatLangString.Get(ls2, param2, param3, param4, param5, param6, param7);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				LangString ls3 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param8 = objectTranslator.GetObject(L, 2, typeof(object));
				object param9 = objectTranslator.GetObject(L, 3, typeof(object));
				object param10 = objectTranslator.GetObject(L, 4, typeof(object));
				object param11 = objectTranslator.GetObject(L, 5, typeof(object));
				object param12 = objectTranslator.GetObject(L, 6, typeof(object));
				FormatLangString o4 = FormatLangString.Get(ls3, param8, param9, param10, param11, param12);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				LangString ls4 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param13 = objectTranslator.GetObject(L, 2, typeof(object));
				object param14 = objectTranslator.GetObject(L, 3, typeof(object));
				object param15 = objectTranslator.GetObject(L, 4, typeof(object));
				object param16 = objectTranslator.GetObject(L, 5, typeof(object));
				FormatLangString o5 = FormatLangString.Get(ls4, param13, param14, param15, param16);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				LangString ls5 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param17 = objectTranslator.GetObject(L, 2, typeof(object));
				object param18 = objectTranslator.GetObject(L, 3, typeof(object));
				object param19 = objectTranslator.GetObject(L, 4, typeof(object));
				FormatLangString o6 = FormatLangString.Get(ls5, param17, param18, param19);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				LangString ls6 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param20 = objectTranslator.GetObject(L, 2, typeof(object));
				object param21 = objectTranslator.GetObject(L, 3, typeof(object));
				FormatLangString o7 = FormatLangString.Get(ls6, param20, param21);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<LangString>(L, 1) && objectTranslator.Assignable<object>(L, 2))
			{
				LangString ls7 = (LangString)objectTranslator.GetObject(L, 1, typeof(LangString));
				object param22 = objectTranslator.GetObject(L, 2, typeof(object));
				FormatLangString o8 = FormatLangString.Get(ls7, param22);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<LangString>(L, 1))
			{
				FormatLangString o9 = FormatLangString.Get((LangString)objectTranslator.GetObject(L, 1, typeof(LangString)));
				objectTranslator.Push(L, o9);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.FormatLangString.Get!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LuaCast_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IntPtr l = LuaRef.lua_touserdata(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			FormatLangString.LuaCast(l, idx, out var val);
			objectTranslator.Push(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Free_xlua_st_(IntPtr L)
	{
		try
		{
			FormatLangString.Free((FormatLangString)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(FormatLangString)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLangString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormatLangString formatLangString = (FormatLangString)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num >= 2 && objectTranslator.Assignable<LangString>(L, 2) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || objectTranslator.Assignable<object>(L, 3)))
			{
				LangString ls = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object[] param = objectTranslator.GetParams<object>(L, 3);
				formatLangString.SetLangString(ls, param);
				return 0;
			}
			if (num >= 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 4) || objectTranslator.Assignable<object>(L, 4)))
			{
				string text = Lua.lua_tostring(L, 2);
				long langKey = LuaRef.lua_toint64(L, 3);
				object[] param2 = objectTranslator.GetParams<object>(L, 4);
				formatLangString.SetLangString(text, langKey, param2);
				return 0;
			}
			if (num == 8 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8))
			{
				LangString ls2 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param3 = objectTranslator.GetObject(L, 3, typeof(object));
				object param4 = objectTranslator.GetObject(L, 4, typeof(object));
				object param5 = objectTranslator.GetObject(L, 5, typeof(object));
				object param6 = objectTranslator.GetObject(L, 6, typeof(object));
				object param7 = objectTranslator.GetObject(L, 7, typeof(object));
				object param8 = objectTranslator.GetObject(L, 8, typeof(object));
				formatLangString.SetLangString(ls2, param3, param4, param5, param6, param7, param8);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				LangString ls3 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param9 = objectTranslator.GetObject(L, 3, typeof(object));
				object param10 = objectTranslator.GetObject(L, 4, typeof(object));
				object param11 = objectTranslator.GetObject(L, 5, typeof(object));
				object param12 = objectTranslator.GetObject(L, 6, typeof(object));
				object param13 = objectTranslator.GetObject(L, 7, typeof(object));
				formatLangString.SetLangString(ls3, param9, param10, param11, param12, param13);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				LangString ls4 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param14 = objectTranslator.GetObject(L, 3, typeof(object));
				object param15 = objectTranslator.GetObject(L, 4, typeof(object));
				object param16 = objectTranslator.GetObject(L, 5, typeof(object));
				object param17 = objectTranslator.GetObject(L, 6, typeof(object));
				formatLangString.SetLangString(ls4, param14, param15, param16, param17);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				LangString ls5 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param18 = objectTranslator.GetObject(L, 3, typeof(object));
				object param19 = objectTranslator.GetObject(L, 4, typeof(object));
				object param20 = objectTranslator.GetObject(L, 5, typeof(object));
				formatLangString.SetLangString(ls5, param18, param19, param20);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				LangString ls6 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param21 = objectTranslator.GetObject(L, 3, typeof(object));
				object param22 = objectTranslator.GetObject(L, 4, typeof(object));
				formatLangString.SetLangString(ls6, param21, param22);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				LangString ls7 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param23 = objectTranslator.GetObject(L, 3, typeof(object));
				formatLangString.SetLangString(ls7, param23);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LangString>(L, 2))
			{
				LangString ls8 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				formatLangString.SetLangString(ls8);
				return 0;
			}
			if (num == 9 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8) && objectTranslator.Assignable<object>(L, 9))
			{
				string text2 = Lua.lua_tostring(L, 2);
				long langKey2 = LuaRef.lua_toint64(L, 3);
				object param24 = objectTranslator.GetObject(L, 4, typeof(object));
				object param25 = objectTranslator.GetObject(L, 5, typeof(object));
				object param26 = objectTranslator.GetObject(L, 6, typeof(object));
				object param27 = objectTranslator.GetObject(L, 7, typeof(object));
				object param28 = objectTranslator.GetObject(L, 8, typeof(object));
				object param29 = objectTranslator.GetObject(L, 9, typeof(object));
				formatLangString.SetLangString(text2, langKey2, param24, param25, param26, param27, param28, param29);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8))
			{
				string text3 = Lua.lua_tostring(L, 2);
				long langKey3 = LuaRef.lua_toint64(L, 3);
				object param30 = objectTranslator.GetObject(L, 4, typeof(object));
				object param31 = objectTranslator.GetObject(L, 5, typeof(object));
				object param32 = objectTranslator.GetObject(L, 6, typeof(object));
				object param33 = objectTranslator.GetObject(L, 7, typeof(object));
				object param34 = objectTranslator.GetObject(L, 8, typeof(object));
				formatLangString.SetLangString(text3, langKey3, param30, param31, param32, param33, param34);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				string text4 = Lua.lua_tostring(L, 2);
				long langKey4 = LuaRef.lua_toint64(L, 3);
				object param35 = objectTranslator.GetObject(L, 4, typeof(object));
				object param36 = objectTranslator.GetObject(L, 5, typeof(object));
				object param37 = objectTranslator.GetObject(L, 6, typeof(object));
				object param38 = objectTranslator.GetObject(L, 7, typeof(object));
				formatLangString.SetLangString(text4, langKey4, param35, param36, param37, param38);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				string text5 = Lua.lua_tostring(L, 2);
				long langKey5 = LuaRef.lua_toint64(L, 3);
				object param39 = objectTranslator.GetObject(L, 4, typeof(object));
				object param40 = objectTranslator.GetObject(L, 5, typeof(object));
				object param41 = objectTranslator.GetObject(L, 6, typeof(object));
				formatLangString.SetLangString(text5, langKey5, param39, param40, param41);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				string text6 = Lua.lua_tostring(L, 2);
				long langKey6 = LuaRef.lua_toint64(L, 3);
				object param42 = objectTranslator.GetObject(L, 4, typeof(object));
				object param43 = objectTranslator.GetObject(L, 5, typeof(object));
				formatLangString.SetLangString(text6, langKey6, param42, param43);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4))
			{
				string text7 = Lua.lua_tostring(L, 2);
				long langKey7 = LuaRef.lua_toint64(L, 3);
				object param44 = objectTranslator.GetObject(L, 4, typeof(object));
				formatLangString.SetLangString(text7, langKey7, param44);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				string text8 = Lua.lua_tostring(L, 2);
				long langKey8 = LuaRef.lua_toint64(L, 3);
				formatLangString.SetLangString(text8, langKey8);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.FormatLangString.SetLangString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((FormatLangString)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LangKey(IntPtr L)
	{
		try
		{
			FormatLangString formatLangString = (FormatLangString)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, formatLangString.LangKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Group(IntPtr L)
	{
		try
		{
			FormatLangString formatLangString = (FormatLangString)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, formatLangString.Group);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Value(IntPtr L)
	{
		try
		{
			FormatLangString formatLangString = (FormatLangString)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, formatLangString.Value);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

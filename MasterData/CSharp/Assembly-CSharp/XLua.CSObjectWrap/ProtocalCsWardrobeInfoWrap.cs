using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsWardrobeInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WardrobeInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 5, 3);
		Utils.RegisterFunc(L, -3, "SetSex", _m_SetSex);
		Utils.RegisterFunc(L, -3, "ShouldSerializeSex", _m_ShouldSerializeSex);
		Utils.RegisterFunc(L, -3, "ResetSex", _m_ResetSex);
		Utils.RegisterFunc(L, -3, "SetHeight", _m_SetHeight);
		Utils.RegisterFunc(L, -3, "ShouldSerializeHeight", _m_ShouldSerializeHeight);
		Utils.RegisterFunc(L, -3, "ResetHeight", _m_ResetHeight);
		Utils.RegisterFunc(L, -3, "SetComplexion", _m_SetComplexion);
		Utils.RegisterFunc(L, -3, "ShouldSerializeComplexion", _m_ShouldSerializeComplexion);
		Utils.RegisterFunc(L, -3, "ResetComplexion", _m_ResetComplexion);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "parts", _g_get_parts);
		Utils.RegisterFunc(L, -2, "sex", _g_get_sex);
		Utils.RegisterFunc(L, -2, "height", _g_get_height);
		Utils.RegisterFunc(L, -2, "avatars", _g_get_avatars);
		Utils.RegisterFunc(L, -2, "complexion", _g_get_complexion);
		Utils.RegisterFunc(L, -1, "sex", _s_set_sex);
		Utils.RegisterFunc(L, -1, "height", _s_set_height);
		Utils.RegisterFunc(L, -1, "complexion", _s_set_complexion);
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
				WardrobeInfo o = new WardrobeInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.WardrobeInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSex(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint sex = LuaRef.xlua_touint(L, 2);
			wardrobeInfo.SetSex(sex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeSex(IntPtr L)
	{
		try
		{
			bool value = ((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeSex();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSex(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSex();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeight(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint height = LuaRef.xlua_touint(L, 2);
			wardrobeInfo.SetHeight(height);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeHeight(IntPtr L)
	{
		try
		{
			bool value = ((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeHeight();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetHeight(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetHeight();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetComplexion(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint complexion = LuaRef.xlua_touint(L, 2);
			wardrobeInfo.SetComplexion(complexion);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeComplexion(IntPtr L)
	{
		try
		{
			bool value = ((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeComplexion();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetComplexion(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetComplexion();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WardrobeInfo wardrobeInfo = (WardrobeInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, wardrobeInfo.parts);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sex(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, wardrobeInfo.sex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_height(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, wardrobeInfo.height);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatars(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WardrobeInfo wardrobeInfo = (WardrobeInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, wardrobeInfo.avatars);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_complexion(IntPtr L)
	{
		try
		{
			WardrobeInfo wardrobeInfo = (WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, wardrobeInfo.complexion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sex(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_height(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).height = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_complexion(IntPtr L)
	{
		try
		{
			((WardrobeInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).complexion = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

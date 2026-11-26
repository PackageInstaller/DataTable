using System;
using Lens.Framework.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILFrameAnimImageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LFrameAnimImage);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 8, 7);
		Utils.RegisterFunc(L, -3, "LoadTexture", _m_LoadTexture);
		Utils.RegisterFunc(L, -3, "SetFrameIndex", _m_SetFrameIndex);
		Utils.RegisterFunc(L, -2, "frameCountPerRow", _g_get_frameCountPerRow);
		Utils.RegisterFunc(L, -2, "frameCountPerCol", _g_get_frameCountPerCol);
		Utils.RegisterFunc(L, -2, "frameCount", _g_get_frameCount);
		Utils.RegisterFunc(L, -2, "frameAnimFps", _g_get_frameAnimFps);
		Utils.RegisterFunc(L, -2, "frameAnimParamsComplete", _g_get_frameAnimParamsComplete);
		Utils.RegisterFunc(L, -2, "frameSelectCount", _g_get_frameSelectCount);
		Utils.RegisterFunc(L, -2, "curFrameIndex", _g_get_curFrameIndex);
		Utils.RegisterFunc(L, -2, "bleedingRatio", _g_get_bleedingRatio);
		Utils.RegisterFunc(L, -1, "frameCountPerRow", _s_set_frameCountPerRow);
		Utils.RegisterFunc(L, -1, "frameCountPerCol", _s_set_frameCountPerCol);
		Utils.RegisterFunc(L, -1, "frameCount", _s_set_frameCount);
		Utils.RegisterFunc(L, -1, "frameAnimFps", _s_set_frameAnimFps);
		Utils.RegisterFunc(L, -1, "frameAnimParamsComplete", _s_set_frameAnimParamsComplete);
		Utils.RegisterFunc(L, -1, "frameSelectCount", _s_set_frameSelectCount);
		Utils.RegisterFunc(L, -1, "bleedingRatio", _s_set_bleedingRatio);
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
				LFrameAnimImage o = new LFrameAnimImage();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LFrameAnimImage constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTexture(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string texturePath = Lua.lua_tostring(L, 2);
			lFrameAnimImage.LoadTexture(texturePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFrameIndex(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int frameIndex = LuaRef.xlua_tointeger(L, 2);
			lFrameAnimImage.SetFrameIndex(frameIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameCountPerRow(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lFrameAnimImage.frameCountPerRow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameCountPerCol(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lFrameAnimImage.frameCountPerCol);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameCount(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lFrameAnimImage.frameCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameAnimFps(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lFrameAnimImage.frameAnimFps);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameAnimParamsComplete(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lFrameAnimImage.frameAnimParamsComplete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameSelectCount(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lFrameAnimImage.frameSelectCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curFrameIndex(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lFrameAnimImage.curFrameIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bleedingRatio(IntPtr L)
	{
		try
		{
			LFrameAnimImage lFrameAnimImage = (LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lFrameAnimImage.bleedingRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameCountPerRow(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameCountPerRow = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameCountPerCol(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameCountPerCol = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameCount(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameAnimFps(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameAnimFps = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameAnimParamsComplete(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameAnimParamsComplete = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameSelectCount(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameSelectCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bleedingRatio(IntPtr L)
	{
		try
		{
			((LFrameAnimImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bleedingRatio = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

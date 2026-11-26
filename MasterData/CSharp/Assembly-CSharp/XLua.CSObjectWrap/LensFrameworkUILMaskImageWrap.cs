using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILMaskImageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LMaskImage);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 7, 7);
		Utils.RegisterFunc(L, -3, "LoadSprite", _m_LoadSprite);
		Utils.RegisterFunc(L, -3, "OnSetDesaturate", _m_OnSetDesaturate);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "IsRaycastLocationValid", _m_IsRaycastLocationValid);
		Utils.RegisterFunc(L, -2, "spriteName", _g_get_spriteName);
		Utils.RegisterFunc(L, -2, "flipVertical", _g_get_flipVertical);
		Utils.RegisterFunc(L, -2, "flipHorizontal", _g_get_flipHorizontal);
		Utils.RegisterFunc(L, -2, "autoNativeSize", _g_get_autoNativeSize);
		Utils.RegisterFunc(L, -2, "cullNoneSprite", _g_get_cullNoneSprite);
		Utils.RegisterFunc(L, -2, "desaturate", _g_get_desaturate);
		Utils.RegisterFunc(L, -2, "alphaThreshold", _g_get_alphaThreshold);
		Utils.RegisterFunc(L, -1, "spriteName", _s_set_spriteName);
		Utils.RegisterFunc(L, -1, "flipVertical", _s_set_flipVertical);
		Utils.RegisterFunc(L, -1, "flipHorizontal", _s_set_flipHorizontal);
		Utils.RegisterFunc(L, -1, "autoNativeSize", _s_set_autoNativeSize);
		Utils.RegisterFunc(L, -1, "cullNoneSprite", _s_set_cullNoneSprite);
		Utils.RegisterFunc(L, -1, "desaturate", _s_set_desaturate);
		Utils.RegisterFunc(L, -1, "alphaThreshold", _s_set_alphaThreshold);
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
				LMaskImage o = new LMaskImage();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LMaskImage constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadSprite(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string spritePath = Lua.lua_tostring(L, 2);
				bool isSpriteAtlas = LuaRef.lua_toboolean(L, 3);
				lMaskImage.LoadSprite(spritePath, isSpriteAtlas);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string spritePath2 = Lua.lua_tostring(L, 2);
				lMaskImage.LoadSprite(spritePath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LMaskImage.LoadSprite!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetDesaturate(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetDesaturate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRaycastLocationValid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LMaskImage lMaskImage = (LMaskImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			Camera eventCamera = (Camera)objectTranslator.GetObject(L, 3, typeof(Camera));
			bool value = lMaskImage.IsRaycastLocationValid(val, eventCamera);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spriteName(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lMaskImage.spriteName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flipVertical(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lMaskImage.flipVertical);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flipHorizontal(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lMaskImage.flipHorizontal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoNativeSize(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lMaskImage.autoNativeSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cullNoneSprite(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lMaskImage.cullNoneSprite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desaturate(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lMaskImage.desaturate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_alphaThreshold(IntPtr L)
	{
		try
		{
			LMaskImage lMaskImage = (LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lMaskImage.alphaThreshold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spriteName(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).spriteName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flipVertical(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipVertical = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flipHorizontal(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipHorizontal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoNativeSize(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoNativeSize = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cullNoneSprite(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cullNoneSprite = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_desaturate(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).desaturate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_alphaThreshold(IntPtr L)
	{
		try
		{
			((LMaskImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alphaThreshold = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

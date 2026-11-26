using System;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILRawImageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LRawImage);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 4, 4);
		Utils.RegisterFunc(L, -3, "LoadTexture", _m_LoadTexture);
		Utils.RegisterFunc(L, -3, "LoadTextureAsync", _m_LoadTextureAsync);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "ShouldCheckRegion", _m_ShouldCheckRegion);
		Utils.RegisterFunc(L, -3, "GetLanguageResource", _m_GetLanguageResource);
		Utils.RegisterFunc(L, -3, "GetResourcePath", _m_GetResourcePath);
		Utils.RegisterFunc(L, -3, "SetResourcePath", _m_SetResourcePath);
		Utils.RegisterFunc(L, -3, "OnLanguageChange", _m_OnLanguageChange);
		Utils.RegisterFunc(L, -3, "UpdateLangTexture", _m_UpdateLangTexture);
		Utils.RegisterFunc(L, -2, "flipVertical", _g_get_flipVertical);
		Utils.RegisterFunc(L, -2, "flipHorizontal", _g_get_flipHorizontal);
		Utils.RegisterFunc(L, -2, "originalImagePath", _g_get_originalImagePath);
		Utils.RegisterFunc(L, -2, "cullNoneSprite", _g_get_cullNoneSprite);
		Utils.RegisterFunc(L, -1, "flipVertical", _s_set_flipVertical);
		Utils.RegisterFunc(L, -1, "flipHorizontal", _s_set_flipHorizontal);
		Utils.RegisterFunc(L, -1, "originalImagePath", _s_set_originalImagePath);
		Utils.RegisterFunc(L, -1, "cullNoneSprite", _s_set_cullNoneSprite);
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
				LRawImage o = new LRawImage();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LRawImage constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTexture(IntPtr L)
	{
		try
		{
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string texturePath = Lua.lua_tostring(L, 2);
			lRawImage.LoadTexture(texturePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTextureAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRawImage lRawImage = (LRawImage)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture>>(L, 3))
			{
				string texturePath = Lua.lua_tostring(L, 2);
				Action<Texture> onComplete = objectTranslator.GetDelegate<Action<Texture>>(L, 3);
				lRawImage.LoadTextureAsync(texturePath, onComplete);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string texturePath2 = Lua.lua_tostring(L, 2);
				lRawImage.LoadTextureAsync(texturePath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LRawImage.LoadTextureAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldCheckRegion(IntPtr L)
	{
		try
		{
			bool value = ((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldCheckRegion();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLanguageResource(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object languageResource = ((LRawImage)objectTranslator.FastGetCSObj(L, 1)).GetLanguageResource();
			objectTranslator.PushAny(L, languageResource);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetResourcePath(IntPtr L)
	{
		try
		{
			string resourcePath = ((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetResourcePath();
			Lua.lua_pushstring(L, resourcePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetResourcePath(IntPtr L)
	{
		try
		{
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string resourcePath = Lua.lua_tostring(L, 2);
			lRawImage.SetResourcePath(resourcePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLanguageChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRawImage lRawImage = (LRawImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out I18NConst.ELanguage v);
			lRawImage.OnLanguageChange(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLangTexture(IntPtr L)
	{
		try
		{
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string language = Lua.lua_tostring(L, 2);
				lRawImage.UpdateLangTexture(language);
				return 0;
			}
			if (num == 1)
			{
				lRawImage.UpdateLangTexture();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LRawImage.UpdateLangTexture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flipVertical(IntPtr L)
	{
		try
		{
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lRawImage.flipVertical);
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
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lRawImage.flipHorizontal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_originalImagePath(IntPtr L)
	{
		try
		{
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lRawImage.originalImagePath);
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
			LRawImage lRawImage = (LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lRawImage.cullNoneSprite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flipVertical(IntPtr L)
	{
		try
		{
			((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipVertical = LuaRef.lua_toboolean(L, 2);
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
			((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipHorizontal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_originalImagePath(IntPtr L)
	{
		try
		{
			((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).originalImagePath = Lua.lua_tostring(L, 2);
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
			((LRawImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cullNoneSprite = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

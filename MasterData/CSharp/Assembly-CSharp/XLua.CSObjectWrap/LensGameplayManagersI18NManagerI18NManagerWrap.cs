using System;
using Azur.Gameplay.Core.Event;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersI18NManagerI18NManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(I18NManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 13, 8, 0);
		Utils.RegisterFunc(L, -4, "SetLanguage", _m_SetLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAudioLanguage", _m_SetAudioLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCanvasWebViewLanguage", _m_SetCanvasWebViewLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSupport", _m_IsSupport_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLangAsset", _m_IsLangAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetImageAtlasName", _m_GetImageAtlasName_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLangSpriteAtlas", _m_IsLangSpriteAtlas_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertAssetPath", _m_ConvertAssetPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterI18NEvent", _m_RegisterI18NEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterI18NEvent", _m_UnregisterI18NEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLuaConfigRefreshAction", _m_SetLuaConfigRefreshAction_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "LangAssetManifestPath", "Config/LangAssetManifest.bytes");
		Utils.RegisterFunc(L, -2, "Region", _g_get_Region);
		Utils.RegisterFunc(L, -2, "DefaultLanguage", _g_get_DefaultLanguage);
		Utils.RegisterFunc(L, -2, "CurLanguage", _g_get_CurLanguage);
		Utils.RegisterFunc(L, -2, "CurLanguageTag", _g_get_CurLanguageTag);
		Utils.RegisterFunc(L, -2, "SupportedLanguages", _g_get_SupportedLanguages);
		Utils.RegisterFunc(L, -2, "SupportMultipleLanguages", _g_get_SupportMultipleLanguages);
		Utils.RegisterFunc(L, -2, "CurAudioLanguage", _g_get_CurAudioLanguage);
		Utils.RegisterFunc(L, -2, "CurAudioLanguageTag", _g_get_CurAudioLanguageTag);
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
				I18NManager o = new I18NManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<I18NConst.ELanguage>(L, 1))
			{
				objectTranslator.Get(L, 1, out I18NConst.ELanguage v);
				I18NManager.SetLanguage(v);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				I18NManager.SetLanguage(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager.SetLanguage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAudioLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<I18NConst.ELanguage>(L, 1))
			{
				objectTranslator.Get(L, 1, out I18NConst.ELanguage v);
				I18NManager.SetAudioLanguage(v);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				I18NManager.SetAudioLanguage(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager.SetAudioLanguage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanvasWebViewLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out I18NConst.ELanguage v);
			I18NManager.SetCanvasWebViewLanguage(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSupport_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out I18NConst.ELanguage v);
			bool value = I18NManager.IsSupport(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLangAsset_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = I18NManager.IsLangAsset(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetImageAtlasName_xlua_st_(IntPtr L)
	{
		try
		{
			string imageAtlasName = I18NManager.GetImageAtlasName(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, imageAtlasName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLangSpriteAtlas_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = I18NManager.IsLangSpriteAtlas(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertAssetPath_xlua_st_(IntPtr L)
	{
		try
		{
			string str = I18NManager.ConvertAssetPath(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterI18NEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<II18NTranslator>(L, 1))
			{
				I18NManager.RegisterI18NEvent((II18NTranslator)objectTranslator.GetObject(L, 1, typeof(II18NTranslator)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EI18NEvent>(L, 1) && objectTranslator.Assignable<IEventDispatcher<EI18NEvent>.Listener>(L, 2))
			{
				objectTranslator.Get(L, 1, out EI18NEvent v);
				IEventDispatcher<EI18NEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EI18NEvent>.Listener>(L, 2);
				I18NManager.RegisterI18NEvent(v, listener);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager.RegisterI18NEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterI18NEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<II18NTranslator>(L, 1))
			{
				I18NManager.UnregisterI18NEvent((II18NTranslator)objectTranslator.GetObject(L, 1, typeof(II18NTranslator)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EI18NEvent>(L, 1) && objectTranslator.Assignable<IEventDispatcher<EI18NEvent>.Listener>(L, 2))
			{
				objectTranslator.Get(L, 1, out EI18NEvent v);
				IEventDispatcher<EI18NEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EI18NEvent>.Listener>(L, 2);
				I18NManager.UnregisterI18NEvent(v, listener);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager.UnregisterI18NEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLuaConfigRefreshAction_xlua_st_(IntPtr L)
	{
		try
		{
			I18NManager.SetLuaConfigRefreshAction(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			I18NManager i18NManager = (I18NManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<I18NManager>.Options>(L, 2))
			{
				Singleton<I18NManager>.Options options = (Singleton<I18NManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<I18NManager>.Options));
				i18NManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				i18NManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.I18NManager.I18NManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Region(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, I18NManager.Region);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, I18NManager.DefaultLanguage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, I18NManager.CurLanguage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurLanguageTag(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, I18NManager.CurLanguageTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SupportedLanguages(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, I18NManager.SupportedLanguages);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SupportMultipleLanguages(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, I18NManager.SupportMultipleLanguages);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurAudioLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, I18NManager.CurAudioLanguage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurAudioLanguageTag(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, I18NManager.CurAudioLanguageTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

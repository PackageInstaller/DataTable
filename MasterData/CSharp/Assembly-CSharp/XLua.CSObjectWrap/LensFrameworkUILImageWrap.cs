using System;
using Azur.Gameplay.UI;
using Lens.Framework.Manager;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.U2D;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILImageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LImage);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 18, 26, 23);
		Utils.RegisterFunc(L, -3, "UpdateMaterialInstance", _m_UpdateMaterialInstance);
		Utils.RegisterFunc(L, -3, "ClearLoadSpriteData", _m_ClearLoadSpriteData);
		Utils.RegisterFunc(L, -3, "SetSprite", _m_SetSprite);
		Utils.RegisterFunc(L, -3, "LoadSprite", _m_LoadSprite);
		Utils.RegisterFunc(L, -3, "SetOutlineBounds", _m_SetOutlineBounds);
		Utils.RegisterFunc(L, -3, "OnSetDesaturate", _m_OnSetDesaturate);
		Utils.RegisterFunc(L, -3, "OnSetCircleClip", _m_OnSetCircleClip);
		Utils.RegisterFunc(L, -3, "OnSetRectClip", _m_OnSetRectClip);
		Utils.RegisterFunc(L, -3, "LoadMaterial", _m_LoadMaterial);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "ShouldCheckRegion", _m_ShouldCheckRegion);
		Utils.RegisterFunc(L, -3, "GetLanguageResource", _m_GetLanguageResource);
		Utils.RegisterFunc(L, -3, "GetResourcePath", _m_GetResourcePath);
		Utils.RegisterFunc(L, -3, "SetResourcePath", _m_SetResourcePath);
		Utils.RegisterFunc(L, -3, "OnLanguageChange", _m_OnLanguageChange);
		Utils.RegisterFunc(L, -3, "UpdateSprite", _m_UpdateSprite);
		Utils.RegisterFunc(L, -3, "RecoverSprite", _m_RecoverSprite);
		Utils.RegisterFunc(L, -3, "SetNativeSize", _m_SetNativeSize);
		Utils.RegisterFunc(L, -2, "spriteName", _g_get_spriteName);
		Utils.RegisterFunc(L, -2, "dynamicAtlasPath", _g_get_dynamicAtlasPath);
		Utils.RegisterFunc(L, -2, "originalImagePath", _g_get_originalImagePath);
		Utils.RegisterFunc(L, -2, "flipVertical", _g_get_flipVertical);
		Utils.RegisterFunc(L, -2, "flipHorizontal", _g_get_flipHorizontal);
		Utils.RegisterFunc(L, -2, "showOutline", _g_get_showOutline);
		Utils.RegisterFunc(L, -2, "autoNativeSize", _g_get_autoNativeSize);
		Utils.RegisterFunc(L, -2, "cullNoneSprite", _g_get_cullNoneSprite);
		Utils.RegisterFunc(L, -2, "desaturate", _g_get_desaturate);
		Utils.RegisterFunc(L, -2, "circleClip", _g_get_circleClip);
		Utils.RegisterFunc(L, -2, "rectClip", _g_get_rectClip);
		Utils.RegisterFunc(L, -2, "circleClipSmoothness", _g_get_circleClipSmoothness);
		Utils.RegisterFunc(L, -2, "circleClipRadius", _g_get_circleClipRadius);
		Utils.RegisterFunc(L, -2, "circleClipSegments", _g_get_circleClipSegments);
		Utils.RegisterFunc(L, -2, "circleClipOffset", _g_get_circleClipOffset);
		Utils.RegisterFunc(L, -2, "circleClipRadiusScaleX", _g_get_circleClipRadiusScaleX);
		Utils.RegisterFunc(L, -2, "circleClipRadiusScaleY", _g_get_circleClipRadiusScaleY);
		Utils.RegisterFunc(L, -2, "useMaterialInstance", _g_get_useMaterialInstance);
		Utils.RegisterFunc(L, -2, "instanceMaterial", _g_get_instanceMaterial);
		Utils.RegisterFunc(L, -2, "properties", _g_get_properties);
		Utils.RegisterFunc(L, -2, "material", _g_get_material);
		Utils.RegisterFunc(L, -2, "mainTexture", _g_get_mainTexture);
		Utils.RegisterFunc(L, -2, "IsLoading", _g_get_IsLoading);
		Utils.RegisterFunc(L, -2, "resourceType", _g_get_resourceType);
		Utils.RegisterFunc(L, -2, "atlasReference", _g_get_atlasReference);
		Utils.RegisterFunc(L, -2, "isAwake", _g_get_isAwake);
		Utils.RegisterFunc(L, -1, "spriteName", _s_set_spriteName);
		Utils.RegisterFunc(L, -1, "dynamicAtlasPath", _s_set_dynamicAtlasPath);
		Utils.RegisterFunc(L, -1, "originalImagePath", _s_set_originalImagePath);
		Utils.RegisterFunc(L, -1, "flipVertical", _s_set_flipVertical);
		Utils.RegisterFunc(L, -1, "flipHorizontal", _s_set_flipHorizontal);
		Utils.RegisterFunc(L, -1, "showOutline", _s_set_showOutline);
		Utils.RegisterFunc(L, -1, "autoNativeSize", _s_set_autoNativeSize);
		Utils.RegisterFunc(L, -1, "cullNoneSprite", _s_set_cullNoneSprite);
		Utils.RegisterFunc(L, -1, "desaturate", _s_set_desaturate);
		Utils.RegisterFunc(L, -1, "circleClip", _s_set_circleClip);
		Utils.RegisterFunc(L, -1, "rectClip", _s_set_rectClip);
		Utils.RegisterFunc(L, -1, "circleClipSmoothness", _s_set_circleClipSmoothness);
		Utils.RegisterFunc(L, -1, "circleClipRadius", _s_set_circleClipRadius);
		Utils.RegisterFunc(L, -1, "circleClipSegments", _s_set_circleClipSegments);
		Utils.RegisterFunc(L, -1, "circleClipOffset", _s_set_circleClipOffset);
		Utils.RegisterFunc(L, -1, "circleClipRadiusScaleX", _s_set_circleClipRadiusScaleX);
		Utils.RegisterFunc(L, -1, "circleClipRadiusScaleY", _s_set_circleClipRadiusScaleY);
		Utils.RegisterFunc(L, -1, "useMaterialInstance", _s_set_useMaterialInstance);
		Utils.RegisterFunc(L, -1, "properties", _s_set_properties);
		Utils.RegisterFunc(L, -1, "material", _s_set_material);
		Utils.RegisterFunc(L, -1, "resourceType", _s_set_resourceType);
		Utils.RegisterFunc(L, -1, "atlasReference", _s_set_atlasReference);
		Utils.RegisterFunc(L, -1, "isAwake", _s_set_isAwake);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "matCnt", _g_get_matCnt);
		Utils.RegisterFunc(L, -1, "matCnt", _s_set_matCnt);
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
				LImage o = new LImage();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LImage constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateMaterialInstance(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateMaterialInstance();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearLoadSpriteData(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearLoadSpriteData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			Sprite sprite = (Sprite)objectTranslator.GetObject(L, 2, typeof(Sprite));
			lImage.SetSprite(sprite);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ELImageLoadType>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				string path = Lua.lua_tostring(L, 2);
				bool isAtlas = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out ELImageLoadType val);
				Action callback = objectTranslator.GetDelegate<Action>(L, 5);
				lImage.LoadSprite(path, isAtlas, val, callback);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ELImageLoadType>(L, 4))
			{
				string path2 = Lua.lua_tostring(L, 2);
				bool isAtlas2 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out ELImageLoadType val2);
				lImage.LoadSprite(path2, isAtlas2, val2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string path3 = Lua.lua_tostring(L, 2);
				bool isAtlas3 = LuaRef.lua_toboolean(L, 3);
				lImage.LoadSprite(path3, isAtlas3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path4 = Lua.lua_tostring(L, 2);
				lImage.LoadSprite(path4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LImage.LoadSprite!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOutlineBounds(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetOutlineBounds();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetDesaturate(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetDesaturate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetCircleClip(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetCircleClip();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetRectClip(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetRectClip();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadMaterial(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			lImage.LoadMaterial(path);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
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
			bool value = ((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldCheckRegion();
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
			object languageResource = ((LImage)objectTranslator.FastGetCSObj(L, 1)).GetLanguageResource();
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
			string resourcePath = ((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetResourcePath();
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string resourcePath = Lua.lua_tostring(L, 2);
			lImage.SetResourcePath(resourcePath);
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
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out I18NConst.ELanguage v);
			lImage.OnLanguageChange(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateSprite(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string language = Lua.lua_tostring(L, 2);
				lImage.UpdateSprite(language);
				return 0;
			}
			if (num == 1)
			{
				lImage.UpdateSprite();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LImage.UpdateSprite!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecoverSprite(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecoverSprite();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNativeSize(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetNativeSize();
			return 0;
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lImage.spriteName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dynamicAtlasPath(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lImage.dynamicAtlasPath);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lImage.originalImagePath);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.flipVertical);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.flipHorizontal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showOutline(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.showOutline);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.autoNativeSize);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.cullNoneSprite);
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
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.desaturate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClip(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.circleClip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rectClip(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.rectClip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipSmoothness(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lImage.circleClipSmoothness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipRadius(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lImage.circleClipRadius);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipSegments(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lImage.circleClipSegments);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, lImage.circleClipOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipRadiusScaleX(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lImage.circleClipRadiusScaleX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_circleClipRadiusScaleY(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lImage.circleClipRadiusScaleY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useMaterialInstance(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.useMaterialInstance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instanceMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.instanceMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_properties(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.properties);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.material);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.mainTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsLoading(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.IsLoading);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_resourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.resourceType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_atlasReference(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lImage.atlasReference);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAwake(IntPtr L)
	{
		try
		{
			LImage lImage = (LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lImage.isAwake);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_matCnt(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, LImage.matCnt);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).spriteName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dynamicAtlasPath(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dynamicAtlasPath = Lua.lua_tostring(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).originalImagePath = Lua.lua_tostring(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipVertical = LuaRef.lua_toboolean(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipHorizontal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_showOutline(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).showOutline = LuaRef.lua_toboolean(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoNativeSize = LuaRef.lua_toboolean(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cullNoneSprite = LuaRef.lua_toboolean(L, 2);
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
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).desaturate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClip(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClip = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rectClip(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rectClip = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipSmoothness(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClipSmoothness = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipRadius(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClipRadius = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipSegments(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClipSegments = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			lImage.circleClipOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipRadiusScaleX(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClipRadiusScaleX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_circleClipRadiusScaleY(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).circleClipRadiusScaleY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useMaterialInstance(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useMaterialInstance = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_properties(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LImage)objectTranslator.FastGetCSObj(L, 1)).properties = (InstanceProperties)objectTranslator.GetObject(L, 2, typeof(InstanceProperties));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LImage)objectTranslator.FastGetCSObj(L, 1)).material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_resourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LImage lImage = (LImage)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETextureReadType v);
			lImage.resourceType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_atlasReference(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LImage)objectTranslator.FastGetCSObj(L, 1)).atlasReference = (SpriteAtlas)objectTranslator.GetObject(L, 2, typeof(SpriteAtlas));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAwake(IntPtr L)
	{
		try
		{
			((LImage)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isAwake = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_matCnt(IntPtr L)
	{
		try
		{
			LImage.matCnt = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

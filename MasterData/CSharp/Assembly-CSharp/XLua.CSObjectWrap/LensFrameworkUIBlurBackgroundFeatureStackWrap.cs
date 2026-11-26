using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIBlurBackgroundFeatureStackWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BlurBackgroundFeatureStack);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 1, 1);
		Utils.RegisterFunc(L, -2, "feature", _g_get_feature);
		Utils.RegisterFunc(L, -1, "feature", _s_set_feature);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 18, 1, 1);
		Utils.RegisterFunc(L, -4, "ClearRenderTexturByInstanceId", _m_ClearRenderTexturByInstanceId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRenderTexture", _m_GetRenderTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsRenderTextureExists", _m_IsRenderTextureExists_xlua_st_);
		Utils.RegisterFunc(L, -4, "UseDefaultRadius", _m_UseDefaultRadius_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTop", _m_GetTop_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTop", _m_SetTop_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckRefreshStaticBlurState", _m_CheckRefreshStaticBlurState_xlua_st_);
		Utils.RegisterFunc(L, -4, "Remove", _m_Remove_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateStaticBlur", _m_UpdateStaticBlur_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshBlurSource", _m_RefreshBlurSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveBlur", _m_RemoveBlur_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBlurSource", _m_GetBlurSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBlurRadius", _m_GetBlurRadius_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBlurRadius", _m_SetBlurRadius_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "LayerName_UI", "UI");
		Utils.RegisterObject(L, translator, -4, "LayerName_UITop", "UI_TopLayer");
		Utils.RegisterObject(L, translator, -4, "InstanceObjectName", "[BlurBackgroundFeatureStack]");
		Utils.RegisterFunc(L, -2, "radius", _g_get_radius);
		Utils.RegisterFunc(L, -1, "radius", _s_set_radius);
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
				BlurBackgroundFeatureStack o = new BlurBackgroundFeatureStack();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BlurBackgroundFeatureStack constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearRenderTexturByInstanceId_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<RenderTexture>(L, 2))
			{
				int instanceId = LuaRef.xlua_tointeger(L, 1);
				RenderTexture rt = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
				RenderTexture renderTexture = BlurBackgroundFeatureStack.GetRenderTexture(instanceId, rt);
				objectTranslator.Push(L, renderTexture);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				RenderTexture renderTexture2 = BlurBackgroundFeatureStack.GetRenderTexture(LuaRef.xlua_tointeger(L, 1));
				objectTranslator.Push(L, renderTexture2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BlurBackgroundFeatureStack.GetRenderTexture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRenderTextureExists_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BlurBackgroundFeatureStack.IsRenderTextureExists(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UseDefaultRadius_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.UseDefaultRadius();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTop_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlurBackground top = BlurBackgroundFeatureStack.GetTop();
			objectTranslator.Push(L, top);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTop_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.SetTop((LBlurBackground)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LBlurBackground)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRefreshStaticBlurState_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.CheckRefreshStaticBlurState((LBlurBackground)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LBlurBackground)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<LBlurBackground>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LBlurBackground comp = (LBlurBackground)objectTranslator.GetObject(L, 1, typeof(LBlurBackground));
				bool resetLayer = LuaRef.lua_toboolean(L, 2);
				BlurBackgroundFeatureStack.Remove(comp, resetLayer);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LBlurBackground>(L, 1))
			{
				BlurBackgroundFeatureStack.Remove((LBlurBackground)objectTranslator.GetObject(L, 1, typeof(LBlurBackground)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BlurBackgroundFeatureStack.Remove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStaticBlur_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<LBlurBackground>(L, 1))
			{
				BlurBackgroundFeatureStack.UpdateStaticBlur((LBlurBackground)objectTranslator.GetObject(L, 1, typeof(LBlurBackground)));
				return 0;
			}
			if (num == 0)
			{
				BlurBackgroundFeatureStack.UpdateStaticBlur();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BlurBackgroundFeatureStack.UpdateStaticBlur!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshBlurSource_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.RefreshBlurSource((RenderTexture)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RenderTexture)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBlur_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.RemoveBlur();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlurSource_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RenderTexture blurSource = BlurBackgroundFeatureStack.GetBlurSource();
			objectTranslator.Push(L, blurSource);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlurRadius_xlua_st_(IntPtr L)
	{
		try
		{
			float blurRadius = BlurBackgroundFeatureStack.GetBlurRadius();
			LuaRef.lua_pushnumber(L, blurRadius);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBlurRadius_xlua_st_(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.SetBlurRadius((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_radius(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, BlurBackgroundFeatureStack.radius);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_feature(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BlurBackgroundFeatureStack blurBackgroundFeatureStack = (BlurBackgroundFeatureStack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blurBackgroundFeatureStack.feature);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_radius(IntPtr L)
	{
		try
		{
			BlurBackgroundFeatureStack.radius = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_feature(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BlurBackgroundFeatureStack)objectTranslator.FastGetCSObj(L, 1)).feature = (BlurBackgroundFeatureSetting)objectTranslator.GetObject(L, 2, typeof(BlurBackgroundFeatureSetting));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

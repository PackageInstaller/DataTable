using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILSliderBarAnimWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LSliderBarAnim);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 12, 12);
		Utils.RegisterFunc(L, -3, "InitHp", _m_InitHp);
		Utils.RegisterFunc(L, -3, "SetHp", _m_SetHp);
		Utils.RegisterFunc(L, -2, "useMaterialMode", _g_get_useMaterialMode);
		Utils.RegisterFunc(L, -2, "layerFront", _g_get_layerFront);
		Utils.RegisterFunc(L, -2, "layerBehind", _g_get_layerBehind);
		Utils.RegisterFunc(L, -2, "imageFront", _g_get_imageFront);
		Utils.RegisterFunc(L, -2, "imageBehind", _g_get_imageBehind);
		Utils.RegisterFunc(L, -2, "animLength", _g_get_animLength);
		Utils.RegisterFunc(L, -2, "overrideColor", _g_get_overrideColor);
		Utils.RegisterFunc(L, -2, "IncreaseColor", _g_get_IncreaseColor);
		Utils.RegisterFunc(L, -2, "DecreaseColor", _g_get_DecreaseColor);
		Utils.RegisterFunc(L, -2, "HurtAnim", _g_get_HurtAnim);
		Utils.RegisterFunc(L, -2, "HurtAnimResetName", _g_get_HurtAnimResetName);
		Utils.RegisterFunc(L, -2, "fxTF", _g_get_fxTF);
		Utils.RegisterFunc(L, -1, "useMaterialMode", _s_set_useMaterialMode);
		Utils.RegisterFunc(L, -1, "layerFront", _s_set_layerFront);
		Utils.RegisterFunc(L, -1, "layerBehind", _s_set_layerBehind);
		Utils.RegisterFunc(L, -1, "imageFront", _s_set_imageFront);
		Utils.RegisterFunc(L, -1, "imageBehind", _s_set_imageBehind);
		Utils.RegisterFunc(L, -1, "animLength", _s_set_animLength);
		Utils.RegisterFunc(L, -1, "overrideColor", _s_set_overrideColor);
		Utils.RegisterFunc(L, -1, "IncreaseColor", _s_set_IncreaseColor);
		Utils.RegisterFunc(L, -1, "DecreaseColor", _s_set_DecreaseColor);
		Utils.RegisterFunc(L, -1, "HurtAnim", _s_set_HurtAnim);
		Utils.RegisterFunc(L, -1, "HurtAnimResetName", _s_set_HurtAnimResetName);
		Utils.RegisterFunc(L, -1, "fxTF", _s_set_fxTF);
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
				LSliderBarAnim o = new LSliderBarAnim();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LSliderBarAnim constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitHp(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float hp = (float)LuaRef.lua_tonumber(L, 2);
			lSliderBarAnim.InitHp(hp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHp(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float hp = (float)LuaRef.lua_tonumber(L, 2);
			lSliderBarAnim.SetHp(hp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useMaterialMode(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lSliderBarAnim.useMaterialMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_layerFront(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.layerFront);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_layerBehind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.layerBehind);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_imageFront(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.imageFront);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_imageBehind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.imageBehind);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animLength(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lSliderBarAnim.animLength);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_overrideColor(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lSliderBarAnim.overrideColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IncreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lSliderBarAnim.IncreaseColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DecreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lSliderBarAnim.DecreaseColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HurtAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.HurtAnim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HurtAnimResetName(IntPtr L)
	{
		try
		{
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lSliderBarAnim.HurtAnimResetName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fxTF(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lSliderBarAnim.fxTF);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useMaterialMode(IntPtr L)
	{
		try
		{
			((LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useMaterialMode = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_layerFront(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).layerFront = (LSlider)objectTranslator.GetObject(L, 2, typeof(LSlider));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_layerBehind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).layerBehind = (LSlider)objectTranslator.GetObject(L, 2, typeof(LSlider));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_imageFront(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).imageFront = (Image)objectTranslator.GetObject(L, 2, typeof(Image));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_imageBehind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).imageBehind = (Image)objectTranslator.GetObject(L, 2, typeof(Image));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animLength(IntPtr L)
	{
		try
		{
			((LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animLength = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_overrideColor(IntPtr L)
	{
		try
		{
			((LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overrideColor = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IncreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lSliderBarAnim.IncreaseColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DecreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LSliderBarAnim lSliderBarAnim = (LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lSliderBarAnim.DecreaseColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HurtAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).HurtAnim = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HurtAnimResetName(IntPtr L)
	{
		try
		{
			((LSliderBarAnim)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HurtAnimResetName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fxTF(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LSliderBarAnim)objectTranslator.FastGetCSObj(L, 1)).fxTF = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

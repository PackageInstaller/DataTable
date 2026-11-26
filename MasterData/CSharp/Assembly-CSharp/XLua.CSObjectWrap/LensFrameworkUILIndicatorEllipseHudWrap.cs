using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILIndicatorEllipseHudWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LIndicatorEllipseHud);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 6, 6);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -2, "autoAddShaderChannel", _g_get_autoAddShaderChannel);
		Utils.RegisterFunc(L, -2, "indicatorInfos", _g_get_indicatorInfos);
		Utils.RegisterFunc(L, -2, "scale", _g_get_scale);
		Utils.RegisterFunc(L, -2, "attackColor", _g_get_attackColor);
		Utils.RegisterFunc(L, -2, "attackPrepareColor", _g_get_attackPrepareColor);
		Utils.RegisterFunc(L, -2, "normalColor", _g_get_normalColor);
		Utils.RegisterFunc(L, -1, "autoAddShaderChannel", _s_set_autoAddShaderChannel);
		Utils.RegisterFunc(L, -1, "indicatorInfos", _s_set_indicatorInfos);
		Utils.RegisterFunc(L, -1, "scale", _s_set_scale);
		Utils.RegisterFunc(L, -1, "attackColor", _s_set_attackColor);
		Utils.RegisterFunc(L, -1, "attackPrepareColor", _s_set_attackPrepareColor);
		Utils.RegisterFunc(L, -1, "normalColor", _s_set_normalColor);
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
				LIndicatorEllipseHud o = new LIndicatorEllipseHud();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LIndicatorEllipseHud constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			LIndicatorEllipseHudInfo indicatorInfo = (LIndicatorEllipseHudInfo)objectTranslator.GetObject(L, 2, typeof(LIndicatorEllipseHudInfo));
			lIndicatorEllipseHud.Add(indicatorInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoAddShaderChannel(IntPtr L)
	{
		try
		{
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lIndicatorEllipseHud.autoAddShaderChannel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_indicatorInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lIndicatorEllipseHud.indicatorInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scale(IntPtr L)
	{
		try
		{
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lIndicatorEllipseHud.scale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lIndicatorEllipseHud.attackColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackPrepareColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lIndicatorEllipseHud.attackPrepareColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lIndicatorEllipseHud.normalColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoAddShaderChannel(IntPtr L)
	{
		try
		{
			((LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoAddShaderChannel = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_indicatorInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1)).indicatorInfos = (List<LIndicatorEllipseHudInfo>)objectTranslator.GetObject(L, 2, typeof(List<LIndicatorEllipseHudInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scale(IntPtr L)
	{
		try
		{
			((LIndicatorEllipseHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attackColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lIndicatorEllipseHud.attackColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attackPrepareColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lIndicatorEllipseHud.attackPrepareColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_normalColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LIndicatorEllipseHud lIndicatorEllipseHud = (LIndicatorEllipseHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lIndicatorEllipseHud.normalColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

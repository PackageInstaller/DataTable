using System;
using System.Collections.Generic;
using MagicaCloth2;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurWeatherWindWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WeatherWind);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 14, 3, 2);
		Utils.RegisterFunc(L, -3, "Start", _m_Start);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "UpdateOutput", _m_UpdateOutput);
		Utils.RegisterFunc(L, -3, "UpdateVolume", _m_UpdateVolume);
		Utils.RegisterFunc(L, -3, "AddTheme", _m_AddTheme);
		Utils.RegisterFunc(L, -3, "RemoveTheme", _m_RemoveTheme);
		Utils.RegisterFunc(L, -3, "TryGetTheme", _m_TryGetTheme);
		Utils.RegisterFunc(L, -3, "SetPower", _m_SetPower);
		Utils.RegisterFunc(L, -3, "GetPower", _m_GetPower);
		Utils.RegisterFunc(L, -3, "SetDirection", _m_SetDirection);
		Utils.RegisterFunc(L, -3, "GetDirection", _m_GetDirection);
		Utils.RegisterFunc(L, -3, "SetMagicaWindZone", _m_SetMagicaWindZone);
		Utils.RegisterFunc(L, -3, "OnCalibration", _m_OnCalibration);
		Utils.RegisterFunc(L, -3, "calibration", _e_calibration);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "m_setting", _g_get_m_setting);
		Utils.RegisterFunc(L, -2, "m_themes", _g_get_m_themes);
		Utils.RegisterFunc(L, -1, "m_setting", _s_set_m_setting);
		Utils.RegisterFunc(L, -1, "m_themes", _s_set_m_themes);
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
				WeatherWind o = new WeatherWind();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.WeatherWind constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start(IntPtr L)
	{
		try
		{
			((WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Start();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateOutput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			WeatherTimes time = (WeatherTimes)objectTranslator.GetObject(L, 2, typeof(WeatherTimes));
			weatherWind.UpdateOutput(time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateVolume(IntPtr L)
	{
		try
		{
			((WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateVolume();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTheme(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			string title = Lua.lua_tostring(L, 2);
			FunctionTheme o = weatherWind.AddTheme(title);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTheme(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			FunctionTheme theme = (FunctionTheme)objectTranslator.GetObject(L, 2, typeof(FunctionTheme));
			weatherWind.RemoveTheme(theme);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetTheme(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			int i = LuaRef.xlua_tointeger(L, 2);
			int value = weatherWind.TryGetTheme(i, out var theme);
			LuaRef.xlua_pushinteger(L, value);
			objectTranslator.Push(L, theme);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPower(IntPtr L)
	{
		try
		{
			WeatherWind weatherWind = (WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float power = (float)LuaRef.lua_tonumber(L, 2);
			weatherWind.SetPower(power);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPower(IntPtr L)
	{
		try
		{
			WeatherWind weatherWind = (WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float val = (float)LuaRef.lua_tonumber(L, 2);
			float power = weatherWind.GetPower(val);
			LuaRef.lua_pushnumber(L, power);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			weatherWind.SetDirection(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 direction = ((WeatherWind)objectTranslator.FastGetCSObj(L, 1)).GetDirection();
			objectTranslator.PushUnityEngineVector3(L, direction);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMagicaWindZone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			MagicaWindZone magicaWindZone = (MagicaWindZone)objectTranslator.GetObject(L, 2, typeof(MagicaWindZone));
			weatherWind.SetMagicaWindZone(magicaWindZone);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCalibration(IntPtr L)
	{
		try
		{
			((WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCalibration();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Priority(IntPtr L)
	{
		try
		{
			WeatherWind weatherWind = (WeatherWind)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, weatherWind.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_setting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherWind.m_setting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_themes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherWind.m_themes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_setting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherWind)objectTranslator.FastGetCSObj(L, 1)).m_setting = (WindSetting)objectTranslator.GetObject(L, 2, typeof(WindSetting));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_themes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherWind)objectTranslator.FastGetCSObj(L, 1)).m_themes = (List<WindTheme>)objectTranslator.GetObject(L, 2, typeof(List<WindTheme>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_calibration(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			WeatherWind weatherWind = (WeatherWind)objectTranslator.FastGetCSObj(L, 1);
			WeatherWind.CallbackFunction callbackFunction = objectTranslator.GetDelegate<WeatherWind.CallbackFunction>(L, 3);
			if (callbackFunction == null)
			{
				return Lua.luaL_error(L, "#3 need UnityEngine.Rendering.Azur.WeatherWind.CallbackFunction!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					weatherWind.calibration += callbackFunction;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					weatherWind.calibration -= callbackFunction;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.WeatherWind.calibration!");
		return 0;
	}
}

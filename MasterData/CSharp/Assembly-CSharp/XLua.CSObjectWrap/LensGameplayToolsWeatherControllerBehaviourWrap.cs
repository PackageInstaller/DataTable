using System;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsWeatherControllerBehaviourWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WeatherControllerBehaviour);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 16, 16);
		Utils.RegisterFunc(L, -3, "OnBehaviourPlay", _m_OnBehaviourPlay);
		Utils.RegisterFunc(L, -3, "OnBehaviourPause", _m_OnBehaviourPause);
		Utils.RegisterFunc(L, -3, "ProcessFrame", _m_ProcessFrame);
		Utils.RegisterFunc(L, -2, "group", _g_get_group);
		Utils.RegisterFunc(L, -2, "time", _g_get_time);
		Utils.RegisterFunc(L, -2, "sun_angle", _g_get_sun_angle);
		Utils.RegisterFunc(L, -2, "sun_verticalOffset", _g_get_sun_verticalOffset);
		Utils.RegisterFunc(L, -2, "moon_angle", _g_get_moon_angle);
		Utils.RegisterFunc(L, -2, "moon_verticalOffset", _g_get_moon_verticalOffset);
		Utils.RegisterFunc(L, -2, "useIndieLightRotation", _g_get_useIndieLightRotation);
		Utils.RegisterFunc(L, -2, "indieLightRotation", _g_get_indieLightRotation);
		Utils.RegisterFunc(L, -2, "enable_advanced_param", _g_get_enable_advanced_param);
		Utils.RegisterFunc(L, -2, "sun_diskScale", _g_get_sun_diskScale);
		Utils.RegisterFunc(L, -2, "sun_diskIntensity", _g_get_sun_diskIntensity);
		Utils.RegisterFunc(L, -2, "sun_diskColor", _g_get_sun_diskColor);
		Utils.RegisterFunc(L, -2, "moon_radius", _g_get_moon_radius);
		Utils.RegisterFunc(L, -2, "sun2moon_lightColor", _g_get_sun2moon_lightColor);
		Utils.RegisterFunc(L, -2, "sun2moon_lightIntensity", _g_get_sun2moon_lightIntensity);
		Utils.RegisterFunc(L, -2, "sun2moon_shadowIntensity", _g_get_sun2moon_shadowIntensity);
		Utils.RegisterFunc(L, -1, "group", _s_set_group);
		Utils.RegisterFunc(L, -1, "time", _s_set_time);
		Utils.RegisterFunc(L, -1, "sun_angle", _s_set_sun_angle);
		Utils.RegisterFunc(L, -1, "sun_verticalOffset", _s_set_sun_verticalOffset);
		Utils.RegisterFunc(L, -1, "moon_angle", _s_set_moon_angle);
		Utils.RegisterFunc(L, -1, "moon_verticalOffset", _s_set_moon_verticalOffset);
		Utils.RegisterFunc(L, -1, "useIndieLightRotation", _s_set_useIndieLightRotation);
		Utils.RegisterFunc(L, -1, "indieLightRotation", _s_set_indieLightRotation);
		Utils.RegisterFunc(L, -1, "enable_advanced_param", _s_set_enable_advanced_param);
		Utils.RegisterFunc(L, -1, "sun_diskScale", _s_set_sun_diskScale);
		Utils.RegisterFunc(L, -1, "sun_diskIntensity", _s_set_sun_diskIntensity);
		Utils.RegisterFunc(L, -1, "sun_diskColor", _s_set_sun_diskColor);
		Utils.RegisterFunc(L, -1, "moon_radius", _s_set_moon_radius);
		Utils.RegisterFunc(L, -1, "sun2moon_lightColor", _s_set_sun2moon_lightColor);
		Utils.RegisterFunc(L, -1, "sun2moon_lightIntensity", _s_set_sun2moon_lightIntensity);
		Utils.RegisterFunc(L, -1, "sun2moon_shadowIntensity", _s_set_sun2moon_shadowIntensity);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "ChangeTimeCallBack", _g_get_ChangeTimeCallBack);
		Utils.RegisterFunc(L, -1, "ChangeTimeCallBack", _s_set_ChangeTimeCallBack);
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
				WeatherControllerBehaviour o = new WeatherControllerBehaviour();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.WeatherControllerBehaviour constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBehaviourPlay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Playable v);
			objectTranslator.Get(L, 3, out FrameData v2);
			weatherControllerBehaviour.OnBehaviourPlay(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBehaviourPause(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Playable v);
			objectTranslator.Get(L, 3, out FrameData v2);
			weatherControllerBehaviour.OnBehaviourPause(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ProcessFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Playable v);
			objectTranslator.Get(L, 3, out FrameData v2);
			object playerData = objectTranslator.GetObject(L, 4, typeof(object));
			weatherControllerBehaviour.ProcessFrame(v, v2, playerData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_group(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.group);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_time(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.time);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun_angle(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.sun_angle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun_verticalOffset(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.sun_verticalOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moon_angle(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.moon_angle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moon_verticalOffset(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.moon_verticalOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useIndieLightRotation(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, weatherControllerBehaviour.useIndieLightRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_indieLightRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, weatherControllerBehaviour.indieLightRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enable_advanced_param(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, weatherControllerBehaviour.enable_advanced_param);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun_diskScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun_diskScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun_diskIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun_diskIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun_diskColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun_diskColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moon_radius(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, weatherControllerBehaviour.moon_radius);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun2moon_lightColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun2moon_lightColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun2moon_lightIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun2moon_lightIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sun2moon_shadowIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, weatherControllerBehaviour.sun2moon_shadowIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ChangeTimeCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, WeatherControllerBehaviour.ChangeTimeCallBack);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_group(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			weatherControllerBehaviour.group = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_time(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).time = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun_angle(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sun_angle = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun_verticalOffset(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sun_verticalOffset = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moon_angle(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moon_angle = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moon_verticalOffset(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moon_verticalOffset = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useIndieLightRotation(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useIndieLightRotation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_indieLightRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherControllerBehaviour weatherControllerBehaviour = (WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			weatherControllerBehaviour.indieLightRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enable_advanced_param(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enable_advanced_param = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun_diskScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun_diskScale = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun_diskIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun_diskIntensity = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun_diskColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun_diskColor = (Gradient)objectTranslator.GetObject(L, 2, typeof(Gradient));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moon_radius(IntPtr L)
	{
		try
		{
			((WeatherControllerBehaviour)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moon_radius = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun2moon_lightColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun2moon_lightColor = (Gradient)objectTranslator.GetObject(L, 2, typeof(Gradient));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun2moon_lightIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun2moon_lightIntensity = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sun2moon_shadowIntensity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WeatherControllerBehaviour)objectTranslator.FastGetCSObj(L, 1)).sun2moon_shadowIntensity = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ChangeTimeCallBack(IntPtr L)
	{
		try
		{
			WeatherControllerBehaviour.ChangeTimeCallBack = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<float>>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

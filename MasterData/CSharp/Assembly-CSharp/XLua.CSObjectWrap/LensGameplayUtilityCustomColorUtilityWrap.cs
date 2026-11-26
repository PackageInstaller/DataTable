using System;
using System.Collections.Generic;
using Lens.Gameplay.Utility;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityCustomColorUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CustomColorUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "TryParseHDRHtmlString", _m_TryParseHDRHtmlString_xlua_st_);
		Utils.RegisterFunc(L, -4, "ColorTransitionMinMaxGradient", _m_ColorTransitionMinMaxGradient_xlua_st_);
		Utils.RegisterFunc(L, -4, "GenerateGradientLinear", _m_GenerateGradientLinear_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Utility.CustomColorUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryParseHDRHtmlString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string htmlString = Lua.lua_tostring(L, 1);
			float intensity = (float)LuaRef.lua_tonumber(L, 2);
			bool value = CustomColorUtility.TryParseHDRHtmlString(htmlString, intensity, out var color);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineColor(L, color);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ColorTransitionMinMaxGradient_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Color val);
			ParticleSystem.MinMaxGradient minMaxGradient = CustomColorUtility.ColorTransitionMinMaxGradient(val);
			objectTranslator.Push(L, minMaxGradient);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateGradientLinear_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<List<Tuple<string, float, float>>>(L, 1))
			{
				Gradient o = CustomColorUtility.GenerateGradientLinear((List<Tuple<string, float, float>>)objectTranslator.GetObject(L, 1, typeof(List<Tuple<string, float, float>>)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<Color>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out Color val);
				float alpha = (float)LuaRef.lua_tonumber(L, 2);
				float time = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Color val2);
				float alpha2 = (float)LuaRef.lua_tonumber(L, 5);
				float time2 = (float)LuaRef.lua_tonumber(L, 6);
				Gradient o2 = CustomColorUtility.GenerateGradientLinear(val, alpha, time, val2, alpha2, time2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 9 && objectTranslator.Assignable<Color>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<Color>(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 9))
			{
				objectTranslator.Get(L, 1, out Color val3);
				float alpha3 = (float)LuaRef.lua_tonumber(L, 2);
				float time3 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Color val4);
				float alpha4 = (float)LuaRef.lua_tonumber(L, 5);
				float time4 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out Color val5);
				float alpha5 = (float)LuaRef.lua_tonumber(L, 8);
				float time5 = (float)LuaRef.lua_tonumber(L, 9);
				Gradient o3 = CustomColorUtility.GenerateGradientLinear(val3, alpha3, time3, val4, alpha4, time4, val5, alpha5, time5);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 12 && objectTranslator.Assignable<Color>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<Color>(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Color>(L, 10) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12))
			{
				objectTranslator.Get(L, 1, out Color val6);
				float alpha6 = (float)LuaRef.lua_tonumber(L, 2);
				float time6 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Color val7);
				float alpha7 = (float)LuaRef.lua_tonumber(L, 5);
				float time7 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out Color val8);
				float alpha8 = (float)LuaRef.lua_tonumber(L, 8);
				float time8 = (float)LuaRef.lua_tonumber(L, 9);
				objectTranslator.Get(L, 10, out Color val9);
				float alpha9 = (float)LuaRef.lua_tonumber(L, 11);
				float time9 = (float)LuaRef.lua_tonumber(L, 12);
				Gradient o4 = CustomColorUtility.GenerateGradientLinear(val6, alpha6, time6, val7, alpha7, time7, val8, alpha8, time8, val9, alpha9, time9);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 15 && objectTranslator.Assignable<Color>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<Color>(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Color>(L, 10) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12) && objectTranslator.Assignable<Color>(L, 13) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 14) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 15))
			{
				objectTranslator.Get(L, 1, out Color val10);
				float alpha10 = (float)LuaRef.lua_tonumber(L, 2);
				float time10 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Color val11);
				float alpha11 = (float)LuaRef.lua_tonumber(L, 5);
				float time11 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out Color val12);
				float alpha12 = (float)LuaRef.lua_tonumber(L, 8);
				float time12 = (float)LuaRef.lua_tonumber(L, 9);
				objectTranslator.Get(L, 10, out Color val13);
				float alpha13 = (float)LuaRef.lua_tonumber(L, 11);
				float time13 = (float)LuaRef.lua_tonumber(L, 12);
				objectTranslator.Get(L, 13, out Color val14);
				float alpha14 = (float)LuaRef.lua_tonumber(L, 14);
				float time14 = (float)LuaRef.lua_tonumber(L, 15);
				Gradient o5 = CustomColorUtility.GenerateGradientLinear(val10, alpha10, time10, val11, alpha11, time11, val12, alpha12, time12, val13, alpha13, time13, val14, alpha14, time14);
				objectTranslator.Push(L, o5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.CustomColorUtility.GenerateGradientLinear!");
	}
}

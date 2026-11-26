using System;
using UnityEngine;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineTimelineClipWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineClip);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 35, 15);
		Utils.RegisterFunc(L, -3, "GetParentTrack", _m_GetParentTrack);
		Utils.RegisterFunc(L, -3, "EvaluateMixOut", _m_EvaluateMixOut);
		Utils.RegisterFunc(L, -3, "EvaluateMixIn", _m_EvaluateMixIn);
		Utils.RegisterFunc(L, -3, "ToLocalTime", _m_ToLocalTime);
		Utils.RegisterFunc(L, -3, "ToLocalTimeUnbound", _m_ToLocalTimeUnbound);
		Utils.RegisterFunc(L, -3, "IsExtrapolatedTime", _m_IsExtrapolatedTime);
		Utils.RegisterFunc(L, -3, "IsPreExtrapolatedTime", _m_IsPreExtrapolatedTime);
		Utils.RegisterFunc(L, -3, "IsPostExtrapolatedTime", _m_IsPostExtrapolatedTime);
		Utils.RegisterFunc(L, -3, "CreateCurves", _m_CreateCurves);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "ConformEaseValues", _m_ConformEaseValues);
		Utils.RegisterFunc(L, -2, "hasPreExtrapolation", _g_get_hasPreExtrapolation);
		Utils.RegisterFunc(L, -2, "hasPostExtrapolation", _g_get_hasPostExtrapolation);
		Utils.RegisterFunc(L, -2, "timeScale", _g_get_timeScale);
		Utils.RegisterFunc(L, -2, "start", _g_get_start);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "end", _g_get_end);
		Utils.RegisterFunc(L, -2, "clipIn", _g_get_clipIn);
		Utils.RegisterFunc(L, -2, "displayName", _g_get_displayName);
		Utils.RegisterFunc(L, -2, "clipAssetDuration", _g_get_clipAssetDuration);
		Utils.RegisterFunc(L, -2, "curves", _g_get_curves);
		Utils.RegisterFunc(L, -2, "hasCurves", _g_get_hasCurves);
		Utils.RegisterFunc(L, -2, "asset", _g_get_asset);
		Utils.RegisterFunc(L, -2, "easeInDuration", _g_get_easeInDuration);
		Utils.RegisterFunc(L, -2, "easeOutDuration", _g_get_easeOutDuration);
		Utils.RegisterFunc(L, -2, "easeOutTime", _g_get_easeOutTime);
		Utils.RegisterFunc(L, -2, "blendInDuration", _g_get_blendInDuration);
		Utils.RegisterFunc(L, -2, "blendOutDuration", _g_get_blendOutDuration);
		Utils.RegisterFunc(L, -2, "blendInCurveMode", _g_get_blendInCurveMode);
		Utils.RegisterFunc(L, -2, "blendOutCurveMode", _g_get_blendOutCurveMode);
		Utils.RegisterFunc(L, -2, "hasBlendIn", _g_get_hasBlendIn);
		Utils.RegisterFunc(L, -2, "hasBlendOut", _g_get_hasBlendOut);
		Utils.RegisterFunc(L, -2, "mixInCurve", _g_get_mixInCurve);
		Utils.RegisterFunc(L, -2, "mixInPercentage", _g_get_mixInPercentage);
		Utils.RegisterFunc(L, -2, "mixInDuration", _g_get_mixInDuration);
		Utils.RegisterFunc(L, -2, "mixOutCurve", _g_get_mixOutCurve);
		Utils.RegisterFunc(L, -2, "mixOutTime", _g_get_mixOutTime);
		Utils.RegisterFunc(L, -2, "mixOutDuration", _g_get_mixOutDuration);
		Utils.RegisterFunc(L, -2, "mixOutPercentage", _g_get_mixOutPercentage);
		Utils.RegisterFunc(L, -2, "recordable", _g_get_recordable);
		Utils.RegisterFunc(L, -2, "clipCaps", _g_get_clipCaps);
		Utils.RegisterFunc(L, -2, "animationClip", _g_get_animationClip);
		Utils.RegisterFunc(L, -2, "postExtrapolationMode", _g_get_postExtrapolationMode);
		Utils.RegisterFunc(L, -2, "preExtrapolationMode", _g_get_preExtrapolationMode);
		Utils.RegisterFunc(L, -2, "extrapolatedStart", _g_get_extrapolatedStart);
		Utils.RegisterFunc(L, -2, "extrapolatedDuration", _g_get_extrapolatedDuration);
		Utils.RegisterFunc(L, -1, "timeScale", _s_set_timeScale);
		Utils.RegisterFunc(L, -1, "start", _s_set_start);
		Utils.RegisterFunc(L, -1, "duration", _s_set_duration);
		Utils.RegisterFunc(L, -1, "end", _s_set_end);
		Utils.RegisterFunc(L, -1, "clipIn", _s_set_clipIn);
		Utils.RegisterFunc(L, -1, "displayName", _s_set_displayName);
		Utils.RegisterFunc(L, -1, "asset", _s_set_asset);
		Utils.RegisterFunc(L, -1, "easeInDuration", _s_set_easeInDuration);
		Utils.RegisterFunc(L, -1, "easeOutDuration", _s_set_easeOutDuration);
		Utils.RegisterFunc(L, -1, "blendInDuration", _s_set_blendInDuration);
		Utils.RegisterFunc(L, -1, "blendOutDuration", _s_set_blendOutDuration);
		Utils.RegisterFunc(L, -1, "blendInCurveMode", _s_set_blendInCurveMode);
		Utils.RegisterFunc(L, -1, "blendOutCurveMode", _s_set_blendOutCurveMode);
		Utils.RegisterFunc(L, -1, "mixInCurve", _s_set_mixInCurve);
		Utils.RegisterFunc(L, -1, "mixOutCurve", _s_set_mixOutCurve);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "kDefaultClipCaps", TimelineClip.kDefaultClipCaps);
		Utils.RegisterObject(L, translator, -4, "kDefaultClipDurationInSeconds", TimelineClip.kDefaultClipDurationInSeconds);
		Utils.RegisterObject(L, translator, -4, "kTimeScaleMin", TimelineClip.kTimeScaleMin);
		Utils.RegisterObject(L, translator, -4, "kTimeScaleMax", TimelineClip.kTimeScaleMax);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.Timeline.TimelineClip does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParentTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset parentTrack = ((TimelineClip)objectTranslator.FastGetCSObj(L, 1)).GetParentTrack();
			objectTranslator.Push(L, parentTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EvaluateMixOut(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			float num = timelineClip.EvaluateMixOut(time);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EvaluateMixIn(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			float num = timelineClip.EvaluateMixIn(time);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToLocalTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			double number = timelineClip.ToLocalTime(time);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToLocalTimeUnbound(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			double number = timelineClip.ToLocalTimeUnbound(time);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsExtrapolatedTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double sequenceTime = LuaRef.lua_tonumber(L, 2);
			bool value = timelineClip.IsExtrapolatedTime(sequenceTime);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPreExtrapolatedTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double sequenceTime = LuaRef.lua_tonumber(L, 2);
			bool value = timelineClip.IsPreExtrapolatedTime(sequenceTime);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPostExtrapolatedTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double sequenceTime = LuaRef.lua_tonumber(L, 2);
			bool value = timelineClip.IsPostExtrapolatedTime(sequenceTime);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCurves(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string curvesClipName = Lua.lua_tostring(L, 2);
			timelineClip.CreateCurves(curvesClipName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConformEaseValues(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConformEaseValues();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasPreExtrapolation(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.hasPreExtrapolation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasPostExtrapolation(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.hasPostExtrapolation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeScale(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.timeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_start(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.start);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_duration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_end(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.end);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clipIn(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.clipIn);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayName(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineClip.displayName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clipAssetDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.clipAssetDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curves(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.curves);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasCurves(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.hasCurves);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_asset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.asset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_easeInDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.easeInDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_easeOutDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.easeOutDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_easeOutTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.easeOutTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendInDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.blendInDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendOutDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.blendOutDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendInCurveMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.blendInCurveMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendOutCurveMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.blendOutCurveMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasBlendIn(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.hasBlendIn);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasBlendOut(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.hasBlendOut);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixInCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.mixInCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixInPercentage(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.mixInPercentage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixInDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.mixInDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixOutCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.mixOutCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixOutTime(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.mixOutTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixOutDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.mixOutDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mixOutPercentage(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.mixOutPercentage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_recordable(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineClip.recordable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clipCaps(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.clipCaps);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.animationClip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_postExtrapolationMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.postExtrapolationMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preExtrapolationMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineClip.preExtrapolationMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_extrapolatedStart(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.extrapolatedStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_extrapolatedDuration(IntPtr L)
	{
		try
		{
			TimelineClip timelineClip = (TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineClip.extrapolatedDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeScale(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeScale = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_start(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).start = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_duration(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).duration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_end(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).end = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clipIn(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clipIn = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayName(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).displayName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_asset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineClip)objectTranslator.FastGetCSObj(L, 1)).asset = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_easeInDuration(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).easeInDuration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_easeOutDuration(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).easeOutDuration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendInDuration(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).blendInDuration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendOutDuration(IntPtr L)
	{
		try
		{
			((TimelineClip)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).blendOutDuration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendInCurveMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TimelineClip.BlendCurveMode v);
			timelineClip.blendInCurveMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendOutCurveMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip timelineClip = (TimelineClip)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TimelineClip.BlendCurveMode v);
			timelineClip.blendOutCurveMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mixInCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineClip)objectTranslator.FastGetCSObj(L, 1)).mixInCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mixOutCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineClip)objectTranslator.FastGetCSObj(L, 1)).mixOutCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

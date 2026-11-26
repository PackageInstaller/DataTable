using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineTimelineAssetWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineAsset);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 9, 2);
		Utils.RegisterFunc(L, -3, "GetRootTrack", _m_GetRootTrack);
		Utils.RegisterFunc(L, -3, "GetRootTracks", _m_GetRootTracks);
		Utils.RegisterFunc(L, -3, "GetOutputTrack", _m_GetOutputTrack);
		Utils.RegisterFunc(L, -3, "GetOutputTracks", _m_GetOutputTracks);
		Utils.RegisterFunc(L, -3, "CreatePlayable", _m_CreatePlayable);
		Utils.RegisterFunc(L, -3, "GatherProperties", _m_GatherProperties);
		Utils.RegisterFunc(L, -3, "CreateMarkerTrack", _m_CreateMarkerTrack);
		Utils.RegisterFunc(L, -3, "CreateTrack", _m_CreateTrack);
		Utils.RegisterFunc(L, -3, "DeleteClip", _m_DeleteClip);
		Utils.RegisterFunc(L, -3, "DeleteTrack", _m_DeleteTrack);
		Utils.RegisterFunc(L, -2, "editorSettings", _g_get_editorSettings);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "fixedDuration", _g_get_fixedDuration);
		Utils.RegisterFunc(L, -2, "durationMode", _g_get_durationMode);
		Utils.RegisterFunc(L, -2, "outputs", _g_get_outputs);
		Utils.RegisterFunc(L, -2, "clipCaps", _g_get_clipCaps);
		Utils.RegisterFunc(L, -2, "outputTrackCount", _g_get_outputTrackCount);
		Utils.RegisterFunc(L, -2, "rootTrackCount", _g_get_rootTrackCount);
		Utils.RegisterFunc(L, -2, "markerTrack", _g_get_markerTrack);
		Utils.RegisterFunc(L, -1, "fixedDuration", _s_set_fixedDuration);
		Utils.RegisterFunc(L, -1, "durationMode", _s_set_durationMode);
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
				TimelineAsset o = new TimelineAsset();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.TimelineAsset constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			TrackAsset rootTrack = timelineAsset.GetRootTrack(index);
			objectTranslator.Push(L, rootTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootTracks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<TrackAsset> rootTracks = ((TimelineAsset)objectTranslator.FastGetCSObj(L, 1)).GetRootTracks();
			objectTranslator.PushAny(L, rootTracks);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOutputTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			TrackAsset outputTrack = timelineAsset.GetOutputTrack(index);
			objectTranslator.Push(L, outputTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOutputTracks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<TrackAsset> outputTracks = ((TimelineAsset)objectTranslator.FastGetCSObj(L, 1)).GetOutputTracks();
			objectTranslator.PushAny(L, outputTracks);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableGraph v);
			Playable playable = ((PlayableAsset)timelineAsset).CreatePlayable(owner: (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject)), graph: v);
			objectTranslator.Push(L, playable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GatherProperties(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
			IPropertyCollector driver = (IPropertyCollector)objectTranslator.GetObject(L, 3, typeof(IPropertyCollector));
			timelineAsset.GatherProperties(director, driver);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMarkerTrack(IntPtr L)
	{
		try
		{
			((TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateMarkerTrack();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
			TrackAsset parent = (TrackAsset)objectTranslator.GetObject(L, 3, typeof(TrackAsset));
			string name = Lua.lua_tostring(L, 4);
			TrackAsset o = timelineAsset.CreateTrack(type, parent, name);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			TimelineClip clip = (TimelineClip)objectTranslator.GetObject(L, 2, typeof(TimelineClip));
			bool value = timelineAsset.DeleteClip(clip);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			TrackAsset track = (TrackAsset)objectTranslator.GetObject(L, 2, typeof(TrackAsset));
			bool value = timelineAsset.DeleteTrack(track);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_editorSettings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineAsset.editorSettings);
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
			TimelineAsset timelineAsset = (TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineAsset.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixedDuration(IntPtr L)
	{
		try
		{
			TimelineAsset timelineAsset = (TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelineAsset.fixedDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_durationMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineAsset.durationMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_outputs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, timelineAsset.outputs);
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
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineAsset.clipCaps);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_outputTrackCount(IntPtr L)
	{
		try
		{
			TimelineAsset timelineAsset = (TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineAsset.outputTrackCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rootTrackCount(IntPtr L)
	{
		try
		{
			TimelineAsset timelineAsset = (TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineAsset.rootTrackCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_markerTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineAsset.markerTrack);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fixedDuration(IntPtr L)
	{
		try
		{
			((TimelineAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fixedDuration = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_durationMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TimelineAsset.DurationMode v);
			timelineAsset.durationMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineTrackAssetWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TrackAsset);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 16, 2);
		Utils.RegisterFunc(L, -3, "GetClips", _m_GetClips);
		Utils.RegisterFunc(L, -3, "GetChildTracks", _m_GetChildTracks);
		Utils.RegisterFunc(L, -3, "CreateCurves", _m_CreateCurves);
		Utils.RegisterFunc(L, -3, "CreateTrackMixer", _m_CreateTrackMixer);
		Utils.RegisterFunc(L, -3, "CreatePlayable", _m_CreatePlayable);
		Utils.RegisterFunc(L, -3, "CreateDefaultClip", _m_CreateDefaultClip);
		Utils.RegisterFunc(L, -3, "DeleteClip", _m_DeleteClip);
		Utils.RegisterFunc(L, -3, "CreateMarker", _m_CreateMarker);
		Utils.RegisterFunc(L, -3, "DeleteMarker", _m_DeleteMarker);
		Utils.RegisterFunc(L, -3, "GetMarkers", _m_GetMarkers);
		Utils.RegisterFunc(L, -3, "GetMarkerCount", _m_GetMarkerCount);
		Utils.RegisterFunc(L, -3, "GetMarker", _m_GetMarker);
		Utils.RegisterFunc(L, -3, "GatherProperties", _m_GatherProperties);
		Utils.RegisterFunc(L, -3, "OnCreateTrack", _m_OnCreateTrack);
		Utils.RegisterFunc(L, -3, "CanCreateTrackMixer", _m_CanCreateTrackMixer);
		Utils.RegisterFunc(L, -2, "start", _g_get_start);
		Utils.RegisterFunc(L, -2, "end", _g_get_end);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "muted", _g_get_muted);
		Utils.RegisterFunc(L, -2, "mutedInHierarchy", _g_get_mutedInHierarchy);
		Utils.RegisterFunc(L, -2, "timelineAsset", _g_get_timelineAsset);
		Utils.RegisterFunc(L, -2, "parent", _g_get_parent);
		Utils.RegisterFunc(L, -2, "isEmpty", _g_get_isEmpty);
		Utils.RegisterFunc(L, -2, "hasClips", _g_get_hasClips);
		Utils.RegisterFunc(L, -2, "hasCurves", _g_get_hasCurves);
		Utils.RegisterFunc(L, -2, "isSubTrack", _g_get_isSubTrack);
		Utils.RegisterFunc(L, -2, "outputs", _g_get_outputs);
		Utils.RegisterFunc(L, -2, "curves", _g_get_curves);
		Utils.RegisterFunc(L, -2, "locked", _g_get_locked);
		Utils.RegisterFunc(L, -2, "lockedInHierarchy", _g_get_lockedInHierarchy);
		Utils.RegisterFunc(L, -2, "supportsNotifications", _g_get_supportsNotifications);
		Utils.RegisterFunc(L, -1, "muted", _s_set_muted);
		Utils.RegisterFunc(L, -1, "locked", _s_set_locked);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.Timeline.TrackAsset does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<TimelineClip> clips = ((TrackAsset)objectTranslator.FastGetCSObj(L, 1)).GetClips();
			objectTranslator.PushAny(L, clips);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChildTracks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<TrackAsset> childTracks = ((TrackAsset)objectTranslator.FastGetCSObj(L, 1)).GetChildTracks();
			objectTranslator.PushAny(L, childTracks);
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
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string curvesClipName = Lua.lua_tostring(L, 2);
			trackAsset.CreateCurves(curvesClipName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateTrackMixer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableGraph v);
			Playable playable = trackAsset.CreateTrackMixer(go: (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject)), inputCount: LuaRef.xlua_tointeger(L, 4), graph: v);
			objectTranslator.Push(L, playable);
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
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableGraph v);
			Playable playable = ((PlayableAsset)trackAsset).CreatePlayable(owner: (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject)), graph: v);
			objectTranslator.Push(L, playable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDefaultClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip o = ((TrackAsset)objectTranslator.FastGetCSObj(L, 1)).CreateDefaultClip();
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
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			TimelineClip clip = (TimelineClip)objectTranslator.GetObject(L, 2, typeof(TimelineClip));
			bool value = trackAsset.DeleteClip(clip);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMarker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
			double time = LuaRef.lua_tonumber(L, 3);
			IMarker o = trackAsset.CreateMarker(type, time);
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteMarker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			IMarker marker = (IMarker)objectTranslator.GetObject(L, 2, typeof(IMarker));
			bool value = trackAsset.DeleteMarker(marker);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMarkers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<IMarker> markers = ((TrackAsset)objectTranslator.FastGetCSObj(L, 1)).GetMarkers();
			objectTranslator.PushAny(L, markers);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMarkerCount(IntPtr L)
	{
		try
		{
			int markerCount = ((TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMarkerCount();
			LuaRef.xlua_pushinteger(L, markerCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMarker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			IMarker marker = trackAsset.GetMarker(idx);
			objectTranslator.PushAny(L, marker);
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
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
			IPropertyCollector driver = (IPropertyCollector)objectTranslator.GetObject(L, 3, typeof(IPropertyCollector));
			trackAsset.GatherProperties(director, driver);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCreateTrack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			PlayableDirector playableDirector = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
			trackAsset.OnCreateTrack(playableDirector);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanCreateTrackMixer(IntPtr L)
	{
		try
		{
			bool value = ((TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanCreateTrackMixer();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_start(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, trackAsset.start);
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
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, trackAsset.end);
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
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, trackAsset.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_muted(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.muted);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mutedInHierarchy(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.mutedInHierarchy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineAsset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, trackAsset.timelineAsset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, trackAsset.parent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isEmpty(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.isEmpty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasClips(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.hasClips);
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
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.hasCurves);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isSubTrack(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.isSubTrack);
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
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, trackAsset.outputs);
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
			TrackAsset trackAsset = (TrackAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, trackAsset.curves);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_locked(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.locked);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockedInHierarchy(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.lockedInHierarchy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_supportsNotifications(IntPtr L)
	{
		try
		{
			TrackAsset trackAsset = (TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, trackAsset.supportsNotifications);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_muted(IntPtr L)
	{
		try
		{
			((TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).muted = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_locked(IntPtr L)
	{
		try
		{
			((TrackAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).locked = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

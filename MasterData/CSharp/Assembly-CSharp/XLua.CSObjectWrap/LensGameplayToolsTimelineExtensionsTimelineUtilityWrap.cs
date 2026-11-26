using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsTimelineExtensionsTimelineUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 14, 1, 1);
		Utils.RegisterFunc(L, -4, "AddPlayableDirectorOnPlayed", _m_AddPlayableDirectorOnPlayed_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePlayableDirectorOnPlayed", _m_RemovePlayableDirectorOnPlayed_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddPlayableDirectorOnPaused", _m_AddPlayableDirectorOnPaused_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePlayableDirectorOnPaused", _m_RemovePlayableDirectorOnPaused_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddPlayableDirectorOnStoped", _m_AddPlayableDirectorOnStoped_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePlayableDirectorOnStoped", _m_RemovePlayableDirectorOnStoped_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDirectorState", _m_GetDirectorState_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsHoldingAtEnd", _m_IsHoldingAtEnd_xlua_st_);
		Utils.RegisterFunc(L, -4, "InstantiateSubAssets", _m_InstantiateSubAssets_xlua_st_);
		Utils.RegisterFunc(L, -4, "CloneAndReBindTimelineAsset", _m_CloneAndReBindTimelineAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllSubTracks", _m_GetAllSubTracks_xlua_st_);
		Utils.RegisterFunc(L, -4, "GTE", _m_GTE_xlua_st_);
		Utils.RegisterFunc(L, -4, "LTE", _m_LTE_xlua_st_);
		Utils.RegisterFunc(L, -2, "timelineLightsCache", _g_get_timelineLightsCache);
		Utils.RegisterFunc(L, -1, "timelineLightsCache", _s_set_timelineLightsCache);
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
				TimelineUtility o = new TimelineUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.TimelineExtensions.TimelineUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlayableDirectorOnPlayed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> playedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.AddPlayableDirectorOnPlayed(director, playedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayableDirectorOnPlayed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> playedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.RemovePlayableDirectorOnPlayed(director, playedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlayableDirectorOnPaused_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> pausedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.AddPlayableDirectorOnPaused(director, pausedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayableDirectorOnPaused_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> pausedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.RemovePlayableDirectorOnPaused(director, pausedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlayableDirectorOnStoped_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> stoppedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.AddPlayableDirectorOnStoped(director, stoppedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayableDirectorOnStoped_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			Action<PlayableDirector> stoppedCallback = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 2);
			TimelineUtility.RemovePlayableDirectorOnStoped(director, stoppedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDirectorState_xlua_st_(IntPtr L)
	{
		try
		{
			int directorState = TimelineUtility.GetDirectorState((PlayableDirector)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PlayableDirector)));
			LuaRef.xlua_pushinteger(L, directorState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHoldingAtEnd_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = TimelineUtility.IsHoldingAtEnd((PlayableDirector)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PlayableDirector)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InstantiateSubAssets_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<TimelineAsset>(L, 1) && objectTranslator.Assignable<Type[]>(L, 2) && objectTranslator.Assignable<PlayableDirector>(L, 3) && objectTranslator.Assignable<List<UnityEngine.Object>>(L, 4))
			{
				TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 1, typeof(TimelineAsset));
				Type[] cloneTrackTypes = (Type[])objectTranslator.GetObject(L, 2, typeof(Type[]));
				PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 3, typeof(PlayableDirector));
				List<UnityEngine.Object> newObjs = (List<UnityEngine.Object>)objectTranslator.GetObject(L, 4, typeof(List<UnityEngine.Object>));
				TimelineUtility.InstantiateSubAssets(timelineAsset, cloneTrackTypes, director, newObjs);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<TimelineAsset>(L, 1) && objectTranslator.Assignable<Type[]>(L, 2) && objectTranslator.Assignable<PlayableDirector>(L, 3))
			{
				TimelineAsset timelineAsset2 = (TimelineAsset)objectTranslator.GetObject(L, 1, typeof(TimelineAsset));
				Type[] cloneTrackTypes2 = (Type[])objectTranslator.GetObject(L, 2, typeof(Type[]));
				PlayableDirector director2 = (PlayableDirector)objectTranslator.GetObject(L, 3, typeof(PlayableDirector));
				TimelineUtility.InstantiateSubAssets(timelineAsset2, cloneTrackTypes2, director2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<TimelineAsset>(L, 1) && objectTranslator.Assignable<Type[]>(L, 2))
			{
				TimelineAsset timelineAsset3 = (TimelineAsset)objectTranslator.GetObject(L, 1, typeof(TimelineAsset));
				Type[] cloneTrackTypes3 = (Type[])objectTranslator.GetObject(L, 2, typeof(Type[]));
				TimelineUtility.InstantiateSubAssets(timelineAsset3, cloneTrackTypes3);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<TimelineAsset>(L, 1))
			{
				TimelineUtility.InstantiateSubAssets((TimelineAsset)objectTranslator.GetObject(L, 1, typeof(TimelineAsset)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.TimelineExtensions.TimelineUtility.InstantiateSubAssets!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloneAndReBindTimelineAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PlayableDirector>(L, 1) && objectTranslator.Assignable<Type[]>(L, 2) && objectTranslator.Assignable<List<UnityEngine.Object>>(L, 3))
			{
				PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				Type[] cloneTrackTypes = (Type[])objectTranslator.GetObject(L, 2, typeof(Type[]));
				List<UnityEngine.Object> newObjs = (List<UnityEngine.Object>)objectTranslator.GetObject(L, 3, typeof(List<UnityEngine.Object>));
				TimelineUtility.CloneAndReBindTimelineAsset(director, cloneTrackTypes, newObjs);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PlayableDirector>(L, 1) && objectTranslator.Assignable<Type[]>(L, 2))
			{
				PlayableDirector director2 = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				Type[] cloneTrackTypes2 = (Type[])objectTranslator.GetObject(L, 2, typeof(Type[]));
				TimelineUtility.CloneAndReBindTimelineAsset(director2, cloneTrackTypes2);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<PlayableDirector>(L, 1))
			{
				TimelineUtility.CloneAndReBindTimelineAsset((PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.TimelineExtensions.TimelineUtility.CloneAndReBindTimelineAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllSubTracks_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TrackAsset track = (TrackAsset)objectTranslator.GetObject(L, 1, typeof(TrackAsset));
			List<TrackAsset> result = (List<TrackAsset>)objectTranslator.GetObject(L, 2, typeof(List<TrackAsset>));
			TimelineUtility.GetAllSubTracks(track, result);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GTE_xlua_st_(IntPtr L)
	{
		try
		{
			double l = LuaRef.lua_tonumber(L, 1);
			double r = LuaRef.lua_tonumber(L, 2);
			bool value = TimelineUtility.GTE(l, r);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LTE_xlua_st_(IntPtr L)
	{
		try
		{
			double l = LuaRef.lua_tonumber(L, 1);
			double r = LuaRef.lua_tonumber(L, 2);
			bool value = TimelineUtility.LTE(l, r);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineLightsCache(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimelineUtility.timelineLightsCache);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineLightsCache(IntPtr L)
	{
		try
		{
			TimelineUtility.timelineLightsCache = (List<Light>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<Light>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

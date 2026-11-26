using System;
using System.Collections.Generic;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayToolsTimelineSplitToolTimelineSpliteHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineSpliteHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 9, 0, 0);
		Utils.RegisterFunc(L, -4, "SetDirectorBinding", _m_SetDirectorBinding_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDirectorBindingByTrackName", _m_SetDirectorBindingByTrackName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAvatarAnimationTrack", _m_GetAvatarAnimationTrack_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTrackAsset", _m_GetTrackAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFirstClip", _m_GetFirstClip_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetActorNodeByBindingInfo", _m_GetActorNodeByBindingInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAttactEffectBindings", _m_SetAttactEffectBindings_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDirectorBindings", _m_SetDirectorBindings_xlua_st_);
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
				TimelineSpliteHelper o = new TimelineSpliteHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineSpliteHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBinding_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PlayableDirector>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				string streamName = Lua.lua_tostring(L, 2);
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				TimelineSpliteHelper.SetDirectorBinding(director, streamName, gameObject);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<PlayableDirector>(L, 1) && objectTranslator.Assignable<PlayableBinding>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				PlayableDirector director2 = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				objectTranslator.Get(L, 2, out PlayableBinding v);
				TimelineSpliteHelper.SetDirectorBinding(gameObject: (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject)), director: director2, output: v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineSpliteHelper.SetDirectorBinding!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBindingByTrackName_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			string trackName = Lua.lua_tostring(L, 2);
			GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
			TimelineSpliteHelper.SetDirectorBindingByTrackName(director, trackName, gameObject);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAvatarAnimationTrack_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
			string trackName = Lua.lua_tostring(L, 3);
			AvatarAnimationTrack avatarAnimationTrack = TimelineSpliteHelper.GetAvatarAnimationTrack(director, timelineAsset, trackName);
			objectTranslator.Push(L, avatarAnimationTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTrackAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
			string trackName = Lua.lua_tostring(L, 3);
			TrackAsset trackAsset = TimelineSpliteHelper.GetTrackAsset(director, timelineAsset, trackName);
			objectTranslator.Push(L, trackAsset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstClip_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineClip firstClip = TimelineSpliteHelper.GetFirstClip((TrackAsset)objectTranslator.GetObject(L, 1, typeof(TrackAsset)));
			objectTranslator.Push(L, firstClip);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActorNodeByBindingInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<ActorPlayerPartInfo>(L, 2))
			{
				GameObject go = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				ActorPlayerPartInfo info = (ActorPlayerPartInfo)objectTranslator.GetObject(L, 2, typeof(ActorPlayerPartInfo));
				GameObject actorNodeByBindingInfo = TimelineSpliteHelper.GetActorNodeByBindingInfo(go, info);
				objectTranslator.Push(L, actorNodeByBindingInfo);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<TimelineDynamicBindData>(L, 2))
			{
				GameObject go2 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				TimelineDynamicBindData info2 = (TimelineDynamicBindData)objectTranslator.GetObject(L, 2, typeof(TimelineDynamicBindData));
				GameObject actorNodeByBindingInfo2 = TimelineSpliteHelper.GetActorNodeByBindingInfo(go2, info2);
				objectTranslator.Push(L, actorNodeByBindingInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineSpliteHelper.GetActorNodeByBindingInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttactEffectBindings_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
			Dictionary<string, GameObject> playableBindingsGameObjects = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, GameObject>));
			TimelineSpliteHelper.SetAttactEffectBindings(director, timelineAsset, playableBindingsGameObjects);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBindings_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PlayableDirector>(L, 1) && objectTranslator.Assignable<TimelineAsset>(L, 2) && objectTranslator.Assignable<Dictionary<string, GameObject>>(L, 3))
			{
				PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
				Dictionary<string, GameObject> playableBindingsGameObjects = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, GameObject>));
				TimelineSpliteHelper.SetDirectorBindings(director, timelineAsset, playableBindingsGameObjects);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<PlayableDirector>(L, 1) && objectTranslator.Assignable<TimelineAsset>(L, 2) && objectTranslator.Assignable<Dictionary<string, string>>(L, 3) && objectTranslator.Assignable<GameObject>(L, 4))
			{
				PlayableDirector director2 = (PlayableDirector)objectTranslator.GetObject(L, 1, typeof(PlayableDirector));
				TimelineAsset timelineAsset2 = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
				Dictionary<string, string> playableBindingsPath = (Dictionary<string, string>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, string>));
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 4, typeof(GameObject));
				TimelineSpliteHelper.SetDirectorBindings(director2, timelineAsset2, playableBindingsPath, gameObject);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineSpliteHelper.SetDirectorBindings!");
	}
}

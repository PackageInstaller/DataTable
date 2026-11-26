using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineAvatarAnimationTrackWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarAnimationTrack);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 16, 13);
		Utils.RegisterFunc(L, -3, "CreateClip", _m_CreateClip);
		Utils.RegisterFunc(L, -3, "CreateInfiniteClip", _m_CreateInfiniteClip);
		Utils.RegisterFunc(L, -3, "CreateRecordableClip", _m_CreateRecordableClip);
		Utils.RegisterFunc(L, -3, "GatherProperties", _m_GatherProperties);
		Utils.RegisterFunc(L, -2, "position", _g_get_position);
		Utils.RegisterFunc(L, -2, "rotation", _g_get_rotation);
		Utils.RegisterFunc(L, -2, "eulerAngles", _g_get_eulerAngles);
		Utils.RegisterFunc(L, -2, "trackOffset", _g_get_trackOffset);
		Utils.RegisterFunc(L, -2, "matchTargetFields", _g_get_matchTargetFields);
		Utils.RegisterFunc(L, -2, "infiniteClip", _g_get_infiniteClip);
		Utils.RegisterFunc(L, -2, "avatarMask", _g_get_avatarMask);
		Utils.RegisterFunc(L, -2, "applyAvatarMask", _g_get_applyAvatarMask);
		Utils.RegisterFunc(L, -2, "outputs", _g_get_outputs);
		Utils.RegisterFunc(L, -2, "inClipMode", _g_get_inClipMode);
		Utils.RegisterFunc(L, -2, "infiniteClipOffsetPosition", _g_get_infiniteClipOffsetPosition);
		Utils.RegisterFunc(L, -2, "infiniteClipOffsetRotation", _g_get_infiniteClipOffsetRotation);
		Utils.RegisterFunc(L, -2, "infiniteClipOffsetEulerAngles", _g_get_infiniteClipOffsetEulerAngles);
		Utils.RegisterFunc(L, -2, "infiniteClipPreExtrapolation", _g_get_infiniteClipPreExtrapolation);
		Utils.RegisterFunc(L, -2, "infiniteClipPostExtrapolation", _g_get_infiniteClipPostExtrapolation);
		Utils.RegisterFunc(L, -2, "m_OffsetClip", _g_get_m_OffsetClip);
		Utils.RegisterFunc(L, -1, "position", _s_set_position);
		Utils.RegisterFunc(L, -1, "rotation", _s_set_rotation);
		Utils.RegisterFunc(L, -1, "eulerAngles", _s_set_eulerAngles);
		Utils.RegisterFunc(L, -1, "trackOffset", _s_set_trackOffset);
		Utils.RegisterFunc(L, -1, "matchTargetFields", _s_set_matchTargetFields);
		Utils.RegisterFunc(L, -1, "avatarMask", _s_set_avatarMask);
		Utils.RegisterFunc(L, -1, "applyAvatarMask", _s_set_applyAvatarMask);
		Utils.RegisterFunc(L, -1, "infiniteClipOffsetPosition", _s_set_infiniteClipOffsetPosition);
		Utils.RegisterFunc(L, -1, "infiniteClipOffsetRotation", _s_set_infiniteClipOffsetRotation);
		Utils.RegisterFunc(L, -1, "infiniteClipOffsetEulerAngles", _s_set_infiniteClipOffsetEulerAngles);
		Utils.RegisterFunc(L, -1, "infiniteClipPreExtrapolation", _s_set_infiniteClipPreExtrapolation);
		Utils.RegisterFunc(L, -1, "infiniteClipPostExtrapolation", _s_set_infiniteClipPostExtrapolation);
		Utils.RegisterFunc(L, -1, "m_OffsetClip", _s_set_m_OffsetClip);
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
				AvatarAnimationTrack o = new AvatarAnimationTrack();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.AvatarAnimationTrack constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			AnimationClip clip = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
			TimelineClip o = avatarAnimationTrack.CreateClip(clip);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateInfiniteClip(IntPtr L)
	{
		try
		{
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string infiniteClipName = Lua.lua_tostring(L, 2);
			avatarAnimationTrack.CreateInfiniteClip(infiniteClipName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRecordableClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			string animClipName = Lua.lua_tostring(L, 2);
			TimelineClip o = avatarAnimationTrack.CreateRecordableClip(animClipName);
			objectTranslator.Push(L, o);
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
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
			IPropertyCollector driver = (IPropertyCollector)objectTranslator.GetObject(L, 3, typeof(IPropertyCollector));
			avatarAnimationTrack.GatherProperties(director, driver);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationTrack.position);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, avatarAnimationTrack.rotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eulerAngles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationTrack.eulerAngles);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_trackOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.trackOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_matchTargetFields(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.matchTargetFields);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.infiniteClip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.avatarMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_applyAvatarMask(IntPtr L)
	{
		try
		{
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarAnimationTrack.applyAvatarMask);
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
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarAnimationTrack.outputs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inClipMode(IntPtr L)
	{
		try
		{
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarAnimationTrack.inClipMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClipOffsetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationTrack.infiniteClipOffsetPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClipOffsetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, avatarAnimationTrack.infiniteClipOffsetRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClipOffsetEulerAngles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationTrack.infiniteClipOffsetEulerAngles);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClipPreExtrapolation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.infiniteClipPreExtrapolation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_infiniteClipPostExtrapolation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.infiniteClipPostExtrapolation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_OffsetClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationTrack.m_OffsetClip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationTrack.position = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			avatarAnimationTrack.rotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eulerAngles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationTrack.eulerAngles = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_trackOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TrackOffset v);
			avatarAnimationTrack.trackOffset = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_matchTargetFields(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MatchTargetFields v);
			avatarAnimationTrack.matchTargetFields = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1)).avatarMask = (AvatarMask)objectTranslator.GetObject(L, 2, typeof(AvatarMask));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_applyAvatarMask(IntPtr L)
	{
		try
		{
			((AvatarAnimationTrack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).applyAvatarMask = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_infiniteClipOffsetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationTrack.infiniteClipOffsetPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_infiniteClipOffsetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			avatarAnimationTrack.infiniteClipOffsetRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_infiniteClipOffsetEulerAngles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationTrack.infiniteClipOffsetEulerAngles = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_infiniteClipPreExtrapolation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TimelineClip.ClipExtrapolation v);
			avatarAnimationTrack.infiniteClipPreExtrapolation = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_infiniteClipPostExtrapolation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationTrack avatarAnimationTrack = (AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TimelineClip.ClipExtrapolation v);
			avatarAnimationTrack.infiniteClipPostExtrapolation = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_OffsetClip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarAnimationTrack)objectTranslator.FastGetCSObj(L, 1)).m_OffsetClip = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

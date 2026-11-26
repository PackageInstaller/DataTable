using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineAvatarAnimationPlayableAssetWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarAnimationPlayableAsset);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 12, 9);
		Utils.RegisterFunc(L, -3, "CreatePlayable", _m_CreatePlayable);
		Utils.RegisterFunc(L, -3, "ResetOffsets", _m_ResetOffsets);
		Utils.RegisterFunc(L, -3, "GatherProperties", _m_GatherProperties);
		Utils.RegisterFunc(L, -2, "position", _g_get_position);
		Utils.RegisterFunc(L, -2, "rotation", _g_get_rotation);
		Utils.RegisterFunc(L, -2, "eulerAngles", _g_get_eulerAngles);
		Utils.RegisterFunc(L, -2, "useTrackMatchFields", _g_get_useTrackMatchFields);
		Utils.RegisterFunc(L, -2, "matchTargetFields", _g_get_matchTargetFields);
		Utils.RegisterFunc(L, -2, "removeStartOffset", _g_get_removeStartOffset);
		Utils.RegisterFunc(L, -2, "applyFootIK", _g_get_applyFootIK);
		Utils.RegisterFunc(L, -2, "loop", _g_get_loop);
		Utils.RegisterFunc(L, -2, "clips", _g_get_clips);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "outputs", _g_get_outputs);
		Utils.RegisterFunc(L, -2, "clipCaps", _g_get_clipCaps);
		Utils.RegisterFunc(L, -1, "position", _s_set_position);
		Utils.RegisterFunc(L, -1, "rotation", _s_set_rotation);
		Utils.RegisterFunc(L, -1, "eulerAngles", _s_set_eulerAngles);
		Utils.RegisterFunc(L, -1, "useTrackMatchFields", _s_set_useTrackMatchFields);
		Utils.RegisterFunc(L, -1, "matchTargetFields", _s_set_matchTargetFields);
		Utils.RegisterFunc(L, -1, "removeStartOffset", _s_set_removeStartOffset);
		Utils.RegisterFunc(L, -1, "applyFootIK", _s_set_applyFootIK);
		Utils.RegisterFunc(L, -1, "loop", _s_set_loop);
		Utils.RegisterFunc(L, -1, "clips", _s_set_clips);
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
				AvatarAnimationPlayableAsset o = new AvatarAnimationPlayableAsset();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.AvatarAnimationPlayableAsset constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<PlayableGraph>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				objectTranslator.Get(L, 2, out PlayableGraph v);
				GameObject owner = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				Playable playable = avatarAnimationPlayableAsset.CreatePlayable(v, owner);
				objectTranslator.Push(L, playable);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<PlayableGraph>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<GameObject>(L, 4))
			{
				objectTranslator.Get(L, 2, out PlayableGraph v2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				GameObject go = (GameObject)objectTranslator.GetObject(L, 4, typeof(GameObject));
				Playable playable2 = avatarAnimationPlayableAsset.CreatePlayable(v2, layerIndex, go);
				objectTranslator.Push(L, playable2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.AvatarAnimationPlayableAsset.CreatePlayable!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetOffsets(IntPtr L)
	{
		try
		{
			((AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetOffsets();
			return 0;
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			PlayableDirector director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
			IPropertyCollector driver = (IPropertyCollector)objectTranslator.GetObject(L, 3, typeof(IPropertyCollector));
			avatarAnimationPlayableAsset.GatherProperties(director, driver);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationPlayableAsset.position);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, avatarAnimationPlayableAsset.rotation);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, avatarAnimationPlayableAsset.eulerAngles);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useTrackMatchFields(IntPtr L)
	{
		try
		{
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarAnimationPlayableAsset.useTrackMatchFields);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationPlayableAsset.matchTargetFields);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_removeStartOffset(IntPtr L)
	{
		try
		{
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarAnimationPlayableAsset.removeStartOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_applyFootIK(IntPtr L)
	{
		try
		{
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarAnimationPlayableAsset.applyFootIK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationPlayableAsset.loop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationPlayableAsset.clips);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, avatarAnimationPlayableAsset.duration);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarAnimationPlayableAsset.outputs);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimationPlayableAsset.clipCaps);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationPlayableAsset.position = val;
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			avatarAnimationPlayableAsset.rotation = val;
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			avatarAnimationPlayableAsset.eulerAngles = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useTrackMatchFields(IntPtr L)
	{
		try
		{
			((AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useTrackMatchFields = LuaRef.lua_toboolean(L, 2);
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
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MatchTargetFields v);
			avatarAnimationPlayableAsset.matchTargetFields = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_removeStartOffset(IntPtr L)
	{
		try
		{
			((AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).removeStartOffset = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_applyFootIK(IntPtr L)
	{
		try
		{
			((AvatarAnimationPlayableAsset)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).applyFootIK = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimationPlayableAsset avatarAnimationPlayableAsset = (AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AvatarAnimationPlayableAsset.LoopMode v);
			avatarAnimationPlayableAsset.loop = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarAnimationPlayableAsset)objectTranslator.FastGetCSObj(L, 1)).clips = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

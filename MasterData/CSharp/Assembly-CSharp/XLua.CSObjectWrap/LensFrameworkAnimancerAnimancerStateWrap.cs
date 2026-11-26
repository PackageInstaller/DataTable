using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkAnimancerAnimancerStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnimancerState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 20, 12);
		Utils.RegisterFunc(L, -3, "SetRoot", _m_SetRoot);
		Utils.RegisterFunc(L, -3, "SetParent", _m_SetParent);
		Utils.RegisterFunc(L, -3, "CreatePlayable", _m_CreatePlayable);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "MoveTime", _m_MoveTime);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -3, "GatherAnimationClips", _m_GatherAnimationClips);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "GetPath", _m_GetPath);
		Utils.RegisterFunc(L, -2, "Parent", _g_get_Parent);
		Utils.RegisterFunc(L, -2, "Layer", _g_get_Layer);
		Utils.RegisterFunc(L, -2, "LayerIndex", _g_get_LayerIndex);
		Utils.RegisterFunc(L, -2, "Key", _g_get_Key);
		Utils.RegisterFunc(L, -2, "Clip", _g_get_Clip);
		Utils.RegisterFunc(L, -2, "MainObject", _g_get_MainObject);
		Utils.RegisterFunc(L, -2, "AverageVelocity", _g_get_AverageVelocity);
		Utils.RegisterFunc(L, -2, "IsPlaying", _g_get_IsPlaying);
		Utils.RegisterFunc(L, -2, "IsActive", _g_get_IsActive);
		Utils.RegisterFunc(L, -2, "IsStopped", _g_get_IsStopped);
		Utils.RegisterFunc(L, -2, "Time", _g_get_Time);
		Utils.RegisterFunc(L, -2, "NormalizedTime", _g_get_NormalizedTime);
		Utils.RegisterFunc(L, -2, "NormalizedEndTime", _g_get_NormalizedEndTime);
		Utils.RegisterFunc(L, -2, "Duration", _g_get_Duration);
		Utils.RegisterFunc(L, -2, "RemainingDuration", _g_get_RemainingDuration);
		Utils.RegisterFunc(L, -2, "Length", _g_get_Length);
		Utils.RegisterFunc(L, -2, "IsLooping", _g_get_IsLooping);
		Utils.RegisterFunc(L, -2, "Events", _g_get_Events);
		Utils.RegisterFunc(L, -2, "HasEvents", _g_get_HasEvents);
		Utils.RegisterFunc(L, -2, "fadeTime", _g_get_fadeTime);
		Utils.RegisterFunc(L, -1, "LayerIndex", _s_set_LayerIndex);
		Utils.RegisterFunc(L, -1, "Key", _s_set_Key);
		Utils.RegisterFunc(L, -1, "Clip", _s_set_Clip);
		Utils.RegisterFunc(L, -1, "MainObject", _s_set_MainObject);
		Utils.RegisterFunc(L, -1, "IsPlaying", _s_set_IsPlaying);
		Utils.RegisterFunc(L, -1, "Time", _s_set_Time);
		Utils.RegisterFunc(L, -1, "NormalizedTime", _s_set_NormalizedTime);
		Utils.RegisterFunc(L, -1, "NormalizedEndTime", _s_set_NormalizedEndTime);
		Utils.RegisterFunc(L, -1, "Duration", _s_set_Duration);
		Utils.RegisterFunc(L, -1, "RemainingDuration", _s_set_RemainingDuration);
		Utils.RegisterFunc(L, -1, "Events", _s_set_Events);
		Utils.RegisterFunc(L, -1, "fadeTime", _s_set_fadeTime);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "AutomaticallyClearEvents", _g_get_AutomaticallyClearEvents);
		Utils.RegisterFunc(L, -1, "AutomaticallyClearEvents", _s_set_AutomaticallyClearEvents);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.Animancer.AnimancerState does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			AnimancerPlayable root = (AnimancerPlayable)objectTranslator.GetObject(L, 2, typeof(AnimancerPlayable));
			animancerState.SetRoot(root);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetParent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			AnimancerNode parent = (AnimancerNode)objectTranslator.GetObject(L, 2, typeof(AnimancerNode));
			int index = LuaRef.xlua_tointeger(L, 3);
			animancerState.SetParent(parent, index);
			return 0;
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
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreatePlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Play();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveTime(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float time = (float)LuaRef.lua_tonumber(L, 2);
			bool normalized = LuaRef.lua_toboolean(L, 3);
			animancerState.MoveTime(time, normalized);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GatherAnimationClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			ICollection<AnimationClip> clips = (ICollection<AnimationClip>)objectTranslator.GetObject(L, 2, typeof(ICollection<AnimationClip>));
			animancerState.GatherAnimationClips(clips);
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
			string str = ((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPath(IntPtr L)
	{
		try
		{
			string path = ((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPath();
			Lua.lua_pushstring(L, path);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, animancerState.Parent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Layer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animancerState.Layer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LayerIndex(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, animancerState.LayerIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Key(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, animancerState.Key);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Clip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animancerState.Clip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MainObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animancerState.MainObject);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AverageVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, animancerState.AverageVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPlaying(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, animancerState.IsPlaying);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsActive(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, animancerState.IsActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsStopped(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, animancerState.IsStopped);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Time(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.Time);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NormalizedTime(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.NormalizedTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NormalizedEndTime(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.NormalizedEndTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Duration(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.Duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RemainingDuration(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.RemainingDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Length(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.Length);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsLooping(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, animancerState.IsLooping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Events(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerState animancerState = (AnimancerState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animancerState.Events);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasEvents(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, animancerState.HasEvents);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AutomaticallyClearEvents(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AnimancerState.AutomaticallyClearEvents);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fadeTime(IntPtr L)
	{
		try
		{
			AnimancerState animancerState = (AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, animancerState.fadeTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LayerIndex(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayerIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Key(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimancerState)objectTranslator.FastGetCSObj(L, 1)).Key = objectTranslator.GetObject(L, 2, typeof(object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Clip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimancerState)objectTranslator.FastGetCSObj(L, 1)).Clip = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MainObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimancerState)objectTranslator.FastGetCSObj(L, 1)).MainObject = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsPlaying(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlaying = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Time(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Time = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NormalizedTime(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NormalizedTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NormalizedEndTime(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NormalizedEndTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Duration(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Duration = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_RemainingDuration(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemainingDuration = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Events(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimancerState)objectTranslator.FastGetCSObj(L, 1)).Events = (AnimancerEvent.Sequence)objectTranslator.GetObject(L, 2, typeof(AnimancerEvent.Sequence));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AutomaticallyClearEvents(IntPtr L)
	{
		try
		{
			AnimancerState.AutomaticallyClearEvents = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fadeTime(IntPtr L)
	{
		try
		{
			((AnimancerState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fadeTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

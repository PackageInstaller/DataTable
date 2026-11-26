using System;
using System.Collections.Generic;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayToolsTimelineSplitToolTimelineBindDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineBindData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 7, 7);
		Utils.RegisterFunc(L, -3, "GetDirector", _m_GetDirector);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "ReplaceActor", _m_ReplaceActor);
		Utils.RegisterFunc(L, -3, "QuickBind", _m_QuickBind);
		Utils.RegisterFunc(L, -3, "SetAttachEffectBindings", _m_SetAttachEffectBindings);
		Utils.RegisterFunc(L, -3, "SetDirectorBinding", _m_SetDirectorBinding);
		Utils.RegisterFunc(L, -2, "owner", _g_get_owner);
		Utils.RegisterFunc(L, -2, "playableBindingName", _g_get_playableBindingName);
		Utils.RegisterFunc(L, -2, "playableBindingInfo", _g_get_playableBindingInfo);
		Utils.RegisterFunc(L, -2, "trackBindingInfo", _g_get_trackBindingInfo);
		Utils.RegisterFunc(L, -2, "playableBindingPath", _g_get_playableBindingPath);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "onPlayableStart", _g_get_onPlayableStart);
		Utils.RegisterFunc(L, -1, "owner", _s_set_owner);
		Utils.RegisterFunc(L, -1, "playableBindingName", _s_set_playableBindingName);
		Utils.RegisterFunc(L, -1, "playableBindingInfo", _s_set_playableBindingInfo);
		Utils.RegisterFunc(L, -1, "trackBindingInfo", _s_set_trackBindingInfo);
		Utils.RegisterFunc(L, -1, "playableBindingPath", _s_set_playableBindingPath);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "onPlayableStart", _s_set_onPlayableStart);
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
				TimelineBindData o = new TimelineBindData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineBindData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDirector(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableDirector director = ((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).GetDirector();
			objectTranslator.Push(L, director);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((TimelineBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReplaceActor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			string actorPath = Lua.lua_tostring(L, 2);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
			timelineBindData.ReplaceActor(actorPath, go);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QuickBind(IntPtr L)
	{
		try
		{
			((TimelineBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).QuickBind();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttachEffectBindings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<string, GameObject> attachEffectBindings = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 2, typeof(Dictionary<string, GameObject>));
			timelineBindData.SetAttachEffectBindings(attachEffectBindings);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				string bindPath = Lua.lua_tostring(L, 2);
				GameObject bindGO = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				timelineBindData.SetDirectorBinding(bindPath, bindGO);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UnityEngine.Object>(L, 3))
			{
				string bindKey = Lua.lua_tostring(L, 2);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 3, typeof(UnityEngine.Object));
				timelineBindData.SetDirectorBinding(bindKey, obj);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineBindData.SetDirectorBinding!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.owner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableBindingName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.playableBindingName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableBindingInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.playableBindingInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_trackBindingInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.trackBindingInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableBindingPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.playableBindingPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			TimelineBindData timelineBindData = (TimelineBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineBindData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPlayableStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineBindData timelineBindData = (TimelineBindData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineBindData.onPlayableStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).owner = (TimelineState)objectTranslator.GetObject(L, 2, typeof(TimelineState));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playableBindingName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).playableBindingName = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playableBindingInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).playableBindingInfo = (List<ActorPlayerPartInfo>)objectTranslator.GetObject(L, 2, typeof(List<ActorPlayerPartInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_trackBindingInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).trackBindingInfo = (List<TimelineDynamicTrackBindData>)objectTranslator.GetObject(L, 2, typeof(List<TimelineDynamicTrackBindData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playableBindingPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).playableBindingPath = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((TimelineBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPlayableStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineBindData)objectTranslator.FastGetCSObj(L, 1)).onPlayableStart = objectTranslator.GetDelegate<Action<TimelineBindData>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

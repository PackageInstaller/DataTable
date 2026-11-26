using System;
using System.Collections.Generic;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayToolsTimelineSplitToolTimelineStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 7, 7);
		Utils.RegisterFunc(L, -3, "GetActorPlayerInfo", _m_GetActorPlayerInfo);
		Utils.RegisterFunc(L, -3, "GetActorPlayerInfoByActorPath", _m_GetActorPlayerInfoByActorPath);
		Utils.RegisterFunc(L, -3, "RegisterReceiverFromActor", _m_RegisterReceiverFromActor);
		Utils.RegisterFunc(L, -3, "EmitterReleaseEvent", _m_EmitterReleaseEvent);
		Utils.RegisterFunc(L, -3, "TimelineEventHandle", _m_TimelineEventHandle);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "SetDirectorBindings", _m_SetDirectorBindings);
		Utils.RegisterFunc(L, -3, "ReplaceActors", _m_ReplaceActors);
		Utils.RegisterFunc(L, -3, "ReplaceActor", _m_ReplaceActor);
		Utils.RegisterFunc(L, -3, "SetAttachEffectBindings", _m_SetAttachEffectBindings);
		Utils.RegisterFunc(L, -3, "QuickBind", _m_QuickBind);
		Utils.RegisterFunc(L, -3, "SetCamera", _m_SetCamera);
		Utils.RegisterFunc(L, -3, "OnSetCamera", _m_OnSetCamera);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "StopAll", _m_StopAll);
		Utils.RegisterFunc(L, -3, "GeneralUuid", _m_GeneralUuid);
		Utils.RegisterFunc(L, -2, "director", _g_get_director);
		Utils.RegisterFunc(L, -2, "followTargetDatas", _g_get_followTargetDatas);
		Utils.RegisterFunc(L, -2, "attachEffectDatas", _g_get_attachEffectDatas);
		Utils.RegisterFunc(L, -2, "timelineBindDatas", _g_get_timelineBindDatas);
		Utils.RegisterFunc(L, -2, "actorPlayerInfos", _g_get_actorPlayerInfos);
		Utils.RegisterFunc(L, -2, "dynamicBindDatas", _g_get_dynamicBindDatas);
		Utils.RegisterFunc(L, -2, "timelineEventHandler", _g_get_timelineEventHandler);
		Utils.RegisterFunc(L, -1, "director", _s_set_director);
		Utils.RegisterFunc(L, -1, "followTargetDatas", _s_set_followTargetDatas);
		Utils.RegisterFunc(L, -1, "attachEffectDatas", _s_set_attachEffectDatas);
		Utils.RegisterFunc(L, -1, "timelineBindDatas", _s_set_timelineBindDatas);
		Utils.RegisterFunc(L, -1, "actorPlayerInfos", _s_set_actorPlayerInfos);
		Utils.RegisterFunc(L, -1, "dynamicBindDatas", _s_set_dynamicBindDatas);
		Utils.RegisterFunc(L, -1, "timelineEventHandler", _s_set_timelineEventHandler);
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
				TimelineState o = new TimelineState();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineState constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActorPlayerInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			TimelineActorPlayerInfo actorPlayerInfo = timelineState.GetActorPlayerInfo(name);
			objectTranslator.Push(L, actorPlayerInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActorPlayerInfoByActorPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			string actorPath = Lua.lua_tostring(L, 2);
			TimelineActorPlayerInfo actorPlayerInfoByActorPath = timelineState.GetActorPlayerInfoByActorPath(actorPath);
			objectTranslator.Push(L, actorPlayerInfoByActorPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterReceiverFromActor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			GameObject actorObject = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			timelineState.RegisterReceiverFromActor(actorObject);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EmitterReleaseEvent(IntPtr L)
	{
		try
		{
			((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EmitterReleaseEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimelineEventHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			TimelineEventData data = (TimelineEventData)objectTranslator.GetObject(L, 2, typeof(TimelineEventData));
			timelineState.TimelineEventHandle(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBindings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<TimelineAsset>(L, 2))
			{
				TimelineAsset directorBindings = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
				timelineState.SetDirectorBindings(directorBindings);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<TimelineAsset>(L, 2) && objectTranslator.Assignable<Dictionary<string, GameObject>>(L, 3))
			{
				TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
				Dictionary<string, GameObject> bindDic = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, GameObject>));
				timelineState.SetDirectorBindings(timelineAsset, bindDic);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineState.SetDirectorBindings!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReplaceActors(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<string, GameObject> actors = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 2, typeof(Dictionary<string, GameObject>));
			timelineState.ReplaceActors(actors);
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
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			string actorPath = Lua.lua_tostring(L, 2);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
			timelineState.ReplaceActor(actorPath, go);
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
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			TimelineAsset timelineAsset = (TimelineAsset)objectTranslator.GetObject(L, 2, typeof(TimelineAsset));
			Dictionary<string, GameObject> bindDic = (Dictionary<string, GameObject>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, GameObject>));
			timelineState.SetAttachEffectBindings(timelineAsset, bindDic);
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
			((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).QuickBind();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			Camera camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			timelineState.SetCamera(camera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			Camera camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			timelineState.OnSetCamera(camera);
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
			((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Play();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAll(IntPtr L)
	{
		try
		{
			((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GeneralUuid(IntPtr L)
	{
		try
		{
			int value = ((TimelineState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GeneralUuid();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_director(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.director);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followTargetDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.followTargetDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attachEffectDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.attachEffectDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineBindDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.timelineBindDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_actorPlayerInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.actorPlayerInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dynamicBindDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.dynamicBindDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineState timelineState = (TimelineState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelineState.timelineEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_director(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followTargetDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).followTargetDatas = (List<FollowTargetData>)objectTranslator.GetObject(L, 2, typeof(List<FollowTargetData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attachEffectDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).attachEffectDatas = (List<AttachEffectData>)objectTranslator.GetObject(L, 2, typeof(List<AttachEffectData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineBindDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).timelineBindDatas = (List<TimelineBindData>)objectTranslator.GetObject(L, 2, typeof(List<TimelineBindData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_actorPlayerInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).actorPlayerInfos = (List<TimelineActorPlayerInfo>)objectTranslator.GetObject(L, 2, typeof(List<TimelineActorPlayerInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dynamicBindDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).dynamicBindDatas = (List<TimelineDynamicBindData>)objectTranslator.GetObject(L, 2, typeof(List<TimelineDynamicBindData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelineState)objectTranslator.FastGetCSObj(L, 1)).timelineEventHandler = objectTranslator.GetDelegate<Action<TimelineEventData>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

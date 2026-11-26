using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayableAnimatorStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(State);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 13, 13);
		Utils.RegisterFunc(L, -3, "AddMotion", _m_AddMotion);
		Utils.RegisterFunc(L, -3, "AddClipMotion", _m_AddClipMotion);
		Utils.RegisterFunc(L, -3, "RemoveMotion", _m_RemoveMotion);
		Utils.RegisterFunc(L, -3, "AddBlendTree", _m_AddBlendTree);
		Utils.RegisterFunc(L, -3, "AddTransition", _m_AddTransition);
		Utils.RegisterFunc(L, -3, "AddExitTransition", _m_AddExitTransition);
		Utils.RegisterFunc(L, -3, "RemoveTransition", _m_RemoveTransition);
		Utils.RegisterFunc(L, -3, "MoveTransition", _m_MoveTransition);
		Utils.RegisterFunc(L, -3, "CopyData", _m_CopyData);
		Utils.RegisterFunc(L, -3, "PasteData", _m_PasteData);
		Utils.RegisterFunc(L, -2, "stateId", _g_get_stateId);
		Utils.RegisterFunc(L, -2, "stateName", _g_get_stateName);
		Utils.RegisterFunc(L, -2, "position", _g_get_position);
		Utils.RegisterFunc(L, -2, "modeType", _g_get_modeType);
		Utils.RegisterFunc(L, -2, "defaultSpeed", _g_get_defaultSpeed);
		Utils.RegisterFunc(L, -2, "speedParameterName", _g_get_speedParameterName);
		Utils.RegisterFunc(L, -2, "speedParameterActive", _g_get_speedParameterActive);
		Utils.RegisterFunc(L, -2, "motionTimeParameterName", _g_get_motionTimeParameterName);
		Utils.RegisterFunc(L, -2, "motionTimeParameterActive", _g_get_motionTimeParameterActive);
		Utils.RegisterFunc(L, -2, "footIK", _g_get_footIK);
		Utils.RegisterFunc(L, -2, "writeDefaultValues", _g_get_writeDefaultValues);
		Utils.RegisterFunc(L, -2, "motion", _g_get_motion);
		Utils.RegisterFunc(L, -2, "transitions", _g_get_transitions);
		Utils.RegisterFunc(L, -1, "stateId", _s_set_stateId);
		Utils.RegisterFunc(L, -1, "stateName", _s_set_stateName);
		Utils.RegisterFunc(L, -1, "position", _s_set_position);
		Utils.RegisterFunc(L, -1, "modeType", _s_set_modeType);
		Utils.RegisterFunc(L, -1, "defaultSpeed", _s_set_defaultSpeed);
		Utils.RegisterFunc(L, -1, "speedParameterName", _s_set_speedParameterName);
		Utils.RegisterFunc(L, -1, "speedParameterActive", _s_set_speedParameterActive);
		Utils.RegisterFunc(L, -1, "motionTimeParameterName", _s_set_motionTimeParameterName);
		Utils.RegisterFunc(L, -1, "motionTimeParameterActive", _s_set_motionTimeParameterActive);
		Utils.RegisterFunc(L, -1, "footIK", _s_set_footIK);
		Utils.RegisterFunc(L, -1, "writeDefaultValues", _s_set_writeDefaultValues);
		Utils.RegisterFunc(L, -1, "motion", _s_set_motion);
		Utils.RegisterFunc(L, -1, "transitions", _s_set_transitions);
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
			if (LuaRef.lua_gettop(L) == 3 && objectTranslator.Assignable<Vector2>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out Vector2 val);
				string stateName = Lua.lua_tostring(L, 3);
				State o = new State(val, stateName);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 11 && objectTranslator.Assignable<Vector2>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 10) && objectTranslator.Assignable<List<Transition>>(L, 11))
			{
				objectTranslator.Get(L, 2, out Vector2 val2);
				string stateName2 = Lua.lua_tostring(L, 3);
				float defaultSpeed = (float)LuaRef.lua_tonumber(L, 4);
				string speedParameterName = Lua.lua_tostring(L, 5);
				bool speedParameterActive = LuaRef.lua_toboolean(L, 6);
				string motionTimeParameterName = Lua.lua_tostring(L, 7);
				bool motionTimeParameterActive = LuaRef.lua_toboolean(L, 8);
				bool footIK = LuaRef.lua_toboolean(L, 9);
				bool writeDefaultValues = LuaRef.lua_toboolean(L, 10);
				List<Transition> transitions = (List<Transition>)objectTranslator.GetObject(L, 11, typeof(List<Transition>));
				State o2 = new State(val2, stateName2, defaultSpeed, speedParameterName, speedParameterActive, motionTimeParameterName, motionTimeParameterActive, footIK, writeDefaultValues, transitions);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.State constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion motion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion));
			state.AddMotion(motion);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddClipMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ClipMotion>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ClipMotion clipMotion = (ClipMotion)objectTranslator.GetObject(L, 2, typeof(ClipMotion));
				bool isBlendTreeChild = LuaRef.lua_toboolean(L, 3);
				state.AddClipMotion(clipMotion, isBlendTreeChild);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ClipMotion>(L, 2))
			{
				ClipMotion clipMotion2 = (ClipMotion)objectTranslator.GetObject(L, 2, typeof(ClipMotion));
				state.AddClipMotion(clipMotion2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.State.AddClipMotion!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMotion(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveMotion();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBlendTree(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BlendTree>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				BlendTree blendTree = (BlendTree)objectTranslator.GetObject(L, 2, typeof(BlendTree));
				bool isBlendTreeChild = LuaRef.lua_toboolean(L, 3);
				state.AddBlendTree(blendTree, isBlendTreeChild);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BlendTree>(L, 2))
			{
				BlendTree blendTree2 = (BlendTree)objectTranslator.GetObject(L, 2, typeof(BlendTree));
				state.AddBlendTree(blendTree2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.State.AddBlendTree!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			object to = objectTranslator.GetObject(L, 2, typeof(object));
			Transition o = state.AddTransition(to);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddExitTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			object to = objectTranslator.GetObject(L, 2, typeof(object));
			Transition o = state.AddExitTransition(to);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Transition>(L, 2))
			{
				Transition transition = (Transition)objectTranslator.GetObject(L, 2, typeof(Transition));
				state.RemoveTransition(transition);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object to = objectTranslator.GetObject(L, 2, typeof(object));
				state.RemoveTransition(to);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.State.RemoveTransition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			Transition transition = (Transition)objectTranslator.GetObject(L, 2, typeof(Transition));
			int toIndex = LuaRef.xlua_tointeger(L, 3);
			state.MoveTransition(transition, toIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State o = ((State)objectTranslator.FastGetCSObj(L, 1)).CopyData();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PasteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			UnityEngine.Object controller = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
			state.PasteData(controller);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateId(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, state.stateId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateName(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, state.stateName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, state.position);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_modeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, state.modeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultSpeed(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, state.defaultSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speedParameterName(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, state.speedParameterName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speedParameterActive(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, state.speedParameterActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_motionTimeParameterName(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, state.motionTimeParameterName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_motionTimeParameterActive(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, state.motionTimeParameterActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_footIK(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, state.footIK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_writeDefaultValues(IntPtr L)
	{
		try
		{
			State state = (State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, state.writeDefaultValues);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_motion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, state.motion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transitions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, state.transitions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateId(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stateId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateName(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stateName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			state.position = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_modeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out StateModeType v);
			state.modeType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultSpeed(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).defaultSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speedParameterName(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speedParameterName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speedParameterActive(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speedParameterActive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_motionTimeParameterName(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).motionTimeParameterName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_motionTimeParameterActive(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).motionTimeParameterActive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_footIK(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).footIK = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_writeDefaultValues(IntPtr L)
	{
		try
		{
			((State)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).writeDefaultValues = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_motion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((State)objectTranslator.FastGetCSObj(L, 1)).motion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_transitions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((State)objectTranslator.FastGetCSObj(L, 1)).transitions = (List<Transition>)objectTranslator.GetObject(L, 2, typeof(List<Transition>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

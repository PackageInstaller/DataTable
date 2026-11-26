using System;
using Azur.Gameplay.Task;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTraceInfoBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TraceInfoBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 9, 2);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "GetTaskInfoData", _m_GetTaskInfoData);
		Utils.RegisterFunc(L, -3, "CanTrace", _m_CanTrace);
		Utils.RegisterFunc(L, -3, "IsInScene", _m_IsInScene);
		Utils.RegisterFunc(L, -3, "CheckHaveRelationScene", _m_CheckHaveRelationScene);
		Utils.RegisterFunc(L, -3, "GetPosition", _m_GetPosition);
		Utils.RegisterFunc(L, -3, "GetTraceSceneText", _m_GetTraceSceneText);
		Utils.RegisterFunc(L, -3, "UpdateCondition", _m_UpdateCondition);
		Utils.RegisterFunc(L, -3, "TryGetPosition", _m_TryGetPosition);
		Utils.RegisterFunc(L, -3, "TryGetPositionLua", _m_TryGetPositionLua);
		Utils.RegisterFunc(L, -3, "CheckInteractTimeRange", _m_CheckInteractTimeRange);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -2, "TaskId", _g_get_TaskId);
		Utils.RegisterFunc(L, -2, "NodeId", _g_get_NodeId);
		Utils.RegisterFunc(L, -2, "Index", _g_get_Index);
		Utils.RegisterFunc(L, -2, "conditionLockIdx", _g_get_conditionLockIdx);
		Utils.RegisterFunc(L, -2, "limitText", _g_get_limitText);
		Utils.RegisterFunc(L, -2, "TriggerData", _g_get_TriggerData);
		Utils.RegisterFunc(L, -2, "isCondition", _g_get_isCondition);
		Utils.RegisterFunc(L, -2, "TaskTraceUpdateAction", _g_get_TaskTraceUpdateAction);
		Utils.RegisterFunc(L, -1, "TaskTraceUpdateAction", _s_set_TaskTraceUpdateAction);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Task.TraceInfoBase does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			TaskMapTriggerData triggerData = (TaskMapTriggerData)objectTranslator.GetObject(L, 5, typeof(TaskMapTriggerData));
			traceInfoBase.Init(taskId, nodeId, index, triggerData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskInfoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskInfoData taskInfoData = ((TraceInfoBase)objectTranslator.FastGetCSObj(L, 1)).GetTaskInfoData();
			objectTranslator.Push(L, taskInfoData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanTrace(IntPtr L)
	{
		try
		{
			bool value = ((TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanTrace();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInScene(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool value = traceInfoBase.IsInScene(sceneId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = traceInfoBase.IsInScene();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TraceInfoBase.IsInScene!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHaveRelationScene(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool value = traceInfoBase.CheckHaveRelationScene(sceneId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = traceInfoBase.CheckHaveRelationScene();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TraceInfoBase.CheckHaveRelationScene!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool addHeight = LuaRef.lua_toboolean(L, 2);
				int targetSceneId = LuaRef.xlua_tointeger(L, 3);
				Vector3 position = traceInfoBase.GetPosition(out var res, addHeight, targetSceneId);
				objectTranslator.PushUnityEngineVector3(L, position);
				LuaRef.lua_pushboolean(L, res);
				return 2;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool addHeight2 = LuaRef.lua_toboolean(L, 2);
				Vector3 position2 = traceInfoBase.GetPosition(out var res2, addHeight2);
				objectTranslator.PushUnityEngineVector3(L, position2);
				LuaRef.lua_pushboolean(L, res2);
				return 2;
			}
			if (num == 1)
			{
				Vector3 position3 = traceInfoBase.GetPosition(out var res3);
				objectTranslator.PushUnityEngineVector3(L, position3);
				LuaRef.lua_pushboolean(L, res3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TraceInfoBase.GetPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTraceSceneText(IntPtr L)
	{
		try
		{
			string traceSceneText = ((TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTraceSceneText();
			Lua.lua_pushstring(L, traceSceneText);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCondition(IntPtr L)
	{
		try
		{
			((TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateCondition();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			bool addHeight = LuaRef.lua_toboolean(L, 2);
			bool value = traceInfoBase.TryGetPosition(addHeight, out var pos);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, pos);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPositionLua(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool addHeight = LuaRef.lua_toboolean(L, 2);
			bool value = traceInfoBase.TryGetPositionLua(addHeight, out var x, out var y, out var z);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.lua_pushnumber(L, x);
			LuaRef.lua_pushnumber(L, y);
			LuaRef.lua_pushnumber(L, z);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckInteractTimeRange(IntPtr L)
	{
		try
		{
			bool value = ((TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckInteractTimeRange();
			LuaRef.lua_pushboolean(L, value);
			return 1;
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
			((TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TaskId(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, traceInfoBase.TaskId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NodeId(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, traceInfoBase.NodeId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Index(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, traceInfoBase.Index);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_conditionLockIdx(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, traceInfoBase.conditionLockIdx);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_limitText(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, traceInfoBase.limitText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TriggerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, traceInfoBase.TriggerData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isCondition(IntPtr L)
	{
		try
		{
			TraceInfoBase traceInfoBase = (TraceInfoBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, traceInfoBase.isCondition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TaskTraceUpdateAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoBase traceInfoBase = (TraceInfoBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, traceInfoBase.TaskTraceUpdateAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TaskTraceUpdateAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TraceInfoBase)objectTranslator.FastGetCSObj(L, 1)).TaskTraceUpdateAction = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

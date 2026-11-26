using System;
using System.Collections.Generic;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTraceInfoConditionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TraceInfoCondition);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "CanTrace", _m_CanTrace);
		Utils.RegisterFunc(L, -3, "GetConditions", _m_GetConditions);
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
				TraceInfoCondition o = new TraceInfoCondition();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TraceInfoCondition constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceInfoCondition traceInfoCondition = (TraceInfoCondition)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			TaskMapTriggerData triggerData = (TaskMapTriggerData)objectTranslator.GetObject(L, 5, typeof(TaskMapTriggerData));
			traceInfoCondition.Init(taskId, nodeId, index, triggerData);
			return 0;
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
			bool value = ((TraceInfoCondition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanTrace();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConditions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<int> conditions = ((TraceInfoCondition)objectTranslator.FastGetCSObj(L, 1)).GetConditions();
			objectTranslator.PushAny(L, conditions);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

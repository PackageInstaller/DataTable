using System;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTaskChangeStateTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(TaskChangeStateType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(TaskChangeStateType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(TaskChangeStateType), L, null, 12, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", TaskChangeStateType.None);
		Utils.RegisterObject(L, translator, -4, "TaskTraceStart", TaskChangeStateType.TaskTraceStart);
		Utils.RegisterObject(L, translator, -4, "TaskTraceChange", TaskChangeStateType.TaskTraceChange);
		Utils.RegisterObject(L, translator, -4, "TaskTraceEnd", TaskChangeStateType.TaskTraceEnd);
		Utils.RegisterObject(L, translator, -4, "TaskNodeStart", TaskChangeStateType.TaskNodeStart);
		Utils.RegisterObject(L, translator, -4, "TaskNodeChange", TaskChangeStateType.TaskNodeChange);
		Utils.RegisterObject(L, translator, -4, "TaskNodeEnd", TaskChangeStateType.TaskNodeEnd);
		Utils.RegisterObject(L, translator, -4, "TaskTargetChange", TaskChangeStateType.TaskTargetChange);
		Utils.RegisterObject(L, translator, -4, "TaskOnlyRfresh", TaskChangeStateType.TaskOnlyRfresh);
		Utils.RegisterObject(L, translator, -4, "TaskDefaultPlay", TaskChangeStateType.TaskDefaultPlay);
		Utils.RegisterObject(L, translator, -4, "NewTask", TaskChangeStateType.NewTask);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(TaskChangeStateType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, (TaskChangeStateType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskTraceStart"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskTraceStart);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskTraceChange"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskTraceChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskTraceEnd"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskTraceEnd);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskNodeStart"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskNodeStart);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskNodeChange"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskNodeChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskNodeEnd"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskNodeEnd);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskTargetChange"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskTargetChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskOnlyRfresh"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskOnlyRfresh);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskDefaultPlay"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.TaskDefaultPlay);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "NewTask"))
			{
				objectTranslator.PushAzurGameplayTaskTaskChangeStateType(L, TaskChangeStateType.NewTask);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.Task.TaskChangeStateType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.Task.TaskChangeStateType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTaskTargetChangeTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(TaskTargetChangeType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(TaskTargetChangeType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(TaskTargetChangeType), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", TaskTargetChangeType.None);
		Utils.RegisterObject(L, translator, -4, "TargetAlreadyCompleted", TaskTargetChangeType.TargetAlreadyCompleted);
		Utils.RegisterObject(L, translator, -4, "TargetCompleted", TaskTargetChangeType.TargetCompleted);
		Utils.RegisterObject(L, translator, -4, "TargetProgress", TaskTargetChangeType.TargetProgress);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(TaskTargetChangeType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayTaskTaskTargetChangeType(L, (TaskTargetChangeType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushAzurGameplayTaskTaskTargetChangeType(L, TaskTargetChangeType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TargetAlreadyCompleted"))
			{
				objectTranslator.PushAzurGameplayTaskTaskTargetChangeType(L, TaskTargetChangeType.TargetAlreadyCompleted);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TargetCompleted"))
			{
				objectTranslator.PushAzurGameplayTaskTaskTargetChangeType(L, TaskTargetChangeType.TargetCompleted);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TargetProgress"))
			{
				objectTranslator.PushAzurGameplayTaskTaskTargetChangeType(L, TaskTargetChangeType.TargetProgress);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.Task.TaskTargetChangeType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.Task.TaskTargetChangeType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Gameplay.Modules.BigWorld.Core.Enum;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayModulesBigWorldCoreEnumEStackElementTriggerTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EStackElementTriggerType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EStackElementTriggerType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EStackElementTriggerType), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", EStackElementTriggerType.None);
		Utils.RegisterObject(L, translator, -4, "ResonanceOverdrive", EStackElementTriggerType.ResonanceOverdrive);
		Utils.RegisterObject(L, translator, -4, "ResonanceDischarge", EStackElementTriggerType.ResonanceDischarge);
		Utils.RegisterObject(L, translator, -4, "NoiseOverdrive", EStackElementTriggerType.NoiseOverdrive);
		Utils.RegisterObject(L, translator, -4, "NoiseDischarge", EStackElementTriggerType.NoiseDischarge);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EStackElementTriggerType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, (EStackElementTriggerType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, EStackElementTriggerType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ResonanceOverdrive"))
			{
				objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, EStackElementTriggerType.ResonanceOverdrive);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ResonanceDischarge"))
			{
				objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, EStackElementTriggerType.ResonanceDischarge);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "NoiseOverdrive"))
			{
				objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, EStackElementTriggerType.NoiseOverdrive);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "NoiseDischarge"))
			{
				objectTranslator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(L, EStackElementTriggerType.NoiseDischarge);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

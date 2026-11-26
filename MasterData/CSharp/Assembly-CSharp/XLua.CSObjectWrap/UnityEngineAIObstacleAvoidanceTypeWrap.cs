using System;
using UnityEngine.AI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineAIObstacleAvoidanceTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ObstacleAvoidanceType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ObstacleAvoidanceType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ObstacleAvoidanceType), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "NoObstacleAvoidance", ObstacleAvoidanceType.NoObstacleAvoidance);
		Utils.RegisterObject(L, translator, -4, "LowQualityObstacleAvoidance", ObstacleAvoidanceType.LowQualityObstacleAvoidance);
		Utils.RegisterObject(L, translator, -4, "MedQualityObstacleAvoidance", ObstacleAvoidanceType.MedQualityObstacleAvoidance);
		Utils.RegisterObject(L, translator, -4, "GoodQualityObstacleAvoidance", ObstacleAvoidanceType.GoodQualityObstacleAvoidance);
		Utils.RegisterObject(L, translator, -4, "HighQualityObstacleAvoidance", ObstacleAvoidanceType.HighQualityObstacleAvoidance);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ObstacleAvoidanceType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, (ObstacleAvoidanceType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "NoObstacleAvoidance"))
			{
				objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, ObstacleAvoidanceType.NoObstacleAvoidance);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "LowQualityObstacleAvoidance"))
			{
				objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, ObstacleAvoidanceType.LowQualityObstacleAvoidance);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "MedQualityObstacleAvoidance"))
			{
				objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, ObstacleAvoidanceType.MedQualityObstacleAvoidance);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "GoodQualityObstacleAvoidance"))
			{
				objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, ObstacleAvoidanceType.GoodQualityObstacleAvoidance);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "HighQualityObstacleAvoidance"))
			{
				objectTranslator.PushUnityEngineAIObstacleAvoidanceType(L, ObstacleAvoidanceType.HighQualityObstacleAvoidance);
				break;
			}
			return Lua.luaL_error(L, "invalid string for UnityEngine.AI.ObstacleAvoidanceType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for UnityEngine.AI.ObstacleAvoidanceType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

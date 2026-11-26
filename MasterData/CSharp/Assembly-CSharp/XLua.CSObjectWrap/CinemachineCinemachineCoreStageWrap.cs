using System;
using Cinemachine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineCoreStageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(CinemachineCore.Stage), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(CinemachineCore.Stage), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(CinemachineCore.Stage), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Body", CinemachineCore.Stage.Body);
		Utils.RegisterObject(L, translator, -4, "Aim", CinemachineCore.Stage.Aim);
		Utils.RegisterObject(L, translator, -4, "Noise", CinemachineCore.Stage.Noise);
		Utils.RegisterObject(L, translator, -4, "Finalize", CinemachineCore.Stage.Finalize);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(CinemachineCore.Stage), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushCinemachineCinemachineCoreStage(L, (CinemachineCore.Stage)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Body"))
			{
				objectTranslator.PushCinemachineCinemachineCoreStage(L, CinemachineCore.Stage.Body);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Aim"))
			{
				objectTranslator.PushCinemachineCinemachineCoreStage(L, CinemachineCore.Stage.Aim);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Noise"))
			{
				objectTranslator.PushCinemachineCinemachineCoreStage(L, CinemachineCore.Stage.Noise);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Finalize"))
			{
				objectTranslator.PushCinemachineCinemachineCoreStage(L, CinemachineCore.Stage.Finalize);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Cinemachine.CinemachineCore.Stage!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Cinemachine.CinemachineCore.Stage! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

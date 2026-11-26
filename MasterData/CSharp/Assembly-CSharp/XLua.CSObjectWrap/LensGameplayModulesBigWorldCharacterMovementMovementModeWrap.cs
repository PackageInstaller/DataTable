using System;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldCharacterMovementMovementModeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(MovementMode), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(MovementMode), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(MovementMode), L, null, 9, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", MovementMode.None);
		Utils.RegisterObject(L, translator, -4, "Walking", MovementMode.Walking);
		Utils.RegisterObject(L, translator, -4, "JumpFalling", MovementMode.JumpFalling);
		Utils.RegisterObject(L, translator, -4, "Falling", MovementMode.Falling);
		Utils.RegisterObject(L, translator, -4, "Swimming", MovementMode.Swimming);
		Utils.RegisterObject(L, translator, -4, "Flying", MovementMode.Flying);
		Utils.RegisterObject(L, translator, -4, "Skill", MovementMode.Skill);
		Utils.RegisterObject(L, translator, -4, "Custom", MovementMode.Custom);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(MovementMode), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, (MovementMode)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Walking"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Walking);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "JumpFalling"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.JumpFalling);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Falling"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Falling);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Swimming"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Swimming);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Flying"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Flying);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Skill"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Skill);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Custom"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode(L, MovementMode.Custom);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

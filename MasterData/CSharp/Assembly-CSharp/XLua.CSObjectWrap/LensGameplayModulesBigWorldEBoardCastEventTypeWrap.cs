using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEBoardCastEventTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EBoardCastEventType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EBoardCastEventType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EBoardCastEventType), L, null, 13, 0, 0);
		Utils.RegisterObject(L, translator, -4, "PetSkillFire", EBoardCastEventType.PetSkillFire);
		Utils.RegisterObject(L, translator, -4, "CastSkill", EBoardCastEventType.CastSkill);
		Utils.RegisterObject(L, translator, -4, "PetSkillHit", EBoardCastEventType.PetSkillHit);
		Utils.RegisterObject(L, translator, -4, "PlayerCommandSkillTake", EBoardCastEventType.PlayerCommandSkillTake);
		Utils.RegisterObject(L, translator, -4, "PlayerHomeSkillEffect", EBoardCastEventType.PlayerHomeSkillEffect);
		Utils.RegisterObject(L, translator, -4, "SetBehaviorTreeBlackValue", EBoardCastEventType.SetBehaviorTreeBlackValue);
		Utils.RegisterObject(L, translator, -4, "OnSkillEnd", EBoardCastEventType.OnSkillEnd);
		Utils.RegisterObject(L, translator, -4, "OnDeadBehaviourStart", EBoardCastEventType.OnDeadBehaviourStart);
		Utils.RegisterObject(L, translator, -4, "OnDeadBehaviourEnd", EBoardCastEventType.OnDeadBehaviourEnd);
		Utils.RegisterObject(L, translator, -4, "TriggerElementSKillFrame", EBoardCastEventType.TriggerElementSKillFrame);
		Utils.RegisterObject(L, translator, -4, "TriggerSystemFlyMsg", EBoardCastEventType.TriggerSystemFlyMsg);
		Utils.RegisterObject(L, translator, -4, "TriggerDungeonMsg", EBoardCastEventType.TriggerDungeonMsg);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EBoardCastEventType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, (EBoardCastEventType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "PetSkillFire"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.PetSkillFire);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CastSkill"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.CastSkill);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PetSkillHit"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.PetSkillHit);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PlayerCommandSkillTake"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.PlayerCommandSkillTake);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PlayerHomeSkillEffect"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.PlayerHomeSkillEffect);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SetBehaviorTreeBlackValue"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.SetBehaviorTreeBlackValue);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "OnSkillEnd"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.OnSkillEnd);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "OnDeadBehaviourStart"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.OnDeadBehaviourStart);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "OnDeadBehaviourEnd"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.OnDeadBehaviourEnd);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TriggerElementSKillFrame"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.TriggerElementSKillFrame);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TriggerSystemFlyMsg"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.TriggerSystemFlyMsg);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TriggerDungeonMsg"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEBoardCastEventType(L, EBoardCastEventType.TriggerDungeonMsg);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

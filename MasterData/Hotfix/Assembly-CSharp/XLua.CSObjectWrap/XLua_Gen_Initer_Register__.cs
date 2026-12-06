using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.WorldModule;

namespace XLua.CSObjectWrap;

public class XLua_Gen_Initer_Register__
{
	private static void wrapInit0(LuaEnv luaenv, ObjectTranslator translator)
	{
		translator.DelayWrapLoader(typeof(GameLogic.GameModules.WorldModule.LuaConfig), GameLogicGameModulesWorldModuleLuaConfigWrap.__Register);
		translator.DelayWrapLoader(typeof(WorldTrigger), WorldTriggerWrap.__Register);
		translator.DelayWrapLoader(typeof(GameLogic.GameModules.CombatModule.LuaConfig), GameLogicGameModulesCombatModuleLuaConfigWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombatManager), GameLogicGameModulesCombatModuleDCombatManagerWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombater), GameLogicGameModulesCombatModuleDCombaterWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterState), GameLogicGameModulesCombatModuleDCombaterStateWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateThink), GameLogicGameModulesCombatModuleDCombaterStateThinkWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateMove), GameLogicGameModulesCombatModuleDCombaterStateMoveWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateAttack), GameLogicGameModulesCombatModuleDCombaterStateAttackWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateHit), GameLogicGameModulesCombatModuleDCombaterStateHitWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateStatus), GameLogicGameModulesCombatModuleDCombaterStateStatusWrap.__Register);
		translator.DelayWrapLoader(typeof(DCombaterStateFail), GameLogicGameModulesCombatModuleDCombaterStateFailWrap.__Register);
	}

	private static void Init(LuaEnv luaenv, ObjectTranslator translator)
	{
		wrapInit0(luaenv, translator);
	}

	static XLua_Gen_Initer_Register__()
	{
		LuaEnv.AddIniter(Init);
	}
}

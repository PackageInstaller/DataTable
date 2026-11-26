using Azur.Gameplay.Table;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public static class CombatNumericalCalculationEnv
{
	private static bool s_initialized;

	public static void Initialize()
	{
		if (!s_initialized)
		{
			s_initialized = true;
			CombatNumericalCalculationUtility.SnapshotPropertyManager = new CombatNumericalCalculation_SnapshotPropertyManager();
			CombatNumericalCalculationUtility.BattleConfigManager = new CombatNumericalCalculation_BattleConfigManager();
			CombatNumericalCalculationUtility.ElementFormulaConfig = new CombatNumericalCalculation_ElementFormulaConfig();
			CombatNumericalCalculationUtility.DPSRecordManager = new CombatNumericalCalculation_DPSRecordManager();
			CombatNumericalCalculationUtility.WorldModeProvider = new CombatNumericalCalculation_WorldModeProvider();
			CombatNumericalCalculationUtility.GlobalParamProvider = new CombatNumericalCalculation_GlobalParamProvider();
			CombatNumericalCalculationUtility.TableDataProvider = new CombatNumericalCalculation_TableDataProvider();
			CombatNumericalCalculationUtility.ExternalServices = new CombatNumericalCalculation_ExternalServices();
			CombatNumericalCalculationUtility.MASTERY_CONSTANT = TDGameTable.GetDataByDefaultFloat("MASTERY_CONSTANT", 1f);
			CombatNumericalCalculationUtility.MASTERY_CONSTANT_1 = TDGameTable.GetDataByDefaultFloat("MASTERY_CONSTANT_1", 1f);
			CombatNumericalCalculationUtility.ATK = 1;
			CombatNumericalCalculationUtility.DEF = 3;
			CombatNumericalCalculationUtility.MDEF = 4;
			CombatNumericalCalculationUtility.PIERCING = 107;
			CombatNumericalCalculationUtility.MPIERCING = 108;
			CombatNumericalCalculationUtility.PERPIERCING = 29;
			CombatNumericalCalculationUtility.PERMPIERCING = 30;
			CombatNumericalCalculationUtility.CRI = 7;
			CombatNumericalCalculationUtility.CRI_DMG = 8;
			CombatNumericalCalculationUtility.CRI_DEFENSE = 102;
			CombatNumericalCalculationUtility.CRI_SUFFERDMGDOWN = 101;
			CombatNumericalCalculationUtility.SHOOT_DMGUP = 21;
			CombatNumericalCalculationUtility.SUFFER_DMGDOWN = 22;
			CombatNumericalCalculationUtility.SHOOT_HEALUP = 23;
			CombatNumericalCalculationUtility.SUFFER_HEALUP = 24;
			CombatNumericalCalculationUtility.PHYSICAL_SHOOTDMGUP = 25;
			CombatNumericalCalculationUtility.PHYSICAL_SUFFERDMGDOWN = 26;
			CombatNumericalCalculationUtility.MAGIC_SHOOTDMGDUP = 27;
			CombatNumericalCalculationUtility.MAGIC_SUFFERDMGDOWN = 28;
			CombatNumericalCalculationUtility.NORMAL_SHOOTDMGUP = 51;
			CombatNumericalCalculationUtility.NORMAL_DEFENSE = 61;
			CombatNumericalCalculationUtility.WP_BREAK_DMGUP = 221;
			CombatNumericalCalculationUtility.WP_BREAK_DIRECT_DMGUP = 234;
			CombatNumericalCalculationUtility.WDM_MIN = 215;
			CombatNumericalCalculationUtility.WDM_MAX = 216;
			CombatNumericalCalculationUtility.WDM_NORMAL = 205;
			CombatNumericalCalculationUtility.WDM_PHYSICAL = 202;
			CombatNumericalCalculationUtility.WDM_MAGIC = 203;
			CombatNumericalCalculationUtility.WDM_TAG_HEAVYATTACK = 222;
			CombatNumericalCalculationUtility.SHIELD = 111;
			CombatNumericalCalculationUtility.REBOUND = 32;
			CombatNumericalCalculationUtility.LEECH = 31;
			CombatNumericalCalculationUtility.MASTERY = 229;
			CombatNumericalCalculationUtility.ATTACK_SHOOTDMGUP = 125;
			CombatNumericalCalculationUtility.ATTACK_SUFFERDMGDOWN = 126;
			CombatNumericalCalculationUtility.CHARGEDATTACK_SHOOTDMGUP = 127;
			CombatNumericalCalculationUtility.CHARGEDATTACK_SUFFERDMGDOWN = 128;
			CombatNumericalCalculationUtility.SKILL_SHOOTDMGUP = 129;
			CombatNumericalCalculationUtility.SKILL_SUFFERDMGDOWN = 130;
			CombatNumericalCalculationUtility.AERIALATTACK_SHOOTDMGUP = 131;
			CombatNumericalCalculationUtility.AERIALATTACK_SUFFERDMGDOWN = 132;
			CombatNumericalCalculationUtility.ULTRAATTACK_SHOOTDMGUP = 133;
			CombatNumericalCalculationUtility.ULTRAATTACK_SUFFERDMGDOWN = 134;
			CombatNumericalCalculationUtility.BREAK_VALUE = 230;
			CombatNumericalCalculationUtility.MASTERY_INC = 231;
			CombatNumericalCalculationUtility.RESTRAINT_DAMAGE_RATE = 232;
			CombatNumericalCalculationUtility.BE_RESTRAINT_DAMAGE_RATE = 233;
			CombatNumericalCalculationUtility.INTERRUPTION_LEVEL = 113;
			CombatNumericalCalculationUtility.DamageType_Real = 6;
			CombatNumericalCalculationUtility.DamageType_Dummy = 13;
			CombatNumericalCalculationUtility.DamageType_Heal = 5;
			CombatNumericalCalculationUtility.DamageType_Weakness = 8;
			CombatNumericalCalculationUtility.DamageType_Shield = 11;
			CombatNumericalCalculationUtility.DamageType_StackOverLimit = 10;
			CombatNumericalCalculationUtility.DamageType_RangePhysical = 2;
			CombatNumericalCalculationUtility.CampType_Player = 2;
			CombatNumericalCalculationUtility.CampType_Monster = 1;
			CombatNumericalCalculationUtility.ETrigger_BeforeCriticalDamage = 25;
			CombatNumericalCalculationUtility.ETrigger_AttackHpIndexChange = 38;
			CombatNumericalCalculationUtility.ETrigger_MonsterHpIndexChange = 37;
			CombatNumericalCalculationUtility.SKT_NormalAttack = 1;
			CombatNumericalCalculationUtility.SKT_WhackAttack = 2;
			CombatNumericalCalculationUtility.SKT_NormalSkill = 3;
			CombatNumericalCalculationUtility.SKT_PetNormalSkill = 13;
			CombatNumericalCalculationUtility.SKT_PetUltraSkill = 14;
			CombatNumericalCalculationUtility.SKT_AerialAttack = 9;
			CombatNumericalCalculationUtility.SKT_UltraSkill = 4;
			CombatNumericalCalculationUtility.SEV_ROGUE_CURRENCY = -17;
			CombatNumericalCalculationUtility.SEV_STACKELEMENT_CONSUME = -20;
			CombatNumericalCalculationUtility.SEV_HERO_GRADE = -19;
			CombatNumericalCalculationUtility.SEV_ROGUE_CURRENCY = -17;
			CombatNumericalCalculationUtility.SEV_BLOOD_DECAY = -23;
			CombatNumericalCalculationUtility.SEV_OVER_HEAL = -18;
			CombatNumericalCalculationUtility.SEV_CURRENT_TOTAL_HEALTH = -21;
			CombatNumericalCalculationUtility.SEV_TOTAL_MAX_HEALTH = -22;
			CombatNumericalCalculationUtility.SEV_LINK_SKILL_DMG = -24;
			CombatNumericalCalculationUtility.PET_COMBOBREAK_THRESHOLD_FORMULA = Macro.PET_COMBOBREAK_THRESHOLD_FORMULA;
			CombatNumericalCalculationUtility.DamageMinimun_SpecialMinimunValue = 1;
			CombatNumericalCalculationUtility.ETag_TriggerAccumulatedHit = 201;
			CombatNumericalCalculationUtility.ETag_System = 10000;
			CombatNumericalCalculationUtility.SkillVerifyType_SkillVerifyTypeElem = 2;
			int[] array = new int[8] { 103, 104, 106, 107, 108, 109, 40011001, 40011002 };
			for (int i = 0; i < array.Length; i++)
			{
				CombatNumericalCalculationUtility.AddBlockFormulaId(array[i]);
			}
		}
	}

	public static void Shutdown()
	{
		if (s_initialized)
		{
			s_initialized = false;
			CombatNumericalCalculationUtility.SnapshotPropertyManager = null;
			CombatNumericalCalculationUtility.BattleConfigManager = null;
			CombatNumericalCalculationUtility.ElementFormulaConfig = null;
			CombatNumericalCalculationUtility.DPSRecordManager = null;
			CombatNumericalCalculationUtility.WorldModeProvider = null;
			CombatNumericalCalculationUtility.GlobalParamProvider = null;
			CombatNumericalCalculationUtility.TableDataProvider = null;
			CombatNumericalCalculationUtility.ExternalServices = null;
			CombatNumericalCalculationUtility.ClearBlockFormulaId();
		}
	}
}

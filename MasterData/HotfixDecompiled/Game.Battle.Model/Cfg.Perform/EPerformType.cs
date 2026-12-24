namespace Cfg.Perform
{
	public enum EPerformType
	{
		[OriginalName("EPerformType_Nan")]
		Nan = 0,
		[OriginalName("EPerformType_BattleBegin")]
		BattleBegin = 1,
		[OriginalName("EPerformType_BattleBeginPVP")]
		BattleBeginPvp = 2,
		[OriginalName("EPerformType_Turn")]
		Turn = 3,
		[OriginalName("EPerformType_VictorySummary")]
		VictorySummary = 4,
		[OriginalName("EPerformType_KillSummary")]
		KillSummary = 5,
		[OriginalName("EPerformType_NormalAttack")]
		NormalAttack = 6,
		[OriginalName("EPerformType_ChargedAttack")]
		ChargedAttack = 7,
		[OriginalName("EPerformType_NormalChange")]
		NormalChange = 8,
		[OriginalName("EPerformType_NormalSupport")]
		NormalSupport = 9,
		[OriginalName("EPerformType_ChangeSkill_A")]
		ChangeSkillA = 10,
		[OriginalName("EPerformType_SupportSkill_A")]
		SupportSkillA = 11,
		[OriginalName("EPerformType_Against")]
		Against = 12,
		[OriginalName("EPerformType_Skill_A")]
		SkillA = 13,
		[OriginalName("EPerformType_SuperSkill_A")]
		SuperSkillA = 14,
		[OriginalName("EPerformType_Skill_B")]
		SkillB = 15,
		[OriginalName("EPerformType_SuperSkill_B")]
		SuperSkillB = 16,
		[OriginalName("EPerformType_Skill_C")]
		SkillC = 17,
		[OriginalName("EPerformType_SuperSkill_C")]
		SuperSkillC = 18,
		[OriginalName("EPerformType_Skill_D")]
		SkillD = 19,
		[OriginalName("EPerformType_SuperSkill_D")]
		SuperSkillD = 20,
		[OriginalName("EPerformType_ChangeSkill_B")]
		ChangeSkillB = 21,
		[OriginalName("EPerformType_SupportSkill_B")]
		SupportSkillB = 22,
		[OriginalName("EPerformType_Aoyi_A_Next")]
		AoyiANext = 23,
		[OriginalName("EPerformType_Aoyi_B_Next")]
		AoyiBNext = 24,
		[OriginalName("EPerformType_Aoyi_A")]
		AoyiA = 25,
		[OriginalName("EPerformType_SuperAoyi_A")]
		SuperAoyiA = 26,
		[OriginalName("EPerformType_Aoyi_B")]
		AoyiB = 27,
		[OriginalName("EPerformType_SuperAoyi_B")]
		SuperAoyiB = 28,
		[OriginalName("EPerformType_QuickGetUp")]
		QuickGetUp = 29,
		[OriginalName("EPerformType_BreakSkill")]
		BreakSkill = 30,
		[OriginalName("EPerformType_AgainstSkill")]
		AgainstSkill = 31,
		[OriginalName("EPerformType_BreakDef_Hit_P")]
		BreakDefHitP = 32,
		[OriginalName("EPerformType_SuperBreakDef_Hit_P")]
		SuperBreakDefHitP = 33,
		[OriginalName("EPerformType_StopCombo")]
		StopCombo = 34,
		[OriginalName("EPerformType_RoundBegin")]
		RoundBegin = 35,
		[OriginalName("EPerformType_RoundBegin_Hit")]
		RoundBeginHit = 36,
		[OriginalName("EPerformType_ExitSPRound")]
		ExitSpround = 37,
		[OriginalName("EPerformType_ExitSPRound_Hit")]
		ExitSproundHit = 38,
		[OriginalName("EPerformType_HitSysA")]
		HitSysA = 39,
		[OriginalName("EPerformType_HitSysB")]
		HitSysB = 40,
		[OriginalName("EPerformType_HitSysC")]
		HitSysC = 41,
		[OriginalName("EPerformType_EnemyBackUp")]
		EnemyBackUp = 42,
		[OriginalName("EPerformType_SuperCounterA")]
		SuperCounterA = 44,
		[OriginalName("EPerformType_SuperCounterB")]
		SuperCounterB = 46,
		[OriginalName("EPerformType_DefenceA")]
		DefenceA = 47,
		[OriginalName("EPerformType_DefenceB")]
		DefenceB = 48,
		[OriginalName("EPerformType_DefenceC")]
		DefenceC = 49,
		[OriginalName("EPerformType_DefenceD")]
		DefenceD = 50,
		[OriginalName("EPerformType_BonusPerformA")]
		BonusPerformA = 51,
		[OriginalName("EPerformType_SupportSkill_C")]
		SupportSkillC = 52,
		[OriginalName("EPerformType_SupportSkill_D")]
		SupportSkillD = 53,
		[OriginalName("EPerformType_ExtraAoyi_A")]
		ExtraAoyiA = 54,
		[OriginalName("EPerformType_ExtraAoyi_B")]
		ExtraAoyiB = 68,
		[OriginalName("EPerformType_CounterAoyi_A")]
		CounterAoyiA = 55,
		[OriginalName("EPerformType_CounterAoyi_B")]
		CounterAoyiB = 69,
		[OriginalName("EPerformType_BuffAoyi_A")]
		BuffAoyiA = 56,
		[OriginalName("EPerformType_CounterA")]
		CounterA = 43,
		[OriginalName("EPerformType_CounterB")]
		CounterB = 45,
		[OriginalName("EPerformType_ExtraSupport_A")]
		ExtraSupportA = 57,
		[OriginalName("EPerformType_ExtraSupport_B")]
		ExtraSupportB = 58,
		[OriginalName("EPerformType_ExtraSupport_C")]
		ExtraSupportC = 59,
		[OriginalName("EPerformType_ExtraSupport_D")]
		ExtraSupportD = 60,
		[OriginalName("EPerformType_ExtraSupport_E")]
		ExtraSupportE = 61,
		[OriginalName("EPerformType_ExtraAttackSkill_A")]
		ExtraAttackSkillA = 62,
		[OriginalName("EPerformType_ExtraAttackSkill_B")]
		ExtraAttackSkillB = 63,
		[OriginalName("EPerformType_ExtraAttackSkill_C")]
		ExtraAttackSkillC = 64,
		[OriginalName("EPerformType_ExtraAttackSkill_D")]
		ExtraAttackSkillD = 65,
		[OriginalName("EPerformType_ExtraAttackSkill_E")]
		ExtraAttackSkillE = 66,
		[OriginalName("EPerformType_ExtraAttackSkill_F")]
		ExtraAttackSkillF = 67
	}
}

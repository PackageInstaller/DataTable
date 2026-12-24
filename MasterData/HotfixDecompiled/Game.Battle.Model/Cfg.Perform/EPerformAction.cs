namespace Cfg.Perform
{
	public enum EPerformAction
	{
		[OriginalName("EPerformAction_Nan")]
		Nan = 0,
		[OriginalName("EPerformAction_BattleBegin")]
		BattleBegin = 1,
		[OriginalName("EPerformAction_Turn")]
		Turn = 2,
		[OriginalName("EPerformAction_VictorySummary")]
		VictorySummary = 3,
		[OriginalName("EPerformAction_KillSummary")]
		KillSummary = 4,
		[OriginalName("EPerformAction_NormalAttack")]
		NormalAttack = 5,
		[OriginalName("EPerformAction_SuperAttack")]
		SuperAttack = 6,
		[OriginalName("EPerformAction_NormalChange")]
		NormalChange = 7,
		[OriginalName("EPerformAction_NormalSupport")]
		NormalSupport = 8,
		[OriginalName("EPerformAction_ChangeSkill_A")]
		ChangeSkillA = 9,
		[OriginalName("EPerformAction_SupportSkill_A")]
		SupportSkillA = 10,
		[OriginalName("EPerformAction_Against")]
		Against = 11,
		[OriginalName("EPerformAction_Skill_A")]
		SkillA = 12,
		[OriginalName("EPerformAction_SuperSkill_A")]
		SuperSkillA = 13,
		[OriginalName("EPerformAction_Skill_B")]
		SkillB = 14,
		[OriginalName("EPerformAction_SuperSkill_B")]
		SuperSkillB = 15,
		[OriginalName("EPerformAction_Skill_C")]
		SkillC = 16,
		[OriginalName("EPerformAction_SuperSkill_C")]
		SuperSkillC = 17,
		[OriginalName("EPerformAction_Skill_D")]
		SkillD = 18,
		[OriginalName("EPerformAction_SuperSkill_D")]
		SuperSkillD = 19,
		[OriginalName("EPerformAction_ChangeSkill_B")]
		ChangeSkillB = 20,
		[OriginalName("EPerformAction_SupportSkill_B")]
		SupportSkillB = 21,
		[OriginalName("EPerformAction_SupportSkill_C")]
		SupportSkillC = 100,
		[OriginalName("EPerformAction_SupportSkill_D")]
		SupportSkillD = 102,
		[OriginalName("EPerformAction_Aoyi_A_Next")]
		AoyiANext = 22,
		[OriginalName("EPerformAction_Aoyi_B_Next")]
		AoyiBNext = 23,
		[OriginalName("EPerformAction_Aoyi_A")]
		AoyiA = 24,
		[OriginalName("EPerformAction_SuperAoyi_A")]
		SuperAoyiA = 25,
		[OriginalName("EPerformAction_Aoyi_B")]
		AoyiB = 26,
		[OriginalName("EPerformAction_SuperAoyi_B")]
		SuperAoyiB = 27,
		[OriginalName("EPerformAction_ExtraAoyi_A")]
		ExtraAoyiA = 103,
		[OriginalName("EPerformAction_ExtraAoyi_B")]
		ExtraAoyiB = 123,
		[OriginalName("EPerformAction_CounterAoyi_A")]
		CounterAoyiA = 104,
		[OriginalName("EPerformAction_CounterAoyi_B")]
		CounterAoyiB = 122,
		[OriginalName("EPerformAction_BuffAoyi_A")]
		BuffAoyiA = 105,
		[OriginalName("EPerformAction_ExtraSupport_A")]
		ExtraSupportA = 106,
		[OriginalName("EPerformAction_ExtraSupport_B")]
		ExtraSupportB = 107,
		[OriginalName("EPerformAction_ExtraSupport_C")]
		ExtraSupportC = 108,
		[OriginalName("EPerformAction_ExtraSupport_D")]
		ExtraSupportD = 109,
		[OriginalName("EPerformAction_ExtraSupport_E")]
		ExtraSupportE = 110,
		[OriginalName("EPerformAction_ExtraAttackSkill_A")]
		ExtraAttackSkillA = 111,
		[OriginalName("EPerformAction_ExtraAttackSkill_B")]
		ExtraAttackSkillB = 112,
		[OriginalName("EPerformAction_ExtraAttackSkill_C")]
		ExtraAttackSkillC = 113,
		[OriginalName("EPerformAction_ExtraAttackSkill_D")]
		ExtraAttackSkillD = 114,
		[OriginalName("EPerformAction_ExtraAttackSkill_E")]
		ExtraAttackSkillE = 115,
		[OriginalName("EPerformAction_ExtraAttackSkill_F")]
		ExtraAttackSkillF = 116,
		[OriginalName("EPerformAction_Turn_Hit")]
		TurnHit = 28,
		[OriginalName("EPerformAction_VictorySummary_Hit")]
		VictorySummaryHit = 29,
		[OriginalName("EPerformAction_KillSummary_Hit")]
		KillSummaryHit = 30,
		[OriginalName("EPerformAction_NormalAttack_Hit")]
		NormalAttackHit = 31,
		[OriginalName("EPerformAction_ChargedAttack_Hit")]
		ChargedAttackHit = 32,
		[OriginalName("EPerformAction_NormalChange_Hit")]
		NormalChangeHit = 33,
		[OriginalName("EPerformAction_NormalSupport_Hit")]
		NormalSupportHit = 34,
		[OriginalName("EPerformAction_ChangeSkill_A_Hit")]
		ChangeSkillAHit = 35,
		[OriginalName("EPerformAction_SupportSkill_A_Hit")]
		SupportSkillAHit = 36,
		[OriginalName("EPerformAction_Against_Hit")]
		AgainstHit = 37,
		[OriginalName("EPerformAction_Skill_A_Hit")]
		SkillAHit = 38,
		[OriginalName("EPerformAction_SuperSkill_A_Hit")]
		SuperSkillAHit = 39,
		[OriginalName("EPerformAction_Skill_B_Hit")]
		SkillBHit = 40,
		[OriginalName("EPerformAction_SuperSkill_B_Hit")]
		SuperSkillBHit = 41,
		[OriginalName("EPerformAction_Skill_C_Hit")]
		SkillCHit = 42,
		[OriginalName("EPerformAction_SuperSkill_C_Hit")]
		SuperSkillCHit = 43,
		[OriginalName("EPerformAction_Skill_D_Hit")]
		SkillDHit = 44,
		[OriginalName("EPerformAction_SuperSkill_D_Hit")]
		SuperSkillDHit = 45,
		[OriginalName("EPerformAction_ChangeSkill_B_Hit")]
		ChangeSkillBHit = 46,
		[OriginalName("EPerformAction_SupportSkill_B_Hit")]
		SupportSkillBHit = 47,
		[OriginalName("EPerformAction_SupportSkill_C_Hit")]
		SupportSkillCHit = 101,
		[OriginalName("EPerformAction_Aoyi_A_Next_Hit")]
		AoyiANextHit = 48,
		[OriginalName("EPerformAction_Aoyi_B_Next_Hit")]
		AoyiBNextHit = 49,
		[OriginalName("EPerformAction_Aoyi_A_Hit")]
		AoyiAHit = 50,
		[OriginalName("EPerformAction_SuperAoyi_A_Hit")]
		SuperAoyiAHit = 51,
		[OriginalName("EPerformAction_Aoyi_B_Hit")]
		AoyiBHit = 52,
		[OriginalName("EPerformAction_SuperAoyi_B_Hit")]
		SuperAoyiBHit = 53,
		[OriginalName("EPerformAction_QuickGetUp")]
		QuickGetUp = 54,
		[OriginalName("EPerformAction_BattleBegin_Hit")]
		BattleBeginHit = 55,
		[OriginalName("EPerformAction_BreakSkill")]
		BreakSkill = 56,
		[OriginalName("EPerformAction_AgainstSkill")]
		AgainstSkill = 57,
		[OriginalName("EPerformAction_BreakSkill_Hit")]
		BreakSkillHit = 58,
		[OriginalName("EPerformAction_AgainstSkill_Hit")]
		AgainstSkillHit = 59,
		[OriginalName("EPerformAction_StopCombo")]
		StopCombo = 60,
		[OriginalName("EPerformAction_RoundBegin")]
		RoundBegin = 61,
		[OriginalName("EPerformAction_RoundBegin_Hit")]
		RoundBeginHit = 62,
		[OriginalName("EPerformAction_ExitSPRound")]
		ExitSpround = 63,
		[OriginalName("EPerformAction_ExitSPRound_Hit")]
		ExitSproundHit = 64,
		[OriginalName("EPerformAction_HitSysA")]
		HitSysA = 65,
		[OriginalName("EPerformAction_HitSysB")]
		HitSysB = 66,
		[OriginalName("EPerformAction_HitSysC")]
		HitSysC = 67,
		[OriginalName("EPerformAction_BattleBeginPVP")]
		BattleBeginPvp = 68,
		[OriginalName("EPerformAction_BattleBeginPVP_Hit")]
		BattleBeginPvpHit = 69,
		[OriginalName("EPerformAction_QiHaiAoyi_Hit1")]
		QiHaiAoyiHit1 = 70,
		[OriginalName("EPerformAction_QiHaiAoyi_Hit2")]
		QiHaiAoyiHit2 = 71,
		[OriginalName("EPerformAction_ShanBaoAoyi_Hit")]
		ShanBaoAoyiHit = 72,
		[OriginalName("EPerformAction_EnemyBackUp")]
		EnemyBackUp = 73,
		[OriginalName("EPerformAction_QiHaiSkill_Hit1")]
		QiHaiSkillHit1 = 74,
		[OriginalName("EPerformAction_BattleBackUp")]
		BattleBackUp = 75,
		[OriginalName("EPerformAction_BattleCrashUp")]
		BattleCrashUp = 76,
		[OriginalName("EPerformAction_TDStoryA")]
		TdstoryA = 77,
		[OriginalName("EPerformAction_LuLuAoyi_Hit1")]
		LuLuAoyiHit1 = 78,
		[OriginalName("EPerformAction_TDStoryB")]
		TdstoryB = 79,
		[OriginalName("EPerformAction_TFStoryA")]
		TfstoryA = 80,
		[OriginalName("EPerformAction_TFStoryB")]
		TfstoryB = 81,
		[OriginalName("EPerformAction_CounterA")]
		CounterA = 82,
		[OriginalName("EPerformAction_SuperCounterA")]
		SuperCounterA = 83,
		[OriginalName("EPerformAction_CounterB")]
		CounterB = 84,
		[OriginalName("EPerformAction_SuperCounterB")]
		SuperCounterB = 85,
		[OriginalName("EPerformAction_CounterA_Hit")]
		CounterAHit = 86,
		[OriginalName("EPerformAction_SuperCounterA_Hit")]
		SuperCounterAHit = 87,
		[OriginalName("EPerformAction_CounterB_Hit")]
		CounterBHit = 88,
		[OriginalName("EPerformAction_SuperCounterB_Hit")]
		SuperCounterBHit = 89,
		[OriginalName("EPerformAction_OpenPerformEnd")]
		OpenPerformEnd = 90,
		[OriginalName("EPerformAction_DefenceA")]
		DefenceA = 91,
		[OriginalName("EPerformAction_DefenceB")]
		DefenceB = 92,
		[OriginalName("EPerformAction_DefenceC")]
		DefenceC = 93,
		[OriginalName("EPerformAction_DefenceD")]
		DefenceD = 94,
		[OriginalName("EPerformAction_BonusPerformA")]
		BonusPerformA = 95,
		[OriginalName("EPerformAction_ForceIdle")]
		ForceIdle = 96,
		[OriginalName("EPerformAction_VictorySummary_BattleBackUp")]
		VictorySummaryBattleBackUp = 97,
		[OriginalName("EPerformAction_VictorySummary_BattleCrashUp")]
		VictorySummaryBattleCrashUp = 98,
		[OriginalName("EPerformAction_DALQTEFAIL")]
		Dalqtefail = 99,
		[OriginalName("EPerformAction_DALHurtParry")]
		DalhurtParry = 117,
		[OriginalName("EPerformAction_TFAoyi_EnemyBackup")]
		TfaoyiEnemyBackup = 118,
		[OriginalName("EPerformAction_QiHaiSkill_Hit2")]
		QiHaiSkillHit2 = 119,
		[OriginalName("EPerformAction_ZaoDaoJiSkill_Hit1")]
		ZaoDaoJiSkillHit1 = 120,
		[OriginalName("EPerformAction_ZheYuanSkill_Hit1")]
		ZheYuanSkillHit1 = 121
	}
}

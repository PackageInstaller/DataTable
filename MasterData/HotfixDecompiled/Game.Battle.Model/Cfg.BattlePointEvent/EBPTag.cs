namespace Cfg.BattlePointEvent
{
	public enum EBPTag
	{
		[OriginalName("EBPTag_Update")]
		Update = 0,
		[OriginalName("EBPTag_Parry")]
		Parry = 1,
		[OriginalName("EBPTag_Hurt")]
		Hurt = 2,
		[OriginalName("EBPTag_Block")]
		Block = 3,
		[OriginalName("EBPTag_Float")]
		Float = 4,
		[OriginalName("EBPTag_Dodge")]
		Dodge = 5,
		[OriginalName("EBPTag_QTEBegin")]
		Qtebegin = 6,
		[OriginalName("EBPTag_QTEEnd")]
		Qteend = 7,
		[OriginalName("EBPTag_BreakDefence")]
		BreakDefence = 8,
		[OriginalName("EBPTag_BackAction")]
		BackAction = 9,
		[OriginalName("EBPTag_Attack")]
		Attack = 10,
		[OriginalName("EBPTag_SuperSkill")]
		SuperSkill = 11,
		[OriginalName("EBPTag_BeHit")]
		BeHit = 12,
		[OriginalName("EBPTag_Skill")]
		Skill = 13,
		[OriginalName("EBPTag_Move")]
		Move = 14,
		[OriginalName("EBPTag_QTESuccess")]
		Qtesuccess = 15,
		[OriginalName("EBPTag_QTEFail")]
		Qtefail = 16,
		[OriginalName("EBPTag_CheckExecutant")]
		CheckExecutant = 17,
		[OriginalName("EBPTag_CheckCombo")]
		CheckCombo = 18,
		[OriginalName("EBPTag_PreDamage")]
		PreDamage = 19,
		[OriginalName("EBPTag_PostDamage")]
		PostDamage = 20,
		[OriginalName("EBPTag_TriggerAgainst")]
		TriggerAgainst = 21,
		[OriginalName("EBPTag_PreHealHp")]
		PreHealHp = 22,
		[OriginalName("EBPTag_PostHealHp")]
		PostHealHp = 23,
		[OriginalName("EBPTag_TriggerHealHp")]
		TriggerHealHp = 24,
		[OriginalName("EBPTag_PreHealGuard")]
		PreHealGuard = 25,
		[OriginalName("EBPTag_PostHealGuard")]
		PostHealGuard = 26,
		[OriginalName("EBPTag_TriggerHealGuard")]
		TriggerHealGuard = 27,
		[OriginalName("EBPTag_OneHit")]
		OneHit = 28,
		[OriginalName("EBPTag_NewAttack")]
		NewAttack = 29,
		[OriginalName("EBPTag_NewRound")]
		NewRound = 30,
		[OriginalName("EBPTag_OnCrush")]
		OnCrush = 31,
		[OriginalName("EBPTag_Support")]
		Support = 32,
		[OriginalName("EBPTag_ManaFull")]
		ManaFull = 33,
		[OriginalName("EBPTag_ChangeMain")]
		ChangeMain = 34,
		[OriginalName("EBPTag_AfterAtkResult")]
		AfterAtkResult = 35,
		[OriginalName("EBPTag_PreQTE")]
		PreQte = 36,
		[OriginalName("EBPTag_NormalAtk")]
		NormalAtk = 37,
		[OriginalName("EBPTag_OnFocus")]
		OnFocus = 38,
		[OriginalName("EBPTag_PreUsePP")]
		PreUsePp = 39,
		[OriginalName("EBPTag_PostUsePP")]
		PostUsePp = 40,
		[OriginalName("EBPTag_TryHeal")]
		TryHeal = 41,
		[OriginalName("EBPTag_ChangeAtk")]
		ChangeAtk = 42,
		[OriginalName("EBPTag_ChangeDef")]
		ChangeDef = 43,
		[OriginalName("EBPTag_BackCharge")]
		BackCharge = 44,
		[OriginalName("EBPTag_PuppetAttack")]
		PuppetAttack = 45,
		[OriginalName("EBPTag_OnUnAvoid")]
		OnUnAvoid = 58,
		[OriginalName("EBPTag_UltraAddBuff")]
		UltraAddBuff = 59,
		[OriginalName("EBPTag_XingTongSkill")]
		XingTongSkill = 60,
		[OriginalName("EBPTag_Hit")]
		Hit = 61,
		[OriginalName("EBPTag_DongAiLiSkill")]
		DongAiLiSkill = 62,
		[OriginalName("EBPTag_YiWanSkill")]
		YiWanSkill = 63,
		[OriginalName("EBPTag_TurnStart")]
		TurnStart = 1001,
		[OriginalName("EBPTag_TurnEnd")]
		TurnEnd = 1002,
		[OriginalName("EBPTag_RoundStart")]
		RoundStart = 1003,
		[OriginalName("EBPTag_RoundEnd")]
		RoundEnd = 1004,
		[OriginalName("EBPTag_PerformStart")]
		PerformStart = 1005,
		[OriginalName("EBPTag_PerformEnd")]
		PerformEnd = 1006,
		[OriginalName("EBPTag_SpChapterStart")]
		SpChapterStart = 1007,
		[OriginalName("EBPTag_SpChapterEnd")]
		SpChapterEnd = 1008,
		[OriginalName("EBPTag_AtkStart")]
		AtkStart = 1009,
		[OriginalName("EBPTag_AtkEnd")]
		AtkEnd = 1010,
		[OriginalName("EBPTag_CombBreak")]
		CombBreak = 1011,
		[OriginalName("EBPTag_OutOfRange")]
		OutOfRange = 1012,
		[OriginalName("EBPTag_PreUseAP")]
		PreUseAp = 1013,
		[OriginalName("EBPTag_PostUseAP")]
		PostUseAp = 1014,
		[OriginalName("EBPTag_BattleBegin")]
		BattleBegin = 1015,
		[OriginalName("EBPTag_TimeOut")]
		TimeOut = 1016,
		[OriginalName("EBPTag_BattleEnd")]
		BattleEnd = 1017,
		[OriginalName("EBPTag_SpTurnEnd")]
		SpTurnEnd = 1018,
		[OriginalName("EBPTag_ChangeExecutant")]
		ChangeExecutant = 1019,
		[OriginalName("EBPTag_RoundPause")]
		RoundPause = 1020,
		[OriginalName("EBPTag_RoundResume")]
		RoundResume = 1021,
		[OriginalName("EBPTag_PreAtkStart")]
		PreAtkStart = 1022,
		[OriginalName("EBPTag_AtkInputOver")]
		AtkInputOver = 1023,
		[OriginalName("EBPTag_PvPBattleBegin")]
		PvPbattleBegin = 1024,
		[OriginalName("EBPTag_SkillBegin")]
		SkillBegin = 30001,
		[OriginalName("EBPTag_SkillChangeState")]
		SkillChangeState = 30002,
		[OriginalName("EBPTag_SkillTrigge")]
		SkillTrigge = 30003,
		[OriginalName("EBPTag_SkillEnd")]
		SkillEnd = 30004,
		[OriginalName("EBPTag_SkillStartEffect")]
		SkillStartEffect = 30005,
		[OriginalName("EBPTag_SkillTriggeEffect")]
		SkillTriggeEffect = 30006,
		[OriginalName("EBPTag_SkillBuffTriggerTime")]
		SkillBuffTriggerTime = 30007,
		[OriginalName("EBPTag_BreakDefenceBegin")]
		BreakDefenceBegin = 1025,
		[OriginalName("EBPTag_SuperSkillEnd")]
		SuperSkillEnd = 1026,
		[OriginalName("EBPTag_GPRoundBegin")]
		GproundBegin = 1027,
		[OriginalName("EBPTag_StartAgainst")]
		StartAgainst = 1028,
		[OriginalName("EBPTag_CharacterEnter")]
		CharacterEnter = 1029,
		[OriginalName("EBPTag_CharacterExit")]
		CharacterExit = 1030,
		[OriginalName("EBPTag_GetExecutant")]
		GetExecutant = 1031,
		[OriginalName("EBPTag_LostExecutant")]
		LostExecutant = 1032,
		[OriginalName("EBPTag_ForceGetExecutant")]
		ForceGetExecutant = 1033,
		[OriginalName("EBPTag_ForceLostExecutant")]
		ForceLostExecutant = 1034,
		[OriginalName("EBPTag_NormalGetExecutant")]
		NormalGetExecutant = 1035,
		[OriginalName("EBPTag_NormalLostExecutant")]
		NormalLostExecutant = 1036,
		[OriginalName("EBPTag_SkillInEnemyTurn")]
		SkillInEnemyTurn = 1037,
		[OriginalName("EBPTag_PreAtkEnd")]
		PreAtkEnd = 1038,
		[OriginalName("EBPTag_TryRoundEnd")]
		TryRoundEnd = 1039,
		[OriginalName("EBPTag_TrySkill")]
		TrySkill = 1040,
		[OriginalName("EBPTag_FirstAgainstWin")]
		FirstAgainstWin = 1041,
		[OriginalName("EBPTag_PreFirstAgainstCheck")]
		PreFirstAgainstCheck = 1042,
		[OriginalName("EBPTag_PreAgainstCheck")]
		PreAgainstCheck = 1043,
		[OriginalName("EBPTag_TAGExtraSkill")]
		TagextraSkill = 8001,
		[OriginalName("EBPTag_TAGCounterSkill")]
		TagcounterSkill = 8002,
		[OriginalName("EBPTag_TAGDirectDamage")]
		TagdirectDamage = 8003,
		[OriginalName("EBPTag_TAGExtraSupport")]
		TagextraSupport = 8004,
		[OriginalName("EBPTag_TAGChangeDef")]
		TagchangeDef = 8005,
		[OriginalName("EBPTag_TAGChangePos")]
		TagchangePos = 8006,
		[OriginalName("EBPTag_TAGBuffSkill")]
		TagbuffSkill = 8007,
		[OriginalName("EBPTag_TAGDeBuffSkill")]
		TagdeBuffSkill = 8008,
		[OriginalName("EBPTag_TAGHealShield")]
		TaghealShield = 8009,
		[OriginalName("EBPTag_TAGGainAP")]
		TaggainAp = 8010,
		[OriginalName("EBPTag_TAGGainMana")]
		TaggainMana = 8011,
		[OriginalName("EBPTag_TAGSuperSkill")]
		TagsuperSkill = 8012,
		[OriginalName("EBPTag_TAGCrowdControl")]
		TagcrowdControl = 8013,
		[OriginalName("EBPTag_TAGPowerAgainst")]
		TagpowerAgainst = 8014,
		[OriginalName("EBPTag_TAGTokenTrans")]
		TagtokenTrans = 8015,
		[OriginalName("EBPTag_TAGSplashDamage")]
		TagsplashDamage = 8016,
		[OriginalName("EBPTag_TAGGuaranteedFocus")]
		TagguaranteedFocus = 8017
	}
}

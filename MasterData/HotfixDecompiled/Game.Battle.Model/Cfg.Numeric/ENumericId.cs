namespace Cfg.Numeric
{
	public enum ENumericId
	{
		[OriginalName("ENumericId_None")]
		None = 0,
		[OriginalName("ENumericId_Max")]
		Max = 10000,
		[OriginalName("ENumericId_RealTeamHp")]
		RealTeamHp = 1,
		[OriginalName("ENumericId_RealGuard")]
		RealGuard = 2,
		[OriginalName("ENumericId_Level")]
		Level = 3,
		[OriginalName("ENumericId_BaseAtk")]
		BaseAtk = 8,
		[OriginalName("ENumericId_RealAtk")]
		RealAtk = 9,
		[OriginalName("ENumericId_MaxTeamHp")]
		MaxTeamHp = 10,
		[OriginalName("ENumericId_MaxGuard")]
		MaxGuard = 11,
		[OriginalName("ENumericId_BaseGuard")]
		BaseGuard = 12,
		[OriginalName("ENumericId_BaseDef")]
		BaseDef = 13,
		[OriginalName("ENumericId_DodgeProb")]
		DodgeProb = 14,
		[OriginalName("ENumericId_BlockProb")]
		BlockProb = 15,
		[OriginalName("ENumericId_PerformProb")]
		PerformProb = 16,
		[OriginalName("ENumericId_BaseCrushDmg")]
		BaseCrushDmg = 17,
		[OriginalName("ENumericId_ChangeDefendProb")]
		ChangeDefendProb = 18,
		[OriginalName("ENumericId_RelationProb")]
		RelationProb = 19,
		[OriginalName("ENumericId_ActionPoint")]
		ActionPoint = 20,
		[OriginalName("ENumericId_BrokenTag")]
		BrokenTag = 21,
		[OriginalName("ENumericId_BaseFocusPPAdd")]
		BaseFocusPpadd = 22,
		[OriginalName("ENumericId_IdlesState")]
		IdlesState = 23,
		[OriginalName("ENumericId_AoyiState")]
		AoyiState = 24,
		[OriginalName("ENumericId_ChangeState")]
		ChangeState = 25,
		[OriginalName("ENumericId_PositonState")]
		PositonState = 26,
		[OriginalName("ENumericId_AtkMulti")]
		AtkMulti = 27,
		[OriginalName("ENumericId_LifeSteal")]
		LifeSteal = 28,
		[OriginalName("ENumericId_AtkHpMulti")]
		AtkHpMulti = 29,
		[OriginalName("ENumericId_AtkGuardMulti")]
		AtkGuardMulti = 30,
		[OriginalName("ENumericId_LastHpDamage")]
		LastHpDamage = 31,
		[OriginalName("ENumericId_LastGuardDamage")]
		LastGuardDamage = 32,
		[OriginalName("ENumericId_UseAPMulti")]
		UseApmulti = 33,
		[OriginalName("ENumericId_DmgPerHit")]
		DmgPerHit = 34,
		[OriginalName("ENumericId_UseAPVal")]
		UseApval = 35,
		[OriginalName("ENumericId_TeamRoundScore")]
		TeamRoundScore = 36,
		[OriginalName("ENumericId_MaxPP")]
		MaxPp = 37,
		[OriginalName("ENumericId_ChangeAttackState")]
		ChangeAttackState = 38,
		[OriginalName("ENumericId_TurnCount")]
		TurnCount = 39,
		[OriginalName("ENumericId_ExecutantCount")]
		ExecutantCount = 40,
		[OriginalName("ENumericId_ExecutantCheckRst")]
		ExecutantCheckRst = 41,
		[OriginalName("ENumericId_ComboCheckRst")]
		ComboCheckRst = 42,
		[OriginalName("ENumericId_FocusTokenCnt")]
		FocusTokenCnt = 43,
		[OriginalName("ENumericId_DodgeTokenCnt")]
		DodgeTokenCnt = 44,
		[OriginalName("ENumericId_CrushTokenCnt")]
		CrushTokenCnt = 45,
		[OriginalName("ENumericId_BlockTokenCnt")]
		BlockTokenCnt = 46,
		[OriginalName("ENumericId_FocusCost")]
		FocusCost = 47,
		[OriginalName("ENumericId_DodgeCost")]
		DodgeCost = 48,
		[OriginalName("ENumericId_CrushCost")]
		CrushCost = 49,
		[OriginalName("ENumericId_BlockCost")]
		BlockCost = 50,
		[OriginalName("ENumericId_FocusActiveCnt")]
		FocusActiveCnt = 51,
		[OriginalName("ENumericId_DodgeActiveCnt")]
		DodgeActiveCnt = 52,
		[OriginalName("ENumericId_CrushActiveCnt")]
		CrushActiveCnt = 53,
		[OriginalName("ENumericId_BlockActiveCnt")]
		BlockActiveCnt = 54,
		[OriginalName("ENumericId_ApTk_Cnt")]
		ApTkCnt = 55,
		[OriginalName("ENumericId_ApTk_Cost")]
		ApTkCost = 56,
		[OriginalName("ENumericId_ApTk_Active")]
		ApTkActive = 57,
		[OriginalName("ENumericId_CoAtkTk_Cnt")]
		CoAtkTkCnt = 61,
		[OriginalName("ENumericId_CoAtkTk_Cost")]
		CoAtkTkCost = 62,
		[OriginalName("ENumericId_CoAtkTk_Active")]
		CoAtkTkActive = 63,
		[OriginalName("ENumericId_WeakTk_Cnt")]
		WeakTkCnt = 64,
		[OriginalName("ENumericId_WeakTk_Cost")]
		WeakTkCost = 65,
		[OriginalName("ENumericId_WeakTk_Active")]
		WeakTkActive = 66,
		[OriginalName("ENumericId_VulnerableTk_Cnt")]
		VulnerableTkCnt = 67,
		[OriginalName("ENumericId_VulnerableTk_Cost")]
		VulnerableTkCost = 68,
		[OriginalName("ENumericId_VulnerableTk_Active")]
		VulnerableTkActive = 69,
		[OriginalName("ENumericId_XT_AoyiTk_Cnt")]
		XtAoyiTkCnt = 70,
		[OriginalName("ENumericId_XT_AoyiTk_Cost")]
		XtAoyiTkCost = 71,
		[OriginalName("ENumericId_XT_AoyiTk_Active")]
		XtAoyiTkActive = 72,
		[OriginalName("ENumericId_SB_AoyiTk_Cnt")]
		SbAoyiTkCnt = 73,
		[OriginalName("ENumericId_SB_AoyiTk_Cost")]
		SbAoyiTkCost = 74,
		[OriginalName("ENumericId_SB_AoyiTk_Active")]
		SbAoyiTkActive = 75,
		[OriginalName("ENumericId_TD_AoyiTk_Cnt")]
		TdAoyiTkCnt = 76,
		[OriginalName("ENumericId_TD_AoyiTk_Cost")]
		TdAoyiTkCost = 77,
		[OriginalName("ENumericId_TD_AoyiTk_Active")]
		TdAoyiTkActive = 78,
		[OriginalName("ENumericId_RoundPauseTime")]
		RoundPauseTime = 79,
		[OriginalName("ENumericId_PP")]
		Pp = 80,
		[OriginalName("ENumericId_PPCost")]
		Ppcost = 81,
		[OriginalName("ENumericId_HpHeal")]
		HpHeal = 83,
		[OriginalName("ENumericId_GuardHeal")]
		GuardHeal = 84,
		[OriginalName("ENumericId_AgainstNum")]
		AgainstNum = 85,
		[OriginalName("ENumericId_CharacterAgainstNum")]
		CharacterAgainstNum = 86,
		[OriginalName("ENumericId_Positive")]
		Positive = 87,
		[OriginalName("ENumericId_PositiveRatio")]
		PositiveRatio = 88,
		[OriginalName("ENumericId_ManaGetRatio")]
		ManaGetRatio = 89,
		[OriginalName("ENumericId_RealPenetrationRatio")]
		RealPenetrationRatio = 90,
		[OriginalName("ENumericId_ManaGetAttribute")]
		ManaGetAttribute = 91,
		[OriginalName("ENumericId_Fans")]
		Fans = 92,
		[OriginalName("ENumericId_CharacterAgainstEmyNum")]
		CharacterAgainstEmyNum = 93,
		[OriginalName("ENumericId_RealDef")]
		RealDef = 94,
		[OriginalName("ENumericId_FocusProb")]
		FocusProb = 95,
		[OriginalName("ENumericId_CrushProb")]
		CrushProb = 96,
		[OriginalName("ENumericId_TokenValAdd")]
		TokenValAdd = 97,
		[OriginalName("ENumericId_MaxMana")]
		MaxMana = 98,
		[OriginalName("ENumericId_RealFocusPPAdd")]
		RealFocusPpadd = 99,
		[OriginalName("ENumericId_Mana")]
		Mana = 100,
		[OriginalName("ENumericId_ManaGet")]
		ManaGet = 101,
		[OriginalName("ENumericId_MainAtk")]
		MainAtk = 102,
		[OriginalName("ENumericId_SupportAtk")]
		SupportAtk = 103,
		[OriginalName("ENumericId_CanDodge")]
		CanDodge = 104,
		[OriginalName("ENumericId_CanParry")]
		CanParry = 105,
		[OriginalName("ENumericId_RealPenetration")]
		RealPenetration = 106,
		[OriginalName("ENumericId_BasePenetration")]
		BasePenetration = 107,
		[OriginalName("ENumericId_BaseFocusVal")]
		BaseFocusVal = 109,
		[OriginalName("ENumericId_RealFocusVal")]
		RealFocusVal = 110,
		[OriginalName("ENumericId_BaseDodgeVal")]
		BaseDodgeVal = 111,
		[OriginalName("ENumericId_RealDodgeVal")]
		RealDodgeVal = 112,
		[OriginalName("ENumericId_BaseBlockVal")]
		BaseBlockVal = 113,
		[OriginalName("ENumericId_RealBlockVal")]
		RealBlockVal = 114,
		[OriginalName("ENumericId_BaseCrushVal")]
		BaseCrushVal = 115,
		[OriginalName("ENumericId_RealCrushVal")]
		RealCrushVal = 116,
		[OriginalName("ENumericId_BaseMana")]
		BaseMana = 117,
		[OriginalName("ENumericId_DAL_AoyiTk_Cnt")]
		DalAoyiTkCnt = 118,
		[OriginalName("ENumericId_DAL_AoyiTk_Cost")]
		DalAoyiTkCost = 119,
		[OriginalName("ENumericId_DAL_AoyiTk_Active")]
		DalAoyiTkActive = 120,
		[OriginalName("ENumericId_CureRate")]
		CureRate = 121,
		[OriginalName("ENumericId_DamageHpRate")]
		DamageHpRate = 122,
		[OriginalName("ENumericId_Logic")]
		Logic = 123,
		[OriginalName("ENumericId_Perception")]
		Perception = 124,
		[OriginalName("ENumericId_Willpower")]
		Willpower = 125,
		[OriginalName("ENumericId_QH_AoyiTk_Cnt")]
		QhAoyiTkCnt = 126,
		[OriginalName("ENumericId_QH_AoyiTk_Cost")]
		QhAoyiTkCost = 127,
		[OriginalName("ENumericId_QH_AoyiTk_Active")]
		QhAoyiTkActive = 128,
		[OriginalName("ENumericId_QH_YiShangTk_Cnt")]
		QhYiShangTkCnt = 129,
		[OriginalName("ENumericId_QH_YiShangTk_Cost")]
		QhYiShangTkCost = 130,
		[OriginalName("ENumericId_QH_YiShangTk_Active")]
		QhYiShangTkActive = 131,
		[OriginalName("ENumericId_Puppet_AssistantState")]
		PuppetAssistantState = 132,
		[OriginalName("ENumericId_AdvantageRewardProb")]
		AdvantageRewardProb = 133,
		[OriginalName("ENumericId_CharacterDamege")]
		CharacterDamege = 134,
		[OriginalName("ENumericId_CharacterBoomPoint")]
		CharacterBoomPoint = 135,
		[OriginalName("ENumericId_CharacterTakeDamege")]
		CharacterTakeDamege = 136,
		[OriginalName("ENumericId_CharacterKills")]
		CharacterKills = 137,
		[OriginalName("ENumericId_CombatFocusTimes")]
		CombatFocusTimes = 138,
		[OriginalName("ENumericId_CombatDodgeTimes")]
		CombatDodgeTimes = 139,
		[OriginalName("ENumericId_CombatCrushTimes")]
		CombatCrushTimes = 140,
		[OriginalName("ENumericId_CombatBlockTimes")]
		CombatBlockTimes = 141,
		[OriginalName("ENumericId_CharacterHeal")]
		CharacterHeal = 143,
		[OriginalName("ENumericId_BSY_AoyiTk1_Cnt")]
		BsyAoyiTk1Cnt = 144,
		[OriginalName("ENumericId_BSY_AoyiTk1_Cost")]
		BsyAoyiTk1Cost = 145,
		[OriginalName("ENumericId_BSY_AoyiTk1_Active")]
		BsyAoyiTk1Active = 146,
		[OriginalName("ENumericId_BSY_AoyiTk2_Cnt")]
		BsyAoyiTk2Cnt = 147,
		[OriginalName("ENumericId_BSY_AoyiTk2_Cost")]
		BsyAoyiTk2Cost = 148,
		[OriginalName("ENumericId_BSY_AoyiTk2_Active")]
		BsyAoyiTk2Active = 149,
		[OriginalName("ENumericId_BaseBlockHeal")]
		BaseBlockHeal = 150,
		[OriginalName("ENumericId_BaseDodgePPCost")]
		BaseDodgePpcost = 152,
		[OriginalName("ENumericId_AddDmgTk_Cnt")]
		AddDmgTkCnt = 154,
		[OriginalName("ENumericId_AddDmgTk_Cost")]
		AddDmgTkCost = 155,
		[OriginalName("ENumericId_AddDmgTk_Active")]
		AddDmgTkActive = 156,
		[OriginalName("ENumericId_DecDmgTk_Cnt")]
		DecDmgTkCnt = 157,
		[OriginalName("ENumericId_DecDmgTk_Cost")]
		DecDmgTkCost = 158,
		[OriginalName("ENumericId_DecDmgTk_Active")]
		DecDmgTkActive = 159,
		[OriginalName("ENumericId_ForceBackStage")]
		ForceBackStage = 160,
		[OriginalName("ENumericId_DamageReduce")]
		DamageReduce = 161,
		[OriginalName("ENumericId_FixedDamageReduce")]
		FixedDamageReduce = 162,
		[OriginalName("ENumericId_FixedDamageIncrease")]
		FixedDamageIncrease = 163,
		[OriginalName("ENumericId_NLL_AoyiTk_Cnt")]
		NllAoyiTkCnt = 164,
		[OriginalName("ENumericId_NLL_AoyiTk_Cost")]
		NllAoyiTkCost = 165,
		[OriginalName("ENumericId_NLL_AoyiTk_Active")]
		NllAoyiTkActive = 166,
		[OriginalName("ENumericId_AveragePPCost")]
		AveragePpcost = 167,
		[OriginalName("ENumericId_PPCache")]
		Ppcache = 168,
		[OriginalName("ENumericId_TokenDmgAdd")]
		TokenDmgAdd = 169,
		[OriginalName("ENumericId_TokenApNeed")]
		TokenApNeed = 170,
		[OriginalName("ENumericId_BSY_JT_Cnt")]
		BsyJtCnt = 171,
		[OriginalName("ENumericId_BSY_JT_Cost")]
		BsyJtCost = 172,
		[OriginalName("ENumericId_BSY_JT_Active")]
		BsyJtActive = 173,
		[OriginalName("ENumericId_TF_AoyiTk_Cnt")]
		TfAoyiTkCnt = 174,
		[OriginalName("ENumericId_TF_AoyiTk_Cost")]
		TfAoyiTkCost = 175,
		[OriginalName("ENumericId_TF_AoyiTk_Active")]
		TfAoyiTkActive = 176,
		[OriginalName("ENumericId_ExecutantLock")]
		ExecutantLock = 177,
		[OriginalName("ENumericId_BeHealRate")]
		BeHealRate = 178,
		[OriginalName("ENumericId_AdvantageModifyProb")]
		AdvantageModifyProb = 179,
		[OriginalName("ENumericId_PositiveStatusLuckRate")]
		PositiveStatusLuckRate = 180,
		[OriginalName("ENumericId_NegativeStatusLuckRate")]
		NegativeStatusLuckRate = 181,
		[OriginalName("ENumericId_DisAdvantageModifyProb")]
		DisAdvantageModifyProb = 182,
		[OriginalName("ENumericId_Cure")]
		Cure = 183,
		[OriginalName("ENumericId_FocusForAgainst")]
		FocusForAgainst = 184,
		[OriginalName("ENumericId_DodgeForAgainst")]
		DodgeForAgainst = 185,
		[OriginalName("ENumericId_BlockForAgainst")]
		BlockForAgainst = 186,
		[OriginalName("ENumericId_CrushForAgainst")]
		CrushForAgainst = 187,
		[OriginalName("ENumericId_TF_FZMTk_Cnt")]
		TfFzmtkCnt = 188,
		[OriginalName("ENumericId_TF_FZMTk_Active")]
		TfFzmtkActive = 189,
		[OriginalName("ENumericId_TF_FZMTk_Cost")]
		TfFzmtkCost = 190,
		[OriginalName("ENumericId_TF_YYMTk_Cnt")]
		TfYymtkCnt = 191,
		[OriginalName("ENumericId_TF_YYMTk_Active")]
		TfYymtkActive = 192,
		[OriginalName("ENumericId_TF_YYMTk_Cost")]
		TfYymtkCost = 193,
		[OriginalName("ENumericId_XT_Aoyi2Tk_Cnt")]
		XtAoyi2TkCnt = 194,
		[OriginalName("ENumericId_XT_Aoyi2Tk_Cost")]
		XtAoyi2TkCost = 195,
		[OriginalName("ENumericId_XT_Aoyi2Tk_Active")]
		XtAoyi2TkActive = 196,
		[OriginalName("ENumericId_Story_Chapter1_TDSupportSkill")]
		StoryChapter1TdsupportSkill = 197,
		[OriginalName("ENumericId_Story_Chapter1_TDSupportBall")]
		StoryChapter1TdsupportBall = 198,
		[OriginalName("ENumericId_Story_Chapter1_TFCome")]
		StoryChapter1Tfcome = 199,
		[OriginalName("ENumericId_Story_Chapter1_TDAoyi")]
		StoryChapter1Tdaoyi = 200,
		[OriginalName("ENumericId_Story_Style2_Lv7")]
		StoryStyle2Lv7 = 201,
		[OriginalName("ENumericId_CharFormState")]
		CharFormState = 202,
		[OriginalName("ENumericId_ZDJ_XiaoEMoTk_Cnt")]
		ZdjXiaoEmoTkCnt = 203,
		[OriginalName("ENumericId_ZDJ_XiaoEMoTk_Cost")]
		ZdjXiaoEmoTkCost = 204,
		[OriginalName("ENumericId_ZDJ_XiaoEMoTk_Active")]
		ZdjXiaoEmoTkActive = 205,
		[OriginalName("ENumericId_ZDJ_YongLanTk_Cnt")]
		ZdjYongLanTkCnt = 206,
		[OriginalName("ENumericId_ZDJ_YongLanTk_Cost")]
		ZdjYongLanTkCost = 207,
		[OriginalName("ENumericId_ZDJ_YongLanTk_Active")]
		ZdjYongLanTkActive = 208,
		[OriginalName("ENumericId_SB_Aoyi2Tk_Cnt")]
		SbAoyi2TkCnt = 209,
		[OriginalName("ENumericId_SB_Aoyi2Tk_Cost")]
		SbAoyi2TkCost = 210,
		[OriginalName("ENumericId_SB_Aoyi2Tk_Active")]
		SbAoyi2TkActive = 211,
		[OriginalName("ENumericId_XG_HeiZiTk1_Cnt")]
		XgHeiZiTk1Cnt = 212,
		[OriginalName("ENumericId_XG_HeiZiTk1_Cost")]
		XgHeiZiTk1Cost = 213,
		[OriginalName("ENumericId_XG_HeiZiTk1_Active")]
		XgHeiZiTk1Active = 214,
		[OriginalName("ENumericId_XG_BaiZiTk1_Cnt")]
		XgBaiZiTk1Cnt = 215,
		[OriginalName("ENumericId_XG_BaiZiTk1_Cost")]
		XgBaiZiTk1Cost = 216,
		[OriginalName("ENumericId_XG_BaiZiTk1_Active")]
		XgBaiZiTk1Active = 217,
		[OriginalName("ENumericId_XG_HeiZiTk2_Cnt")]
		XgHeiZiTk2Cnt = 218,
		[OriginalName("ENumericId_XG_HeiZiTk2_Cost")]
		XgHeiZiTk2Cost = 219,
		[OriginalName("ENumericId_XG_HeiZiTk2_Active")]
		XgHeiZiTk2Active = 220,
		[OriginalName("ENumericId_XG_BaiZiTk2_Cnt")]
		XgBaiZiTk2Cnt = 221,
		[OriginalName("ENumericId_XG_BaiZiTk2_Cost")]
		XgBaiZiTk2Cost = 222,
		[OriginalName("ENumericId_XG_BaiZiTk2_Active")]
		XgBaiZiTk2Active = 223,
		[OriginalName("ENumericId_YW_AoyiTk_Cnt")]
		YwAoyiTkCnt = 224,
		[OriginalName("ENumericId_YW_AoyiTk_Cost")]
		YwAoyiTkCost = 225,
		[OriginalName("ENumericId_YW_AoyiTk_Active")]
		YwAoyiTkActive = 226,
		[OriginalName("ENumericId_YW_Aoyi2Tk_Cnt")]
		YwAoyi2TkCnt = 227,
		[OriginalName("ENumericId_YW_Aoyi2Tk_Cost")]
		YwAoyi2TkCost = 228,
		[OriginalName("ENumericId_YW_Aoyi2Tk_Active")]
		YwAoyi2TkActive = 229,
		[OriginalName("ENumericId_SupportDamageReduce")]
		SupportDamageReduce = 230,
		[OriginalName("ENumericId_FocusDamageIncrease")]
		FocusDamageIncrease = 231,
		[OriginalName("ENumericId_CrushDamageIncrease")]
		CrushDamageIncrease = 232,
		[OriginalName("ENumericId_SupportDamageIncrease")]
		SupportDamageIncrease = 233,
		[OriginalName("ENumericId_CrushHpDamageRate")]
		CrushHpDamageRate = 234,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk1_Cnt")]
		XxzZhenZhiBangTk1Cnt = 235,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk1_Cost")]
		XxzZhenZhiBangTk1Cost = 236,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk1_Active")]
		XxzZhenZhiBangTk1Active = 237,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk2_Cnt")]
		XxzZhenZhiBangTk2Cnt = 238,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk2_Cost")]
		XxzZhenZhiBangTk2Cost = 239,
		[OriginalName("ENumericId_XXZ_ZhenZhiBangTk2_Active")]
		XxzZhenZhiBangTk2Active = 240,
		[OriginalName("ENumericId_ZYLL_AoyiTk1_Cnt")]
		ZyllAoyiTk1Cnt = 241,
		[OriginalName("ENumericId_ZYLL_AoyiTk1_Cost")]
		ZyllAoyiTk1Cost = 242,
		[OriginalName("ENumericId_ZYLL_AoyiTk1_Active")]
		ZyllAoyiTk1Active = 243,
		[OriginalName("ENumericId_ZYLL_AoyiTk2_Cnt")]
		ZyllAoyiTk2Cnt = 244,
		[OriginalName("ENumericId_ZYLL_AoyiTk2_Cost")]
		ZyllAoyiTk2Cost = 245,
		[OriginalName("ENumericId_ZYLL_AoyiTk2_Active")]
		ZyllAoyiTk2Active = 246,
		[OriginalName("ENumericId_TD_Aoyi2Tk_Cnt")]
		TdAoyi2TkCnt = 247,
		[OriginalName("ENumericId_TD_Aoyi2Tk_Cost")]
		TdAoyi2TkCost = 248,
		[OriginalName("ENumericId_TD_Aoyi2Tk_Active")]
		TdAoyi2TkActive = 249,
		[OriginalName("ENumericId_DAL_Aoyi2Tk_Cnt")]
		DalAoyi2TkCnt = 250,
		[OriginalName("ENumericId_DAL_Aoyi2Tk_Cost")]
		DalAoyi2TkCost = 251,
		[OriginalName("ENumericId_DAL_Aoyi2Tk_Active")]
		DalAoyi2TkActive = 252,
		[OriginalName("ENumericId_XT_Aoyi3Tk_Cnt")]
		XtAoyi3TkCnt = 253,
		[OriginalName("ENumericId_XT_Aoyi3Tk_Cost")]
		XtAoyi3TkCost = 254,
		[OriginalName("ENumericId_XT_Aoyi3Tk_Active")]
		XtAoyi3TkActive = 255,
		[OriginalName("ENumericId_XT_Aoyi4Tk_Cnt")]
		XtAoyi4TkCnt = 256,
		[OriginalName("ENumericId_XT_Aoyi4Tk_Cost")]
		XtAoyi4TkCost = 257,
		[OriginalName("ENumericId_XT_Aoyi4Tk_Active")]
		XtAoyi4TkActive = 258,
		[OriginalName("ENumericId_XT_XingYinLi_Active")]
		XtXingYinLiActive = 259,
		[OriginalName("ENumericId_HpDamageReduction")]
		HpDamageReduction = 260,
		[OriginalName("ENumericId_TF_MiaoQuanChargeCnt")]
		TfMiaoQuanChargeCnt = 261,
		[OriginalName("ENumericId_BSY_GH_Cnt")]
		BsyGhCnt = 262,
		[OriginalName("ENumericId_BSY_GH_Cost")]
		BsyGhCost = 263,
		[OriginalName("ENumericId_BSY_GH_Active")]
		BsyGhActive = 264
	}
}

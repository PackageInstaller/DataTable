using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BufFuncType
{
	[OriginalName("BufFuncType_Common")]
	BufFuncType_Common = 0,
	[OriginalName("BufFuncType_ViewTag")]
	BufFuncType_ViewTag = 1,
	[OriginalName("BufFuncType_CooperateAttack")]
	BufFuncType_CooperateAttack = 2,
	[OriginalName("BufFuncType_CooperateDefend")]
	BufFuncType_CooperateDefend = 3,
	[OriginalName("BufFuncType_Aura")]
	BufFuncType_Aura = 4,
	[OriginalName("BufFuncType_Pack")]
	BufFuncType_Pack = 5,
	[OriginalName("BufFuncType_Batch")]
	BufFuncType_Batch = 6,
	[OriginalName("BufFuncType_BatchRandom")]
	BufFuncType_BatchRandom = 7,
	[OriginalName("BufFuncType_Immune")]
	BufFuncType_Immune = 8,
	[OriginalName("BufFuncType_Heal2Damage")]
	BufFuncType_Heal2Damage = 9,
	[OriginalName("BufFuncType_HealSource2Damage")]
	BufFuncType_HealSource2Damage = 10,
	[OriginalName("BufFuncType_AttachBuf4SelfOnStage")]
	BufFuncType_AttachBuf4SelfOnStage = 11,
	[OriginalName("BufFuncType_AttachBuf4SelfBeforeAttack")]
	BufFuncType_AttachBuf4SelfBeforeAttack = 12,
	[OriginalName("BufFuncType_AttachBuf4SelfAfterAttack")]
	BufFuncType_AttachBuf4SelfAfterAttack = 13,
	[OriginalName("BufFuncType_AttachBufBeforeCastSkill")]
	BufFuncType_AttachBufBeforeCastSkill = 14,
	[OriginalName("BufFuncType_AttachBufAfterCastSkill")]
	BufFuncType_AttachBufAfterCastSkill = 15,
	[OriginalName("BufFuncType_AttachBufAfterCastSkillByDamange")]
	BufFuncType_AttachBufAfterCastSkillByDamange = 16,
	[OriginalName("BufFuncType_AttachBufAfterCastSkill2Probability")]
	BufFuncType_AttachBufAfterCastSkill2Probability = 17,
	[OriginalName("BufFuncType_AttachBufBySelfOnStage")]
	BufFuncType_AttachBufBySelfOnStage = 18,
	[OriginalName("BufFuncType_AttachBufBySelfBeforeCastSkill")]
	BufFuncType_AttachBufBySelfBeforeCastSkill = 19,
	[OriginalName("BufFuncType_AttachBufBySelfAfterCastSkill")]
	BufFuncType_AttachBufBySelfAfterCastSkill = 20,
	[OriginalName("BufFuncType_AttachBufByTargetAfterCastSkill")]
	BufFuncType_AttachBufByTargetAfterCastSkill = 21,
	[OriginalName("BufFuncType_DisperseBuf4SelfOnStage")]
	BufFuncType_DisperseBuf4SelfOnStage = 22,
	[OriginalName("BufFuncType_DisperseBufBeforeCastSkill")]
	BufFuncType_DisperseBufBeforeCastSkill = 23,
	[OriginalName("BufFuncType_DisperseBufAfterCastSkill")]
	BufFuncType_DisperseBufAfterCastSkill = 24,
	[OriginalName("BufFuncType_DisperseBufBySelfOnStage")]
	BufFuncType_DisperseBufBySelfOnStage = 25,
	[OriginalName("BufFuncType_DisperseBufBySelfBeforeCastSkill")]
	BufFuncType_DisperseBufBySelfBeforeCastSkill = 26,
	[OriginalName("BufFuncType_DisperseBufBySelfAfterCastSkill")]
	BufFuncType_DisperseBufBySelfAfterCastSkill = 27,
	[OriginalName("BufFuncType_DisperseBufByTargetAfterCastSkill")]
	BufFuncType_DisperseBufByTargetAfterCastSkill = 28,
	[OriginalName("BufFuncType_StealBufFromOpponentsBeforeCastSkill")]
	BufFuncType_StealBufFromOpponentsBeforeCastSkill = 29,
	[OriginalName("BufFuncType_StealBufFromOpponentsAfterCastSkill")]
	BufFuncType_StealBufFromOpponentsAfterCastSkill = 30,
	[OriginalName("BufFuncType_Heal4SelfOnStage")]
	BufFuncType_Heal4SelfOnStage = 31,
	[OriginalName("BufFuncType_Heal4SelfBeforeCastSkill")]
	BufFuncType_Heal4SelfBeforeCastSkill = 32,
	[OriginalName("BufFuncType_Heal4SelfAfterCastSkill")]
	BufFuncType_Heal4SelfAfterCastSkill = 33,
	[OriginalName("BufFuncType_HealBySelfOnStage")]
	BufFuncType_HealBySelfOnStage = 34,
	[OriginalName("BufFuncType_HealBySelfBeforeCastSkill")]
	BufFuncType_HealBySelfBeforeCastSkill = 35,
	[OriginalName("BufFuncType_HealBySelfAfterCastSkill")]
	BufFuncType_HealBySelfAfterCastSkill = 36,
	[OriginalName("BufFuncType_Heal2OpponentsAfterCastSkill")]
	BufFuncType_Heal2OpponentsAfterCastSkill = 37,
	[OriginalName("BufFuncType_HealByTargetAfterCastSkill")]
	BufFuncType_HealByTargetAfterCastSkill = 38,
	[OriginalName("BufFuncType_Damage4SelfOnStage")]
	BufFuncType_Damage4SelfOnStage = 39,
	[OriginalName("BufFuncType_Damage4SelfBeforeCastSkill")]
	BufFuncType_Damage4SelfBeforeCastSkill = 40,
	[OriginalName("BufFuncType_Damage4SelfAfterCastSkill")]
	BufFuncType_Damage4SelfAfterCastSkill = 41,
	[OriginalName("BufFuncType_DamageBySelfOnStage")]
	BufFuncType_DamageBySelfOnStage = 42,
	[OriginalName("BufFuncType_DamageBySelfBeforeCastSkill")]
	BufFuncType_DamageBySelfBeforeCastSkill = 43,
	[OriginalName("BufFuncType_DamageBySelfAfterCastSkill")]
	BufFuncType_DamageBySelfAfterCastSkill = 44,
	[OriginalName("BufFuncType_Damage2OpponentsBeforeCastSkill")]
	BufFuncType_Damage2OpponentsBeforeCastSkill = 45,
	[OriginalName("BufFuncType_Damage2OpponentsAfterCastSkill")]
	BufFuncType_Damage2OpponentsAfterCastSkill = 46,
	[OriginalName("BufFuncType_DamageByTargetAfterCastSkill")]
	BufFuncType_DamageByTargetAfterCastSkill = 47,
	[OriginalName("BufFuncType_PropertiesModifyCombat")]
	BufFuncType_PropertiesModifyCombat = 48,
	[OriginalName("BufFuncType_PropertiesModifyCombatConversion")]
	BufFuncType_PropertiesModifyCombatConversion = 49,
	[OriginalName("BufFuncType_PropertiesModifyCombatByHpLoss")]
	BufFuncType_PropertiesModifyCombatByHpLoss = 50,
	[OriginalName("BufFuncType_PropertiesModifyCombatByMoveDistanceOnlyAttacker")]
	BufFuncType_PropertiesModifyCombatByMoveDistanceOnlyAttacker = 51,
	[OriginalName("BufFuncType_PropertiesModifyCombatByTargetDistance")]
	BufFuncType_PropertiesModifyCombatByTargetDistance = 52,
	[OriginalName("BufFuncType_SkillSignChange")]
	BufFuncType_SkillSignChange = 53,
	[OriginalName("BufFuncType_AttackTypeExchange")]
	BufFuncType_AttackTypeExchange = 54,
	[OriginalName("BufFuncType_Bloodsuck")]
	BufFuncType_Bloodsuck = 55,
	[OriginalName("BufFuncType_Rebound")]
	BufFuncType_Rebound = 56,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillBySkillType")]
	BufFuncType_RemoveCD4ActiveSkillBySkillType = 57,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillBySkillId")]
	BufFuncType_RemoveCD4ActiveSkillBySkillId = 58,
	[OriginalName("BufFuncType_RemoveCD4CurActiveSkill")]
	BufFuncType_RemoveCD4CurActiveSkill = 59,
	[OriginalName("BufFuncType_CastSkillBySelfOnSelfDead")]
	BufFuncType_CastSkillBySelfOnSelfDead = 60,
	[OriginalName("BufFuncType_AttachBuf4SelfOnOtherDead")]
	BufFuncType_AttachBuf4SelfOnOtherDead = 61,
	[OriginalName("BufFuncType_RemainMovepointTransfer2MovepointMax")]
	BufFuncType_RemainMovepointTransfer2MovepointMax = 62,
	[OriginalName("BufFuncType_GotoOrgPosition")]
	BufFuncType_GotoOrgPosition = 63,
	[OriginalName("BufFuncType_ExchangePosition")]
	BufFuncType_ExchangePosition = 64,
	[OriginalName("BufFuncType_ExtraMove")]
	BufFuncType_ExtraMove = 65,
	[OriginalName("BufFuncType_ExtraAction")]
	BufFuncType_ExtraAction = 66,
	[OriginalName("BufFuncType_SummonOnStage")]
	BufFuncType_SummonOnStage = 67,
	[OriginalName("BufFuncType_AttachBufImm")]
	BufFuncType_AttachBufImm = 68,
	[OriginalName("BufFuncType_DisperseBufImm")]
	BufFuncType_DisperseBufImm = 69,
	[OriginalName("BufFuncType_AttachBuf4Self")]
	BufFuncType_AttachBuf4Self = 70,
	[OriginalName("BufFuncType_DisperseBuf4Self")]
	BufFuncType_DisperseBuf4Self = 71,
	[OriginalName("BufFuncType_AttachBuf2Opponents")]
	BufFuncType_AttachBuf2Opponents = 72,
	[OriginalName("BufFuncType_DisperseBuf2Opponents")]
	BufFuncType_DisperseBuf2Opponents = 73,
	[OriginalName("BufFuncType_ReplaceByAttrOnStage")]
	BufFuncType_ReplaceByAttrOnStage = 74,
	[OriginalName("BufFuncType_BloodsuckBySelf")]
	BufFuncType_BloodsuckBySelf = 75,
	[OriginalName("BufFuncType_AttractNearbyBySelf")]
	BufFuncType_AttractNearbyBySelf = 76,
	[OriginalName("BufFuncType_ReplaceBufBeforeCastSkill")]
	BufFuncType_ReplaceBufBeforeCastSkill = 77,
	[OriginalName("BufFuncType_ReplaceBufAfterCastSkill")]
	BufFuncType_ReplaceBufAfterCastSkill = 78,
	[OriginalName("BufFuncType_ReplaceBufImm")]
	BufFuncType_ReplaceBufImm = 79,
	[OriginalName("BufFuncType_ReviveAfterDead")]
	BufFuncType_ReviveAfterDead = 80,
	[OriginalName("BufFuncType_SummonFacilityOnStage")]
	BufFuncType_SummonFacilityOnStage = 81,
	[OriginalName("BufFuncType_BanSpecificActiveSkill")]
	BufFuncType_BanSpecificActiveSkill = 82,
	[OriginalName("BufFuncType_ReviveAfterDeadWithSlaver")]
	BufFuncType_ReviveAfterDeadWithSlaver = 83,
	[OriginalName("BufFuncType_RetreatImm")]
	BufFuncType_RetreatImm = 84,
	[OriginalName("BufFuncType_ChangeTeam")]
	BufFuncType_ChangeTeam = 85,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillImm")]
	BufFuncType_RemoveCD4ActiveSkillImm = 86,
	[OriginalName("BufFuncType_TriggerSrcFacilitieImm")]
	BufFuncType_TriggerSrcFacilitieImm = 87,
	[OriginalName("BufFuncType_TriggerFacilitieImm")]
	BufFuncType_TriggerFacilitieImm = 88,
	[OriginalName("BufFuncType_DamageBySelfByMoveDistance")]
	BufFuncType_DamageBySelfByMoveDistance = 89,
	[OriginalName("BufFuncType_CostSelfHpBeforeCastSkill")]
	BufFuncType_CostSelfHpBeforeCastSkill = 90,
	[OriginalName("BufFuncType_CostSelfHpAfterCastSkill")]
	BufFuncType_CostSelfHpAfterCastSkill = 91,
	[OriginalName("BufFuncType_AttachBufOrConvertBeforeCastSkill")]
	BufFuncType_AttachBufOrConvertBeforeCastSkill = 92,
	[OriginalName("BufFuncType_AttachBufOrConvertAfterCastSkill")]
	BufFuncType_AttachBufOrConvertAfterCastSkill = 93,
	[OriginalName("BufFuncType_AttachBufOrConvert4SelfOnStage")]
	BufFuncType_AttachBufOrConvert4SelfOnStage = 94,
	[OriginalName("BufFuncType_PassiveMoveAfterCastSkill")]
	BufFuncType_PassiveMoveAfterCastSkill = 95,
	[OriginalName("BufFuncType_PassiveMoveBySelfAfterCastSkill")]
	BufFuncType_PassiveMoveBySelfAfterCastSkill = 96,
	[OriginalName("BufFuncType_TeleportToRandomTargetAfterCastSkill")]
	BufFuncType_TeleportToRandomTargetAfterCastSkill = 97,
	[OriginalName("BufFuncType_TeleportOpponentsNearSelfAfterCastSkill")]
	BufFuncType_TeleportOpponentsNearSelfAfterCastSkill = 98,
	[OriginalName("BufFuncType_SpreadBufBySelfBeforeCastSkill")]
	BufFuncType_SpreadBufBySelfBeforeCastSkill = 99,
	[OriginalName("BufFuncType_SpreadBufBySelfAfterCastSkill")]
	BufFuncType_SpreadBufBySelfAfterCastSkill = 100,
	[OriginalName("BufFuncType_SpreadBufByOpponentAfterCastSkill")]
	BufFuncType_SpreadBufByOpponentAfterCastSkill = 101,
	[OriginalName("BufFuncType_PassiveMoveBySelfOnStage")]
	BufFuncType_PassiveMoveBySelfOnStage = 102,
	[OriginalName("BufFuncType_TeleportToRandomTargetOnStage")]
	BufFuncType_TeleportToRandomTargetOnStage = 103,
	[OriginalName("BufFuncType_RandomShiftSingleBySelfOnStage")]
	BufFuncType_RandomShiftSingleBySelfOnStage = 104,
	[OriginalName("BufFuncType_RandomShiftSingleAfterCastSkill")]
	BufFuncType_RandomShiftSingleAfterCastSkill = 105,
	[OriginalName("BufFuncType_ReduceBufLvlAfterCastSkill")]
	BufFuncType_ReduceBufLvlAfterCastSkill = 106,
	[OriginalName("BufFuncType_PassiveMoveByTargetAfterCastSkill")]
	BufFuncType_PassiveMoveByTargetAfterCastSkill = 107,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillByPetsOnStage")]
	BufFuncType_RemoveCD4ActiveSkillByPetsOnStage = 108,
	[OriginalName("BufFuncType_AddAnger4CurActiveSkillAfterCastSkill")]
	BufFuncType_AddAnger4CurActiveSkillAfterCastSkill = 109,
	[OriginalName("BufFuncType_RemoveCD4CurActiveAOESkill")]
	BufFuncType_RemoveCD4CurActiveAOESkill = 110,
	[OriginalName("BufFuncType_ReplaceOtherBySelfAfterCastSkill")]
	BufFuncType_ReplaceOtherBySelfAfterCastSkill = 111,
	[OriginalName("BufFuncType_ReplaceOnDeath")]
	BufFuncType_ReplaceOnDeath = 112,
	[OriginalName("BufFuncType_ExtraSkill")]
	BufFuncType_ExtraSkill = 113,
	[OriginalName("BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill")]
	BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill = 114,
	[OriginalName("BufFuncType_PropertiesModifyCombatByOtherCharacter")]
	BufFuncType_PropertiesModifyCombatByOtherCharacter = 115,
	[OriginalName("BufFuncType_ReviveAfterDeadFinal")]
	BufFuncType_ReviveAfterDeadFinal = 116,
	[OriginalName("BufFuncType_PropertiesModifyCombatBySrcHpLoss")]
	BufFuncType_PropertiesModifyCombatBySrcHpLoss = 117,
	[OriginalName("BufFuncType_PropertiesModifyCombatBySrcHpRemain")]
	BufFuncType_PropertiesModifyCombatBySrcHpRemain = 118,
	[OriginalName("BufFuncType_DuplicateBufAfterCastSkill")]
	BufFuncType_DuplicateBufAfterCastSkill = 119,
	[OriginalName("BufFuncType_DuplicateBufBeforeCastSkill")]
	BufFuncType_DuplicateBufBeforeCastSkill = 120,
	[OriginalName("BufFuncType_DuplicateBufBySelfAfterCastSkill")]
	BufFuncType_DuplicateBufBySelfAfterCastSkill = 121,
	[OriginalName("BufFuncType_ReplaceOtherBySelfOnStage")]
	BufFuncType_ReplaceOtherBySelfOnStage = 122,
	[OriginalName("BufFuncType_HealBySelfAndFacilitieOnStage")]
	BufFuncType_HealBySelfAndFacilitieOnStage = 123,
	[OriginalName("BufFuncType_SummonAfterCastSkill")]
	BufFuncType_SummonAfterCastSkill = 124,
	[OriginalName("BufFuncType_CreateSPLandformAfterCastSkill")]
	BufFuncType_CreateSPLandformAfterCastSkill = 125,
	[OriginalName("BufFuncType_BanlanceHpOnStage")]
	BufFuncType_BanlanceHpOnStage = 126,
	[OriginalName("BufFuncType_MetamorphosisImm")]
	BufFuncType_MetamorphosisImm = 127,
	[OriginalName("BufFuncType_DamageSrcActorAfterCastSkill")]
	BufFuncType_DamageSrcActorAfterCastSkill = 128,
	[OriginalName("BufFuncType_DisperseSrcActorBufAfterCastSkill")]
	BufFuncType_DisperseSrcActorBufAfterCastSkill = 129,
	[OriginalName("BufFuncType_HealBySelfImm")]
	BufFuncType_HealBySelfImm = 130,
	[OriginalName("BufFuncType_AttachBufAfterRevive")]
	BufFuncType_AttachBufAfterRevive = 131,
	[OriginalName("BufFuncType_BanlanceHpAndHealByMagitAttackOnStage")]
	BufFuncType_BanlanceHpAndHealByMagitAttackOnStage = 132,
	[OriginalName("BufFuncType_Heal4SelfBySrcActorAfterCastSkill")]
	BufFuncType_Heal4SelfBySrcActorAfterCastSkill = 133,
	[OriginalName("BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill")]
	BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill = 134,
	[OriginalName("BufFuncType_ProvideExtraBufWhenAttachBuf")]
	BufFuncType_ProvideExtraBufWhenAttachBuf = 135,
	[OriginalName("BufFuncType_Heal4SelfByHitNumberAfterCastSkill")]
	BufFuncType_Heal4SelfByHitNumberAfterCastSkill = 136,
	[OriginalName("BufFuncType_ImmuneSelectSrcActor")]
	BufFuncType_ImmuneSelectSrcActor = 137,
	[OriginalName("BufFuncType_PropertiesModifyCombatByBufCategorySet")]
	BufFuncType_PropertiesModifyCombatByBufCategorySet = 138,
	[OriginalName("BufFuncType_PropertiesModifyCombatByAttackTargetHpRemain")]
	BufFuncType_PropertiesModifyCombatByAttackTargetHpRemain = 139,
	[OriginalName("BufFuncType_Heal4SrcActorBySelfOnStage")]
	BufFuncType_Heal4SrcActorBySelfOnStage = 140,
	[OriginalName("BufFuncType_SummonByTargetAfterCastSkill")]
	BufFuncType_SummonByTargetAfterCastSkill = 141,
	[OriginalName("BufFuncType_AttachBuf4SelfFromAccumulatedMovement")]
	BufFuncType_AttachBuf4SelfFromAccumulatedMovement = 142,
	[OriginalName("BufFuncType_ReduceBufLvlOnStage")]
	BufFuncType_ReduceBufLvlOnStage = 143,
	[OriginalName("BufFuncType_AttachBuf2OpponentsOnDeath")]
	BufFuncType_AttachBuf2OpponentsOnDeath = 144,
	[OriginalName("BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe")]
	BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe = 145,
	[OriginalName("BufFuncType_CanGuardAttack")]
	BufFuncType_CanGuardAttack = 146,
	[OriginalName("BufFuncType_Damage4SelfImm")]
	BufFuncType_Damage4SelfImm = 147,
	[OriginalName("BufFuncType_PassiveMoveBySelfImm")]
	BufFuncType_PassiveMoveBySelfImm = 148,
	[OriginalName("BufFuncType_AttachBuf2SrcActorAfterCastSkill")]
	BufFuncType_AttachBuf2SrcActorAfterCastSkill = 149,
	[OriginalName("BufFuncType_AttachBuf2SrcActorOnStage")]
	BufFuncType_AttachBuf2SrcActorOnStage = 150,
	[OriginalName("BufFuncType_Damage4ActionInitiatorImm")]
	BufFuncType_Damage4ActionInitiatorImm = 151,
	[OriginalName("BufFuncType_AttachBuf4SelfBeforeAnyoneActionExec")]
	BufFuncType_AttachBuf4SelfBeforeAnyoneActionExec = 152,
	[OriginalName("BufFuncType_TriggerBuffBeforeCastSkill")]
	BufFuncType_TriggerBuffBeforeCastSkill = 153,
	[OriginalName("BufFuncType_PassiveMoveActionInitiatorImm")]
	BufFuncType_PassiveMoveActionInitiatorImm = 154,
	[OriginalName("BufFuncType_PropertiesModifyCombatByOtherCharacterSkillCDNum")]
	BufFuncType_PropertiesModifyCombatByOtherCharacterSkillCDNum = 155,
	[OriginalName("BufFuncType_AttachBuf4SelfOnExtraAction")]
	BufFuncType_AttachBuf4SelfOnExtraAction = 156,
	[OriginalName("BufFuncType_PauseBufTicking")]
	BufFuncType_PauseBufTicking = 157,
	[OriginalName("BufFuncType_AttachBuf4SelfOnDefaultActorActive")]
	BufFuncType_AttachBuf4SelfOnDefaultActorActive = 158,
	[OriginalName("BufFuncType_TriggerBuffAfterCastSkill")]
	BufFuncType_TriggerBuffAfterCastSkill = 159,
	[OriginalName("BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill")]
	BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill = 160,
	[OriginalName("BufFuncType_AddAnger4MyAngerSkillImm")]
	BufFuncType_AddAnger4MyAngerSkillImm = 161,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2")]
	BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2 = 162,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillImmVersion2")]
	BufFuncType_RemoveCD4ActiveSkillImmVersion2 = 163,
	[OriginalName("BufFuncType_ExtraSkillListActionEnd")]
	BufFuncType_ExtraSkillListActionEnd = 164,
	[OriginalName("BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill")]
	BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill = 165,
	[OriginalName("BufFuncType_ReplaceBufBySelfAfterCastSkill")]
	BufFuncType_ReplaceBufBySelfAfterCastSkill = 166,
	[OriginalName("BufFuncType_AttachBufByTargetOnStage")]
	BufFuncType_AttachBufByTargetOnStage = 167,
	[OriginalName("BufFuncType_HealByTargetOnStage")]
	BufFuncType_HealByTargetOnStage = 168,
	[OriginalName("BufFuncType_AttachBufBySpecialActorOnStage")]
	BufFuncType_AttachBufBySpecialActorOnStage = 169,
	[OriginalName("BufFuncType_HealBySpecialActorOnStage")]
	BufFuncType_HealBySpecialActorOnStage = 170,
	[OriginalName("BufFuncType_AttachBufBySpecialActorAfterCastSkill")]
	BufFuncType_AttachBufBySpecialActorAfterCastSkill = 171,
	[OriginalName("BufFuncType_DamageBySpecialActorAfterCastSkill")]
	BufFuncType_DamageBySpecialActorAfterCastSkill = 172,
	[OriginalName("BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill")]
	BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill = 173,
	[OriginalName("BufFuncType_AttachBuf2SrcActorBeforeCastSkill")]
	BufFuncType_AttachBuf2SrcActorBeforeCastSkill = 174,
	[OriginalName("BufFuncType_TriggerBuffImm")]
	BufFuncType_TriggerBuffImm = 175,
	[OriginalName("BufFuncType_AttachBuf2SrcActorImm")]
	BufFuncType_AttachBuf2SrcActorImm = 176,
	[OriginalName("BufFuncType_SummonFacilityBySelfBeforeCastSkill")]
	BufFuncType_SummonFacilityBySelfBeforeCastSkill = 177,
	[OriginalName("BufFuncType_DeleteFacilityBySelfImm")]
	BufFuncType_DeleteFacilityBySelfImm = 178,
	[OriginalName("BufFuncType_SummonFacilitiesBySelfOnStage")]
	BufFuncType_SummonFacilitiesBySelfOnStage = 179,
	[OriginalName("BufFuncType_DamageByTargetImm")]
	BufFuncType_DamageByTargetImm = 180,
	[OriginalName("BufFuncType_ExtraActive2Other")]
	BufFuncType_ExtraActive2Other = 181,
	[OriginalName("BufFuncType_DivertBufBeforeCastSkill")]
	BufFuncType_DivertBufBeforeCastSkill = 182,
	[OriginalName("BufFuncType_ExtraMoveVersion2")]
	BufFuncType_ExtraMoveVersion2 = 183,
	[OriginalName("BufFuncType_DamageBySelfImm")]
	BufFuncType_DamageBySelfImm = 184,
	[OriginalName("BufFuncType_SummonWeatherBufAfterCastSkill")]
	BufFuncType_SummonWeatherBufAfterCastSkill = 185,
	[OriginalName("BufFuncType_TriggerOnlyByTriggerBuff")]
	BufFuncType_TriggerOnlyByTriggerBuff = 186,
	[OriginalName("BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe")]
	BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe = 187,
	[OriginalName("BufFuncType_DivertBufBySelfOnStage")]
	BufFuncType_DivertBufBySelfOnStage = 188,
	[OriginalName("BufFuncType_DivertBufAfterCastSkill")]
	BufFuncType_DivertBufAfterCastSkill = 189,
	[OriginalName("BufFuncType_ReplaceBufImmVersion2")]
	BufFuncType_ReplaceBufImmVersion2 = 190,
	[OriginalName("BufFuncType_AttachBufAfterCastSkillStage2")]
	BufFuncType_AttachBufAfterCastSkillStage2 = 191,
	[OriginalName("BufFuncType_BloodSuckImm")]
	BufFuncType_BloodSuckImm = 192,
	[OriginalName("BufFuncType_DuplicateBufBySelfImm")]
	BufFuncType_DuplicateBufBySelfImm = 193,
	[OriginalName("BufFuncType_AttachBufAfterCastSkillVersion2")]
	BufFuncType_AttachBufAfterCastSkillVersion2 = 194,
	[OriginalName("BufFuncType_PreventDisperseBufProcessWithBufLevel")]
	BufFuncType_PreventDisperseBufProcessWithBufLevel = 195,
	[OriginalName("BufFuncType_NoSensation")]
	BufFuncType_NoSensation = 196,
	[OriginalName("BufFuncType_KillMeOnStage")]
	BufFuncType_KillMeOnStage = 197,
	[OriginalName("BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange")]
	BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange = 198,
	[OriginalName("BufFuncType_SkillCanBeATrigerSrcFinalDamageMult")]
	BufFuncType_SkillCanBeATrigerSrcFinalDamageMult = 199,
	[OriginalName("BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent")]
	BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent = 200,
	[OriginalName("BufFuncType_DamageBySelfByStoreValueBuffPercentImm")]
	BufFuncType_DamageBySelfByStoreValueBuffPercentImm = 201,
	[OriginalName("BufFuncType_StoreValueForShow")]
	BufFuncType_StoreValueForShow = 202,
	[OriginalName("BufFuncType_AttachBuf2MyKillerOnDeath")]
	BufFuncType_AttachBuf2MyKillerOnDeath = 203,
	[OriginalName("BufFuncType_AttachBuf4SelfByMovePassThroughTargetImm")]
	BufFuncType_AttachBuf4SelfByMovePassThroughTargetImm = 204,
	[OriginalName("BufFuncType_StealBuffByMovePassThroughTargetImm")]
	BufFuncType_StealBuffByMovePassThroughTargetImm = 205,
	[OriginalName("BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget")]
	BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget = 206,
	[OriginalName("BufFuncType_StealBuffAfterCastSkillByDamangeTarget")]
	BufFuncType_StealBuffAfterCastSkillByDamangeTarget = 207,
	[OriginalName("BufFuncType_AttachBufBySpecialActorImm")]
	BufFuncType_AttachBufBySpecialActorImm = 208,
	[OriginalName("BufFuncType_SpreadBufBySelfOnStage")]
	BufFuncType_SpreadBufBySelfOnStage = 209,
	[OriginalName("BufFuncType_CreateGroundBufBySpecialActorImm")]
	BufFuncType_CreateGroundBufBySpecialActorImm = 210,
	[OriginalName("BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill")]
	BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill = 211,
	[OriginalName("BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill")]
	BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill = 212,
	[OriginalName("BufFuncType_CleanMovePassThroughInfoImm")]
	BufFuncType_CleanMovePassThroughInfoImm = 213,
	[OriginalName("BufFuncType_ModifyP1OnExtraAction")]
	BufFuncType_ModifyP1OnExtraAction = 214,
	[OriginalName("BufFuncType_DamageBySpecialActorImm")]
	BufFuncType_DamageBySpecialActorImm = 215,
	[OriginalName("BufFuncType_DisperseSrcActorBufOnStage")]
	BufFuncType_DisperseSrcActorBufOnStage = 216,
	[OriginalName("BufFuncType_DisperseSrcActorBufImm")]
	BufFuncType_DisperseSrcActorBufImm = 217,
	[OriginalName("BufFuncType_DisperseBufBySelfImm")]
	BufFuncType_DisperseBufBySelfImm = 218,
	[OriginalName("BufFuncType_SpreadBufBySelf")]
	BufFuncType_SpreadBufBySelf = 219,
	[OriginalName("BufFuncType_MovementLimit")]
	BufFuncType_MovementLimit = 220,
	[OriginalName("BufFuncType_SummonFacilitiesBySpecialActorImm")]
	BufFuncType_SummonFacilitiesBySpecialActorImm = 221,
	[OriginalName("BufFuncType_AttachBuf4SelfByPosChange")]
	BufFuncType_AttachBuf4SelfByPosChange = 222,
	[OriginalName("BufFuncType_AttachBufByTargetImm")]
	BufFuncType_AttachBufByTargetImm = 223,
	[OriginalName("BufFuncType_TurnBackTime")]
	BufFuncType_TurnBackTime = 224,
	[OriginalName("BufFuncType_RemoveTrigerCD4BufByBufIdImm")]
	BufFuncType_RemoveTrigerCD4BufByBufIdImm = 225,
	[OriginalName("BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget")]
	BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget = 226,
	[OriginalName("BufFuncType_ExtraActive2OtherImm")]
	BufFuncType_ExtraActive2OtherImm = 227,
	[OriginalName("BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill")]
	BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill = 228,
	[OriginalName("BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget")]
	BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget = 229,
	[OriginalName("BufFuncType_AttachBufOrConvertBySelfImm")]
	BufFuncType_AttachBufOrConvertBySelfImm = 230,
	[OriginalName("BufFuncType_Replace4SelfImm")]
	BufFuncType_Replace4SelfImm = 231,
	[OriginalName("BufFuncType_DeleteFacilityAndGroundBuffImm")]
	BufFuncType_DeleteFacilityAndGroundBuffImm = 232,
	[OriginalName("BufFuncType_BanSpecificActiveSkillBySkillGroup")]
	BufFuncType_BanSpecificActiveSkillBySkillGroup = 233,
	[OriginalName("BufFuncType_BanSpecificPassiveSkill")]
	BufFuncType_BanSpecificPassiveSkill = 234,
	[OriginalName("BufFuncType_AttachBuf2EnemyThreeSameColorNeighborsImm")]
	BufFuncType_AttachBuf2EnemyThreeSameColorNeighborsImm = 235,
	[OriginalName("BufFuncType_Damage4EnemyThreeSameColorNeighborsImm")]
	BufFuncType_Damage4EnemyThreeSameColorNeighborsImm = 236,
	[OriginalName("BufFuncType_ReduceBufLvlImm")]
	BufFuncType_ReduceBufLvlImm = 237,
	[OriginalName("BufFuncType_StoreValueDamageValueChangeTo")]
	BufFuncType_StoreValueDamageValueChangeTo = 238,
	[OriginalName("BufFuncType_ChangeBufLifetimeImm")]
	BufFuncType_ChangeBufLifetimeImm = 239,
	[OriginalName("BufFuncType_RankUpBuf2OtherBufImm")]
	BufFuncType_RankUpBuf2OtherBufImm = 240,
	[OriginalName("BufFuncType_DamageBySelfHurtAfterCastSkill")]
	BufFuncType_DamageBySelfHurtAfterCastSkill = 241,
	[OriginalName("BufFuncType_ExchangeHpImm")]
	BufFuncType_ExchangeHpImm = 242,
	[OriginalName("BufFuncType_StealBuffBySelfImm")]
	BufFuncType_StealBuffBySelfImm = 243,
	[OriginalName("BufFuncType_AttachBuf4SelfOnExtraActive")]
	BufFuncType_AttachBuf4SelfOnExtraActive = 244,
	[OriginalName("BufFuncType_SummonFacilitieInSkillEdgeGridForRhombus")]
	BufFuncType_SummonFacilitieInSkillEdgeGridForRhombus = 245,
	[OriginalName("BufFuncType_SummonFacilitieInSkillEdgeGridForSquare")]
	BufFuncType_SummonFacilitieInSkillEdgeGridForSquare = 246,
	[OriginalName("BufFuncType_RecalcMovePointImm")]
	BufFuncType_RecalcMovePointImm = 247,
	[OriginalName("BufFuncType_Zoc")]
	BufFuncType_Zoc = 248,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillBySkillIdImm")]
	BufFuncType_RemoveCD4ActiveSkillBySkillIdImm = 249,
	[OriginalName("BufFuncType_CreateSPLandformByMove")]
	BufFuncType_CreateSPLandformByMove = 250,
	[OriginalName("BufFuncType_SignChange")]
	BufFuncType_SignChange = 251,
	[OriginalName("BufFuncType_SkillBatchChange")]
	BufFuncType_SkillBatchChange = 252,
	[OriginalName("BufFuncType_PropertiesModifyCombatConversionBySrcActor")]
	BufFuncType_PropertiesModifyCombatConversionBySrcActor = 253,
	[OriginalName("BufFuncType_ShieldHeal4SelfImm")]
	BufFuncType_ShieldHeal4SelfImm = 254,
	[OriginalName("BufFuncType_ShieldLifetimeChange4SelfImm")]
	BufFuncType_ShieldLifetimeChange4SelfImm = 255,
	[OriginalName("BufFuncType_LifetimeNotReduceAfterPostImm")]
	BufFuncType_LifetimeNotReduceAfterPostImm = 256,
	[OriginalName("BufFuncType_ShieldHeal4SelfImmVersion2")]
	BufFuncType_ShieldHeal4SelfImmVersion2 = 257,
	[OriginalName("BufFuncType_SummonDuplicatedActorOnStage")]
	BufFuncType_SummonDuplicatedActorOnStage = 258,
	[OriginalName("BufFuncType_SummonDuplicatedActorAfterCastSkill")]
	BufFuncType_SummonDuplicatedActorAfterCastSkill = 259,
	[OriginalName("BufFuncType_SummonWeatherBufOnStage")]
	BufFuncType_SummonWeatherBufOnStage = 260,
	[OriginalName("BufFuncType_AddEnergy4MyFaBaoSkillImm")]
	BufFuncType_AddEnergy4MyFaBaoSkillImm = 261,
	[OriginalName("BufFuncType_StoreValueofSpecialActorSkillParamImm")]
	BufFuncType_StoreValueofSpecialActorSkillParamImm = 262,
	[OriginalName("BufFuncType_SetSkillParamofSkillIDByStoreValue")]
	BufFuncType_SetSkillParamofSkillIDByStoreValue = 263,
	[OriginalName("BufFuncType_RemoveCD4ArtifactActiveSkillImm")]
	BufFuncType_RemoveCD4ArtifactActiveSkillImm = 264,
	[OriginalName("BufFuncType_DivertBuf2SrcActorAfterCastSkill")]
	BufFuncType_DivertBuf2SrcActorAfterCastSkill = 265,
	[OriginalName("BufFuncType_DeleteFacilityAndGroundBuffOnStage")]
	BufFuncType_DeleteFacilityAndGroundBuffOnStage = 266,
	[OriginalName("BufFuncType_HealSpecialActorByHurtImm")]
	BufFuncType_HealSpecialActorByHurtImm = 267,
	[OriginalName("BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2")]
	BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2 = 268,
	[OriginalName("BufFuncType_HealBySelfByStoreValueBuffPercentImm")]
	BufFuncType_HealBySelfByStoreValueBuffPercentImm = 269,
	[OriginalName("BufFuncType_ChangeAllGroundImm")]
	BufFuncType_ChangeAllGroundImm = 270,
	[OriginalName("BufFuncType_HealSpecialActorByHurtAfterCastSkill")]
	BufFuncType_HealSpecialActorByHurtAfterCastSkill = 271,
	[OriginalName("BufFuncType_AddStoreValueBySpecialActorImm")]
	BufFuncType_AddStoreValueBySpecialActorImm = 272,
	[OriginalName("BufFuncType_PassiveGuardAttack")]
	BufFuncType_PassiveGuardAttack = 273,
	[OriginalName("BufFuncType_SpecialShieldChangeImm")]
	BufFuncType_SpecialShieldChangeImm = 274,
	[OriginalName("BufFuncType_MovementLimitToSpecialActor")]
	BufFuncType_MovementLimitToSpecialActor = 275,
	[OriginalName("BufFuncType_PropertiesModifyCombatByOtherCharacterProperties")]
	BufFuncType_PropertiesModifyCombatByOtherCharacterProperties = 276,
	[OriginalName("BufFuncType_CreateGroundBufBySelfImm")]
	BufFuncType_CreateGroundBufBySelfImm = 277,
	[OriginalName("BufFuncType_SpreadBufBySelfOnDeath")]
	BufFuncType_SpreadBufBySelfOnDeath = 278,
	[OriginalName("BufFuncType_ChangeBufLifetimeOnStage")]
	BufFuncType_ChangeBufLifetimeOnStage = 279,
	[OriginalName("BufFuncType_DamageShareByOtherAfterCastSkill")]
	BufFuncType_DamageShareByOtherAfterCastSkill = 280,
	[OriginalName("BufFuncType_AddEnergy4MyHuanShouImm")]
	BufFuncType_AddEnergy4MyHuanShouImm = 281,
	[OriginalName("BufFuncType_BanCreateFacilityAndGround")]
	BufFuncType_BanCreateFacilityAndGround = 282,
	[OriginalName("BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill")]
	BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill = 283,
	[OriginalName("BufFuncType_AddMovementByShape")]
	BufFuncType_AddMovementByShape = 284,
	[OriginalName("BufFuncType_SpreadBufBySelfImm")]
	BufFuncType_SpreadBufBySelfImm = 285,
	[OriginalName("BufFuncType_MoveableExtraGrid")]
	BufFuncType_MoveableExtraGrid = 286,
	[OriginalName("BufFuncType_TriggerBuffBySelfOnStage")]
	BufFuncType_TriggerBuffBySelfOnStage = 287,
	[OriginalName("BufFuncType_DetachBufImm")]
	BufFuncType_DetachBufImm = 288,
	[OriginalName("BufFuncType_Damage4SelfOnFatigue")]
	BufFuncType_Damage4SelfOnFatigue = 289,
	[OriginalName("BufFuncType_AttachBuf4SelfOnShieldBreak")]
	BufFuncType_AttachBuf4SelfOnShieldBreak = 290,
	[OriginalName("BufFuncType_AttachGridBuf")]
	BufFuncType_AttachGridBuf = 291,
	[OriginalName("BufFuncType_NoSensationCategorySet")]
	BufFuncType_NoSensationCategorySet = 292,
	[OriginalName("BufFuncType_PassiveMoveByDirImm")]
	BufFuncType_PassiveMoveByDirImm = 293,
	[OriginalName("BufFuncType_DamageBySelfByShieldAfterCastSkill")]
	BufFuncType_DamageBySelfByShieldAfterCastSkill = 294,
	[OriginalName("BufFuncType_PropertiesModifyCombatBySrcMaxHp")]
	BufFuncType_PropertiesModifyCombatBySrcMaxHp = 295,
	[OriginalName("BufFuncType_SummonFacilitiesBySpecialActorImmV2")]
	BufFuncType_SummonFacilitiesBySpecialActorImmV2 = 296,
	[OriginalName("BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent")]
	BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent = 297,
	[OriginalName("BufFuncType_DivertBufBySelfImm")]
	BufFuncType_DivertBufBySelfImm = 298,
	[OriginalName("BufFuncType_SyncHpBySelfImm")]
	BufFuncType_SyncHpBySelfImm = 299,
	[OriginalName("BufFuncType_YinYangDivertOnStage")]
	BufFuncType_YinYangDivertOnStage = 300,
	[OriginalName("BufFuncType_TransformToCharacterImm")]
	BufFuncType_TransformToCharacterImm = 301,
	[OriginalName("BufFuncType_TransformToCharacterBack")]
	BufFuncType_TransformToCharacterBack = 302,
	[OriginalName("BufFuncType_ReplaceOnDeathWithBuf")]
	BufFuncType_ReplaceOnDeathWithBuf = 303,
	[OriginalName("BufFuncType_TransformToCharacterNewImm")]
	BufFuncType_TransformToCharacterNewImm = 304,
	[OriginalName("BufFuncType_BounceFlyingObjectHit")]
	BufFuncType_BounceFlyingObjectHit = 305,
	[OriginalName("BufFuncType_SummonImm")]
	BufFuncType_SummonImm = 306,
	[OriginalName("BufFuncType_ExchangeCdImm")]
	BufFuncType_ExchangeCdImm = 307,
	[OriginalName("BufFuncType_AttachBufBySelfToFacilitieOnStage")]
	BufFuncType_AttachBufBySelfToFacilitieOnStage = 308,
	[OriginalName("BufFuncType_ShieldHealBySelfImm")]
	BufFuncType_ShieldHealBySelfImm = 309,
	[OriginalName("BufFuncType_AttachBuffByMovePassThroughTargetImm")]
	BufFuncType_AttachBuffByMovePassThroughTargetImm = 310,
	[OriginalName("BufFuncType_ChangeMoralePointImm")]
	BufFuncType_ChangeMoralePointImm = 311,
	[OriginalName("BufFuncType_SummonWeatherBufImm")]
	BufFuncType_SummonWeatherBufImm = 312,
	[OriginalName("BufFuncType_Damage2Heal")]
	BufFuncType_Damage2Heal = 313,
	[OriginalName("BufFuncType_ChangeBufLifetimeWhenAttachBuf")]
	BufFuncType_ChangeBufLifetimeWhenAttachBuf = 314,
	[OriginalName("BufFuncType_RankUpBuf2OtherBufWhenAttachBuf")]
	BufFuncType_RankUpBuf2OtherBufWhenAttachBuf = 315,
	[OriginalName("BufFuncType_CooperateAttackHitAndAttachBuf")]
	BufFuncType_CooperateAttackHitAndAttachBuf = 316,
	[OriginalName("BufFuncType_AttackAndBounceFlyingObjectHit")]
	BufFuncType_AttackAndBounceFlyingObjectHit = 317,
	[OriginalName("BufFuncType_AddTempSkill")]
	BufFuncType_AddTempSkill = 318,
	[OriginalName("BufFuncType_TransformToCharacterNew")]
	BufFuncType_TransformToCharacterNew = 319,
	[OriginalName("BufFuncType_ExtraHpBar")]
	BufFuncType_ExtraHpBar = 320,
	[OriginalName("BufFuncType_ChangeWeatherLifeTimeImm")]
	BufFuncType_ChangeWeatherLifeTimeImm = 321,
	[OriginalName("BufFuncType_ExtraSkillRange")]
	BufFuncType_ExtraSkillRange = 322,
	[OriginalName("BufFuncType_DirectionalChaos")]
	BufFuncType_DirectionalChaos = 323,
	[OriginalName("BufFuncType_TriggerBuffByCategoryImm")]
	BufFuncType_TriggerBuffByCategoryImm = 324,
	[OriginalName("BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent")]
	BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent = 325,
	[OriginalName("BufFuncType_MovementLimitBySpecialActor")]
	BufFuncType_MovementLimitBySpecialActor = 326,
	[OriginalName("BufFuncType_FixBufOnBufAttach")]
	BufFuncType_FixBufOnBufAttach = 327,
	[OriginalName("BufFuncType_PassiveMoveImm")]
	BufFuncType_PassiveMoveImm = 328,
	[OriginalName("BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage")]
	BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage = 329,
	[OriginalName("BufFuncType_GodDemonBatch")]
	BufFuncType_GodDemonBatch = 330,
	[OriginalName("BufFuncType_DamageBySelfByStoreValueBuffPercentTriggerable")]
	BufFuncType_DamageBySelfByStoreValueBuffPercentTriggerable = 331,
	[OriginalName("BufFuncType_DamageByTargetLocationAfterOtherCastSkill")]
	BufFuncType_DamageByTargetLocationAfterOtherCastSkill = 332,
	[OriginalName("BufFuncType_UpdateTargetCollectorRange")]
	BufFuncType_UpdateTargetCollectorRange = 333,
	[OriginalName("BufFuncType_ChangeMoveType")]
	BufFuncType_ChangeMoveType = 334,
	[OriginalName("BufFuncType_ShieldHeal4SelfOnOverHeal")]
	BufFuncType_ShieldHeal4SelfOnOverHeal = 335,
	[OriginalName("BufFuncType_DamageBySelfByShieldBeforeCastSkill")]
	BufFuncType_DamageBySelfByShieldBeforeCastSkill = 336,
	[OriginalName("BufFuncType_RemoveCD4TargetSwapSkill")]
	BufFuncType_RemoveCD4TargetSwapSkill = 337,
	[OriginalName("BufFuncType_AIMovementLimitToSourceActor")]
	BufFuncType_AIMovementLimitToSourceActor = 338,
	[OriginalName("BufFuncType_CostSelfHpImm")]
	BufFuncType_CostSelfHpImm = 339,
	[OriginalName("BufFuncType_RandomShiftSingleBySelfImm")]
	BufFuncType_RandomShiftSingleBySelfImm = 340,
	[OriginalName("BufFuncType_TeleportToRandomTargetImm")]
	BufFuncType_TeleportToRandomTargetImm = 341,
	[OriginalName("BufFuncType_BattleExpAddImm")]
	BufFuncType_BattleExpAddImm = 342,
	[OriginalName("BufFuncType_DisperseBuf4SelfImm")]
	BufFuncType_DisperseBuf4SelfImm = 343,
	[OriginalName("BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill")]
	BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill = 344,
	[OriginalName("BufFuncType_ChangeBufAccumulateLevelImm")]
	BufFuncType_ChangeBufAccumulateLevelImm = 345,
	[OriginalName("BufFuncType_SummonFacilitieInSkillVertexGrid")]
	BufFuncType_SummonFacilitieInSkillVertexGrid = 346,
	[OriginalName("BufFuncType_SummonFacilityImm")]
	BufFuncType_SummonFacilityImm = 347,
	[OriginalName("BufFuncType_TriggerFacilitieInTargetRangeImm")]
	BufFuncType_TriggerFacilitieInTargetRangeImm = 348,
	[OriginalName("BufFuncType_SyncBufBySelfImm")]
	BufFuncType_SyncBufBySelfImm = 349,
	[OriginalName("BufFuncType_ExtraFogVisualFieldRange")]
	BufFuncType_ExtraFogVisualFieldRange = 350,
	[OriginalName("BufFuncType_ClearFogInRange")]
	BufFuncType_ClearFogInRange = 351,
	[OriginalName("BufFuncType_ExclusiveCooperateDefend")]
	BufFuncType_ExclusiveCooperateDefend = 352,
	[OriginalName("BufFuncType_DepriveActionImm")]
	BufFuncType_DepriveActionImm = 353,
	[OriginalName("BufFuncType_AddOtherSkillCDAfterCastSkill")]
	BufFuncType_AddOtherSkillCDAfterCastSkill = 354,
	[OriginalName("BufFuncType_StealGroundBySelfImm")]
	BufFuncType_StealGroundBySelfImm = 355,
	[OriginalName("BufFuncType_StealAngerBySelfImm")]
	BufFuncType_StealAngerBySelfImm = 356,
	[OriginalName("BufFuncType_TeleportToRandomTargetAfterOtherCastSkill")]
	BufFuncType_TeleportToRandomTargetAfterOtherCastSkill = 357,
	[OriginalName("BufFuncType_AttachBufBySelfOnStageVersion2")]
	BufFuncType_AttachBufBySelfOnStageVersion2 = 358,
	[OriginalName("BufFuncType_DamageBySelfToDirectionAfterCastSkill")]
	BufFuncType_DamageBySelfToDirectionAfterCastSkill = 359,
	[OriginalName("BufFuncType_SummonFacilitieInSkillEdgeGridForDir")]
	BufFuncType_SummonFacilitieInSkillEdgeGridForDir = 360,
	[OriginalName("BufFuncType_PassiveMoveBySelfWithTargetsImm")]
	BufFuncType_PassiveMoveBySelfWithTargetsImm = 361,
	[OriginalName("BufFuncType_AttachBufOnBufAttach")]
	BufFuncType_AttachBufOnBufAttach = 362,
	[OriginalName("BufFuncType_AttachBufOnBufDisperse")]
	BufFuncType_AttachBufOnBufDisperse = 363,
	[OriginalName("BufFuncType_ActorShareHp")]
	BufFuncType_ActorShareHp = 364,
	[OriginalName("BufFuncType_BanCDByBuffLevel")]
	BufFuncType_BanCDByBuffLevel = 365,
	[OriginalName("BufFuncType_PropertiesModifyCombatByCustomLevel")]
	BufFuncType_PropertiesModifyCombatByCustomLevel = 366,
	[OriginalName("BufFuncType_DetachBufBySelfOnStage")]
	BufFuncType_DetachBufBySelfOnStage = 367,
	[OriginalName("BufFuncType_RemoveCD4CurActiveSkillImm")]
	BufFuncType_RemoveCD4CurActiveSkillImm = 368,
	[OriginalName("BufFuncType_StoreValueBySkillFromMoveGrids")]
	BufFuncType_StoreValueBySkillFromMoveGrids = 369,
	[OriginalName("BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage")]
	BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage = 370,
	[OriginalName("BufFuncType_GridBurstImm")]
	BufFuncType_GridBurstImm = 371,
	[OriginalName("BufFuncType_ConPassiveMoveAfterCastSkill")]
	BufFuncType_ConPassiveMoveAfterCastSkill = 372,
	[OriginalName("BufFuncType_SummonFacilitieInSkillTerminalGridForDir")]
	BufFuncType_SummonFacilitieInSkillTerminalGridForDir = 373,
	[OriginalName("BufFuncType_FixedAttackDirOnStage")]
	BufFuncType_FixedAttackDirOnStage = 374,
	[OriginalName("BufFuncType_ExtraActiveSelfImm")]
	BufFuncType_ExtraActiveSelfImm = 375,
	[OriginalName("BufFuncType_DivideMapAura")]
	BufFuncType_DivideMapAura = 376,
	[OriginalName("BufFuncType_DamageByFixedLocationAfterOtherCastSkill")]
	BufFuncType_DamageByFixedLocationAfterOtherCastSkill = 377,
	[OriginalName("BufFuncType_TriggerGarrisonAttack")]
	BufFuncType_TriggerGarrisonAttack = 378,
	[OriginalName("BufFuncType_DodgeAOE")]
	BufFuncType_DodgeAOE = 379,
	[OriginalName("BufFuncType_RetreatOnTwoStage")]
	BufFuncType_RetreatOnTwoStage = 380,
	[OriginalName("BufFuncType_RandomBounceFlyingObjectHit")]
	BufFuncType_RandomBounceFlyingObjectHit = 381,
	[OriginalName("BufFuncType_ReverseMoralePointImm")]
	BufFuncType_ReverseMoralePointImm = 382,
	[OriginalName("BufFuncType_Replace4Self2facilitiesImm")]
	BufFuncType_Replace4Self2facilitiesImm = 383,
	[OriginalName("BufFuncType_Replace4Self2CharactersImm")]
	BufFuncType_Replace4Self2CharactersImm = 384,
	[OriginalName("BufFuncType_DepriveSummonBySelfAfterCastSkill")]
	BufFuncType_DepriveSummonBySelfAfterCastSkill = 385,
	[OriginalName("BufFuncType_ReverseMoralePointPositiveAndNegativeImm")]
	BufFuncType_ReverseMoralePointPositiveAndNegativeImm = 386,
	[OriginalName("BufFuncType_SummonFacilityByShapeImm")]
	BufFuncType_SummonFacilityByShapeImm = 387,
	[OriginalName("BufFuncType_RecordDirectionAfterCastSkill")]
	BufFuncType_RecordDirectionAfterCastSkill = 388,
	[OriginalName("BufFuncType_PreventDeleteFacilitie")]
	BufFuncType_PreventDeleteFacilitie = 389,
	[OriginalName("BufFuncType_AddOriginalSkillCDImm")]
	BufFuncType_AddOriginalSkillCDImm = 390,
	[OriginalName("BufFuncType_DivideMapAuraFixedDir")]
	BufFuncType_DivideMapAuraFixedDir = 391,
	[OriginalName("BufFuncType_ChainDamage")]
	BufFuncType_ChainDamage = 392,
	[OriginalName("BufFuncType_IgnoreFacility")]
	BufFuncType_IgnoreFacility = 393,
	[OriginalName("BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill")]
	BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill = 394,
	[OriginalName("BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill")]
	BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill = 395,
	[OriginalName("BufFuncType_ExtraActiveSelfNewImm")]
	BufFuncType_ExtraActiveSelfNewImm = 398,
	[OriginalName("BufFuncType_DivertBufBySelf4ActionInitiatorImm")]
	BufFuncType_DivertBufBySelf4ActionInitiatorImm = 396,
	[OriginalName("BufFuncType_PassiveMoveFacilitieAfterCastSkill")]
	BufFuncType_PassiveMoveFacilitieAfterCastSkill = 397,
	[OriginalName("BufFuncType_LingMaiGuanZhu")]
	BufFuncType_LingMaiGuanZhu = 399,
	[OriginalName("BufFuncType_DamageBySPLandOnStage")]
	BufFuncType_DamageBySPLandOnStage = 400,
	[OriginalName("BufFuncType_CreateGroundBufBetweenOwnerAndSrcImm")]
	BufFuncType_CreateGroundBufBetweenOwnerAndSrcImm = 402,
	[OriginalName("BufFuncType_SummonBySrcImm")]
	BufFuncType_SummonBySrcImm = 403,
	[OriginalName("BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill")]
	BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill = 401,
	[OriginalName("BufFuncType_AttachBufBetweenMasterAndSummonsOnStage")]
	BufFuncType_AttachBufBetweenMasterAndSummonsOnStage = 404,
	[OriginalName("BufFuncType_ReplaceOnMasterRevive")]
	BufFuncType_ReplaceOnMasterRevive = 405,
	[OriginalName("BufFuncType_MirrorSkill")]
	BufFuncType_MirrorSkill = 406,
	[OriginalName("BufFuncType_ReduceCooperateDefend")]
	BufFuncType_ReduceCooperateDefend = 407,
	[OriginalName("BufFuncType_ChangeFacilitieStateOnGroundBuf")]
	BufFuncType_ChangeFacilitieStateOnGroundBuf = 408,
	[OriginalName("BufFuncType_DepriveExtraActiveImm")]
	BufFuncType_DepriveExtraActiveImm = 411,
	[OriginalName("BufFuncType_SummonEnclosureBufImm")]
	BufFuncType_SummonEnclosureBufImm = 409,
	[OriginalName("BufFuncType_SummonEnclosureBufOnStage")]
	BufFuncType_SummonEnclosureBufOnStage = 410,
	[OriginalName("BufFuncType_ChangeEnclosureLifeTimeImm")]
	BufFuncType_ChangeEnclosureLifeTimeImm = 412,
	[OriginalName("BufFuncType_SummonFacilitiesBySelfImm")]
	BufFuncType_SummonFacilitiesBySelfImm = 413,
	[OriginalName("BufFuncType_CreateAreaBySelfLocation")]
	BufFuncType_CreateAreaBySelfLocation = 414,
	[OriginalName("BufFuncType_DodgeBySkillGroup")]
	BufFuncType_DodgeBySkillGroup = 418
}

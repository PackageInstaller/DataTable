using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouRelicsFuncType
{
	[OriginalName("XiyouRelicsFuncType_None")]
	XiyouRelicsFuncType_None,
	[OriginalName("XiyouRelicsFuncType_LuckyOpenCardPackage")]
	XiyouRelicsFuncType_LuckyOpenCardPackage,
	[OriginalName("XiyouRelicsFuncType_AddBattleAssist")]
	XiyouRelicsFuncType_AddBattleAssist,
	[OriginalName("XiyouRelicsFuncType_ShopItemPriceFix")]
	XiyouRelicsFuncType_ShopItemPriceFix,
	[OriginalName("XiyouRelicsFuncType_MonsterRefinerRecoverFix")]
	XiyouRelicsFuncType_MonsterRefinerRecoverFix,
	[OriginalName("XiyouRelicsFuncType_LuckyOpenProbabilityFix")]
	XiyouRelicsFuncType_LuckyOpenProbabilityFix,
	[OriginalName("XiyouRelicsFuncType_GoldGetFix")]
	XiyouRelicsFuncType_GoldGetFix,
	[OriginalName("XiyouRelicsFuncType_SouShenBuf")]
	XiyouRelicsFuncType_SouShenBuf,
	[OriginalName("XiyouRelicsFuncType_AttachBufToMonsterRefiner")]
	XiyouRelicsFuncType_AttachBufToMonsterRefiner,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectOnEnterWayPoint")]
	XiyouRelicsFuncType_TriggerEffectOnEnterWayPoint,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectOnOpenCardPack")]
	XiyouRelicsFuncType_TriggerEffectOnOpenCardPack,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectImm")]
	XiyouRelicsFuncType_TriggerEffectImm,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectOnBattleStart")]
	XiyouRelicsFuncType_TriggerEffectOnBattleStart,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithGoldLimit")]
	XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithGoldLimit,
	[OriginalName("XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithCardPackCoinLimit")]
	XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithCardPackCoinLimit,
	[OriginalName("XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack")]
	XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack,
	[OriginalName("XiyouRelicsFuncType_CardPackCoinReplaceGold")]
	XiyouRelicsFuncType_CardPackCoinReplaceGold,
	[OriginalName("XiyouRelicsFuncType_GoodLuckCharmByHp")]
	XiyouRelicsFuncType_GoodLuckCharmByHp,
	[OriginalName("XiyouRelicsFuncType_BufToMonsterRefinerByCoin")]
	XiyouRelicsFuncType_BufToMonsterRefinerByCoin,
	[OriginalName("XiyouRelicsFuncType_StashManaPoint")]
	XiyouRelicsFuncType_StashManaPoint,
	[OriginalName("XiyouRelicsFuncType_GetSameCardPackProbabilityWhenOpen")]
	XiyouRelicsFuncType_GetSameCardPackProbabilityWhenOpen,
	[OriginalName("XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner")]
	XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner,
	[OriginalName("XiyouRelicsFuncType_GetCardAfterBattleStart")]
	XiyouRelicsFuncType_GetCardAfterBattleStart,
	[OriginalName("XiyouRelicsFuncType_FixHpMax")]
	XiyouRelicsFuncType_FixHpMax,
	[OriginalName("XiyouRelicsFuncType_GrowAndFixHpMax")]
	XiyouRelicsFuncType_GrowAndFixHpMax
}

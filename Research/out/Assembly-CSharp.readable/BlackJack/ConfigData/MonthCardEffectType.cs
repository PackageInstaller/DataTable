using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MonthCardEffectType
{
	[OriginalName("MonthCardEffectType_Invalid")]
	MonthCardEffectType_Invalid,
	[OriginalName("MonthCardEffectType_SecretsDailySweepTime")]
	MonthCardEffectType_SecretsDailySweepTime,
	[OriginalName("MonthCardEffectType_SpiritLightRewardTimes")]
	MonthCardEffectType_SpiritLightRewardTimes,
	[OriginalName("MonthCardEffectType_CreateLifeRewardTimes")]
	MonthCardEffectType_CreateLifeRewardTimes,
	[OriginalName("MonthCardEffectType_ExpInstanceRewardTimes")]
	MonthCardEffectType_ExpInstanceRewardTimes,
	[OriginalName("MonthCardEffectType_RegretTimes")]
	MonthCardEffectType_RegretTimes,
	[OriginalName("MonthCardEffectType_JiuruTowerMainTowerSweepTimes")]
	MonthCardEffectType_JiuruTowerMainTowerSweepTimes,
	[OriginalName("MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes")]
	MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes,
	[OriginalName("MonthCardEffectType_CliqueChallengeCollectMaxTimes")]
	MonthCardEffectType_CliqueChallengeCollectMaxTimes,
	[OriginalName("MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes")]
	MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes,
	[OriginalName("MonthCardEffectType_CliqueChallengeSweepMaxTimes")]
	MonthCardEffectType_CliqueChallengeSweepMaxTimes,
	[OriginalName("MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes")]
	MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes,
	[OriginalName("MonthCardEffectType_AbyssChallengeSweepMaxTimes")]
	MonthCardEffectType_AbyssChallengeSweepMaxTimes,
	[OriginalName("MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes")]
	MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes,
	[OriginalName("MonthCardEffectType_DailyFreeSingleSelectCard")]
	MonthCardEffectType_DailyFreeSingleSelectCard,
	[OriginalName("MonthCardEffectType_EnergyMaxTimes")]
	MonthCardEffectType_EnergyMaxTimes,
	[OriginalName("MonthCardEffectType_DelegateReduceTime")]
	MonthCardEffectType_DelegateReduceTime,
	[OriginalName("MonthCardEffectType_AbysslChallengeNewSweepExtDrop")]
	MonthCardEffectType_AbysslChallengeNewSweepExtDrop,
	[OriginalName("MonthCardEffectType_HomeDailyGiftMaxTimes")]
	MonthCardEffectType_HomeDailyGiftMaxTimes,
	[OriginalName("MonthCardEffectType_ArrestWarrantDailyTaskInc")]
	MonthCardEffectType_ArrestWarrantDailyTaskInc,
	[OriginalName("MonthCardEffectType_OldWorldCoin1DailyGet")]
	MonthCardEffectType_OldWorldCoin1DailyGet,
	[OriginalName("MonthCardEffectType_OldWorldCoin2DailyGet")]
	MonthCardEffectType_OldWorldCoin2DailyGet,
	[OriginalName("MonthCardEffectType_BackFlowSignRewardMultiple")]
	MonthCardEffectType_BackFlowSignRewardMultiple
}

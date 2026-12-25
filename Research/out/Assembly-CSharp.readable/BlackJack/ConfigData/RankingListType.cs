using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RankingListType
{
	[OriginalName("RankingListType_None")]
	RankingListType_None = 0,
	[OriginalName("RankingListType_SingleChar")]
	RankingListType_SingleChar = 1,
	[OriginalName("RankingListType_TopFive")]
	RankingListType_TopFive = 2,
	[OriginalName("RankingListType_TopFifteen")]
	RankingListType_TopFifteen = 3,
	[OriginalName("RankingListType_ChampionChar")]
	RankingListType_ChampionChar = 4,
	[OriginalName("RankingListType_AllChar")]
	RankingListType_AllChar = 5,
	[OriginalName("RankingListType_RiftStar")]
	RankingListType_RiftStar = 6,
	[OriginalName("RankingListType_RiftAchievement")]
	RankingListType_RiftAchievement = 7,
	[OriginalName("RankingListType_CampsitePlayerLevel")]
	RankingListType_CampsitePlayerLevel = 8,
	[OriginalName("RankingListType_OldRegionSingleTotal")]
	RankingListType_OldRegionSingleTotal = 9,
	[OriginalName("RankingListType_OldRegionTeamTotal")]
	RankingListType_OldRegionTeamTotal = 10,
	[OriginalName("RankingListType_OldRegionLevel")]
	RankingListType_OldRegionLevel = 11,
	[OriginalName("RankingListType_GuildBattlePower")]
	RankingListType_GuildBattlePower = 12,
	[OriginalName("RankingListType_BuddhaChallengeScore")]
	RankingListType_BuddhaChallengeScore = 13,
	[OriginalName("RankingListType_OldRegionCopy")]
	RankingListType_OldRegionCopy = 14,
	[OriginalName("RankingListType_BossChallengeTotalScore")]
	RankingListType_BossChallengeTotalScore = 15,
	[OriginalName("RankingListType_MozidaoChallengeTotalScore")]
	RankingListType_MozidaoChallengeTotalScore = 16,
	[OriginalName("RankingListType_BossChallengeExTotalScore")]
	RankingListType_BossChallengeExTotalScore = 17,
	[OriginalName("RankingListType_TianXuanChallengeTotalScore")]
	RankingListType_TianXuanChallengeTotalScore = 18,
	[OriginalName("RankingListType_PanShaChallengeTotalScore")]
	RankingListType_PanShaChallengeTotalScore = 19,
	[OriginalName("RankingListType_XuanMingChallengeTotalScore")]
	RankingListType_XuanMingChallengeTotalScore = 20,
	[OriginalName("RankingListType_AbysslChallengeDamage")]
	RankingListType_AbysslChallengeDamage = 21,
	[OriginalName("RankingListType_TianDiZhanJiTotalScore")]
	RankingListType_TianDiZhanJiTotalScore = 22,
	[OriginalName("RankingListType_DiJieChallengeTotalScore")]
	RankingListType_DiJieChallengeTotalScore = 23,
	[OriginalName("RankingListType_SiXiangMenChallengeTotalScore")]
	RankingListType_SiXiangMenChallengeTotalScore = 24,
	[OriginalName("RankingListType_YunShanRefineDemon")]
	RankingListType_YunShanRefineDemon = 27,
	[OriginalName("RankingListType_ShenShuChallengeTotalScore")]
	RankingListType_ShenShuChallengeTotalScore = 25,
	[OriginalName("RankingListType_XiyouBossChallenge")]
	RankingListType_XiyouBossChallenge = 28,
	[OriginalName("RankingListType_AbyssReappearDamage")]
	RankingListType_AbyssReappearDamage = 29,
	[OriginalName("RankingListType_MoJuChallengeTotalScore")]
	RankingListType_MoJuChallengeTotalScore = 30,
	[OriginalName("RankingListType_DiTingChallengeTotalScore")]
	RankingListType_DiTingChallengeTotalScore = 31,
	[OriginalName("RankingListType_JinGuoChallengeTotalScore")]
	RankingListType_JinGuoChallengeTotalScore = 32,
	[OriginalName("RankingListType_CliqueChallengeEnergyAct")]
	RankingListType_CliqueChallengeEnergyAct = 33,
	[OriginalName("RankingListType_CliqueChallengeSMatchDaXia")]
	RankingListType_CliqueChallengeSMatchDaXia = 34,
	[OriginalName("RankingListType_CliqueChallengeFastPassMoJu")]
	RankingListType_CliqueChallengeFastPassMoJu = 35,
	[OriginalName("RankingListType_CliqueChallengeFastPassDiTing")]
	RankingListType_CliqueChallengeFastPassDiTing = 36,
	[OriginalName("RankingListType_CliqueChallengeFastPassJinGuo")]
	RankingListType_CliqueChallengeFastPassJinGuo = 37,
	[OriginalName("RankingListType_AbysslChallengeDamageL1")]
	RankingListType_AbysslChallengeDamageL1 = 38,
	[OriginalName("RankingListType_AbysslChallengeDamageL2")]
	RankingListType_AbysslChallengeDamageL2 = 39,
	[OriginalName("RankingListType_AbysslChallengeNewHard")]
	RankingListType_AbysslChallengeNewHard = 40,
	[OriginalName("RankingListType_AbysslChallengeDamageL3")]
	RankingListType_AbysslChallengeDamageL3 = 41,
	[OriginalName("RankingListType_AbysslChallengeDamageL4")]
	RankingListType_AbysslChallengeDamageL4 = 42,
	[OriginalName("RankingListType_GDTribulationLS")]
	RankingListType_GDTribulationLS = 43,
	[OriginalName("RankingListType_RelicBattleTotalDamage")]
	RankingListType_RelicBattleTotalDamage = 44,
	[OriginalName("RankingListType_RelicBattleCharDamage")]
	RankingListType_RelicBattleCharDamage = 45,
	[OriginalName("RankingListType_RelicBattleSkillDamage")]
	RankingListType_RelicBattleSkillDamage = 46,
	[OriginalName("RankingListType_CTriditionalStyleInfinityDamage")]
	RankingListType_CTriditionalStyleInfinityDamage = 47,
	[OriginalName("RankingListType_GDTribulationChallengeLS")]
	RankingListType_GDTribulationChallengeLS = 48,
	[OriginalName("RankingListType_BotGameTotalScore")]
	RankingListType_BotGameTotalScore = 49,
	[OriginalName("RankingListType_BotGameJoinModeLS")]
	RankingListType_BotGameJoinModeLS = 50,
	[OriginalName("RankingListType_BotGameBotPointLS")]
	RankingListType_BotGameBotPointLS = 51,
	[OriginalName("RankingListType_BotGameBotDistributeLS")]
	RankingListType_BotGameBotDistributeLS = 52,
	[OriginalName("RankingListType_GDTribulationChallengeLS2")]
	RankingListType_GDTribulationChallengeLS2 = 53,
	[OriginalName("RankingListType_JiuRuProScore")]
	RankingListType_JiuRuProScore = 54,
	[OriginalName("RankingListType_CelebrityStoryScore")]
	RankingListType_CelebrityStoryScore = 55,
	[OriginalName("RankingListType_CTriditionalStyleExt")]
	RankingListType_CTriditionalStyleExt = 56,
	[OriginalName("RankingListType_SixXueXuScore")]
	RankingListType_SixXueXuScore = 57
}

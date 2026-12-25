using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public static class CliqueChallengeHelper
{
	public static CliqueChallengeMode GetModeByLevelType(CliqueChallengeLevelType p1)
	{
		switch (p1)
		{
		case CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent:
		case CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle:
			return CliqueChallengeMode.CliqueChallengeMode_Normal;
		case CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle:
			return CliqueChallengeMode.CliqueChallengeMode_Challenge;
		default:
			return CliqueChallengeMode.CliqueChallengeMode_Normal;
		}
	}

	public static BattleType GetBattleTypeByLevelType(CliqueChallengeLevelType p1)
	{
		return p1 switch
		{
			CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle => BattleType.BattleType_CliqueChallengeNormal, 
			CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle => BattleType.BattleType_CliqueChallengeChallenge, 
			_ => BattleType.BattleType_None, 
		};
	}

	public static RankingListType GetRankingListTypeByCliqueType(CliqueChallengeCliqueType p1, bool p2)
	{
		if (p2)
		{
			return RankingListType.RankingListType_CliqueChallengeEnergyAct;
		}
		return p1 switch
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_PanSha => RankingListType.RankingListType_PanShaChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_TianXuan => RankingListType.RankingListType_TianXuanChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_XuanMing => RankingListType.RankingListType_XuanMingChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiJie => RankingListType.RankingListType_DiJieChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_SiXiangMen => RankingListType.RankingListType_SiXiangMenChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_ShenShu => RankingListType.RankingListType_ShenShuChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu => RankingListType.RankingListType_MoJuChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing => RankingListType.RankingListType_DiTingChallengeTotalScore, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo => RankingListType.RankingListType_JinGuoChallengeTotalScore, 
			_ => RankingListType.RankingListType_None, 
		};
	}

	public static CliqueChallengeCliqueType GetCliqueTypeByRankingListType(RankingListType p1)
	{
		return p1 switch
		{
			RankingListType.RankingListType_PanShaChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_PanSha, 
			RankingListType.RankingListType_TianXuanChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_TianXuan, 
			RankingListType.RankingListType_XuanMingChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_XuanMing, 
			RankingListType.RankingListType_DiJieChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiJie, 
			RankingListType.RankingListType_SiXiangMenChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_SiXiangMen, 
			RankingListType.RankingListType_ShenShuChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_ShenShu, 
			RankingListType.RankingListType_MoJuChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu, 
			RankingListType.RankingListType_DiTingChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing, 
			RankingListType.RankingListType_JinGuoChallengeTotalScore => CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo, 
			RankingListType.RankingListType_CliqueChallengeFastPassMoJu => CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu, 
			RankingListType.RankingListType_CliqueChallengeFastPassDiTing => CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing, 
			RankingListType.RankingListType_CliqueChallengeFastPassJinGuo => CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo, 
			_ => CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow, 
		};
	}
}

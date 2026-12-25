using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class RankingListHelper
{
	public static string _0024Elb(RankingListType p1, int p2 = 0)
	{
		int num = (int)p1;
		return $"{num.ToString()}:{p2}";
	}

	public static bool _0024flb(this RankingListType p1)
	{
		return p1 != RankingListType.RankingListType_None;
	}

	public static bool _0024Flb(this RankingListType p1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		if (configDataRankingListInfo != null && configDataRankingListInfo.GlobalRankingList)
		{
			return true;
		}
		switch (p1)
		{
		case RankingListType.RankingListType_BossChallengeExTotalScore:
		case RankingListType.RankingListType_TianXuanChallengeTotalScore:
		case RankingListType.RankingListType_PanShaChallengeTotalScore:
		case RankingListType.RankingListType_XuanMingChallengeTotalScore:
		case RankingListType.RankingListType_AbysslChallengeDamage:
		case RankingListType.RankingListType_TianDiZhanJiTotalScore:
		case RankingListType.RankingListType_DiJieChallengeTotalScore:
		case RankingListType.RankingListType_SiXiangMenChallengeTotalScore:
		case RankingListType.RankingListType_ShenShuChallengeTotalScore:
		case RankingListType.RankingListType_YunShanRefineDemon:
		case RankingListType.RankingListType_AbyssReappearDamage:
		case RankingListType.RankingListType_MoJuChallengeTotalScore:
		case RankingListType.RankingListType_DiTingChallengeTotalScore:
		case RankingListType.RankingListType_JinGuoChallengeTotalScore:
		case RankingListType.RankingListType_CliqueChallengeEnergyAct:
			return true;
		default:
			return false;
		}
	}

	public static bool _0024glb(this RankingListType p1)
	{
		if (p1 == RankingListType.RankingListType_GuildBattlePower || p1 == RankingListType.RankingListType_AbysslChallengeDamage || p1 == RankingListType.RankingListType_AbyssReappearDamage)
		{
			return true;
		}
		return false;
	}
}

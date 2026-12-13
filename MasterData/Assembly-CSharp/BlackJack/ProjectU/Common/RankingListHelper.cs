using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class RankingListHelper
{
	public static string _0024Ykb(RankingListType _1, int _1 = 0)
	{
		int num = (int)_1;
		return $"{num.ToString()}:{_1}";
	}

	public static bool _0024zkb(this RankingListType _1)
	{
		return _1 != RankingListType.RankingListType_None;
	}

	public static bool _0024Zkb(this RankingListType _1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null && configDataRankingListInfo.GlobalRankingList)
		{
			return true;
		}
		switch (_1)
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

	public static bool _0024aKb(this RankingListType _1)
	{
		if (_1 == RankingListType.RankingListType_GuildBattlePower || _1 == RankingListType.RankingListType_AbysslChallengeDamage || _1 == RankingListType.RankingListType_AbyssReappearDamage)
		{
			return true;
		}
		return false;
	}
}

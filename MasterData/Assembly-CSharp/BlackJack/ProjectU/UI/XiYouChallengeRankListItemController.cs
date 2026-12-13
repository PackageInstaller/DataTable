using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouChallengeRankListItemController : AbyssChallengeRankingListItemController
{
	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		StrongCharBtn.SetActiveSafely(_1: false);
	}
}

using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouChallengeRankListItemController : AbyssChallengeRankingListItemController
{
	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		StrongCharBtn.SetActiveSafely(p2: false);
	}
}

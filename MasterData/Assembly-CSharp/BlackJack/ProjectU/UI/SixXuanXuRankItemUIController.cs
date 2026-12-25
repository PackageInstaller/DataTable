using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankItemUIController : RankingListItemController
{
	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		TextState.SetToUIStateExtra("Normal");
		StrongCharBtn.SetActiveSafely(p2: true);
		ReputationText.text = RelicBattleMainUtil.GetNumWithUnit(p3);
	}

	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		base.ShowSelfInfo(p1, p2);
		StrongCharBtn.SetActiveSafely(p2: true);
		TextState.SetToUIStateExtra("Self");
		if (p2 != null)
		{
			ReputationTextSelf.text = RelicBattleMainUtil.GetNumWithUnit(p2.Score);
		}
	}
}

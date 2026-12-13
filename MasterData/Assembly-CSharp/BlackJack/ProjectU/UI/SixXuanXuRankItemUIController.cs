using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankItemUIController : RankingListItemController
{
	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		TextState.SetToUIStateExtra("Normal");
		StrongCharBtn.SetActiveSafely(_1: true);
		ReputationText.text = RelicBattleMainUtil.GetNumWithUnit(_1);
	}

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		base.ShowSelfInfo(_1, _1);
		StrongCharBtn.SetActiveSafely(_1: true);
		TextState.SetToUIStateExtra("Self");
		if (_1 != null)
		{
			ReputationTextSelf.text = RelicBattleMainUtil.GetNumWithUnit(_1.Score);
		}
	}
}

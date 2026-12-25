using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankListItemController : AbyssChallengeRankingListItemController
{
	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		base.ShowSelfInfo(p1, p2);
		if (p2 != null)
		{
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = p2.Score.ToString());
			resultTextSelf.text = text;
		}
	}

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		StrongCharBtn.SetActiveSafely(p2: true);
		Text magnifierText = MagnifierText;
		Text resultText = ResultText;
		string text = (ReputationText.text = p3.ToString());
		string text3 = (resultText.text = text);
		magnifierText.text = text3;
	}
}

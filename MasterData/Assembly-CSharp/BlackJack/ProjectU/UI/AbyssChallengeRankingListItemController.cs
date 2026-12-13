using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeRankingListItemController : RankingListItemController
{
	public void SetSelfDefaultScore(string _1)
	{
		Text resultTextSelf = ResultTextSelf;
		string text = (ReputationTextSelf.text = _1);
		resultTextSelf.text = text;
	}

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		base.ShowSelfInfo(_1, _1);
		if (_1 != null)
		{
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = SoulAbyssUtility.GetFormatDamageNum(_1.Score));
			resultTextSelf.text = text;
		}
	}

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		StrongCharBtn.SetActiveSafely(_1: true);
		Text magnifierText = MagnifierText;
		Text resultText = ResultText;
		string text = (ReputationText.text = SoulAbyssUtility.GetFormatDamageNum(_1));
		string text2 = (resultText.text = text);
		magnifierText.text = text2;
	}
}

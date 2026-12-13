using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankListItemController : RankingListItemController
{
	[AutoBind("./Item/TextState/YingLingGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text RelicText;

	[AutoBind("./Item/TextState/YingLingGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image LingQiHeroImage;

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		Text relicText = RelicText;
		Text resultText = ResultText;
		string text = (ReputationText.text = RelicBattleMainUtil.GetNumWithUnit(_1));
		string text2 = (resultText.text = text);
		relicText.text = text2;
	}

	public void UpdateRelicBattleRecordInfo(string _1, RankingListType _1, RankingListInfo _1, List<RelicBattleCompletedInfo> _1)
	{
		bool flag = _1 == GameStaticVar.gamePlayer._0024ojD();
		bool flag2 = RankingListUIUtil.IsMeInRank(_1);
		RelicBattleCompletedInfo completeInfo = RelicBattleRankUITask.GetCompleteInfo(_1, _1);
		if (flag)
		{
			int num = 0;
			if (flag2)
			{
				num = _1.Score;
			}
			else if (completeInfo != null)
			{
				num = ((_1.RankingListType == RankingListType.RankingListType_RelicBattleSkillDamage) ? completeInfo._0024mKb() : completeInfo._0024LKb());
			}
			Text relicText = RelicText;
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = RelicBattleMainUtil.GetNumWithUnit(num));
			string text2 = (resultTextSelf.text = text);
			relicText.text = text2;
		}
		bool flag3 = _1 != RankingListType.RankingListType_RelicBattleTotalDamage && completeInfo != null;
		CommonUIStateController textState = TextState;
		string text4;
		if (flag3)
		{
			text4 = "YingLing";
		}
		else
		{
			text4 = (flag ? "Self" : "Normal");
		}
		textState.SetToUIStateExtra(text4);
		if (flag3)
		{
			LingQiHeroImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(completeInfo.RecordInfos.get_Item(0).RelicCharId));
		}
	}
}

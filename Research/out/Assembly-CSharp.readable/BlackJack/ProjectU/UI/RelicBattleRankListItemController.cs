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

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		Text relicText = RelicText;
		Text resultText = ResultText;
		string text = (ReputationText.text = RelicBattleMainUtil.GetNumWithUnit(p3));
		string text2 = (resultText.text = text);
		relicText.text = text2;
	}

	public void UpdateRelicBattleRecordInfo(string p1, RankingListType p2, RankingListInfo p3, List<RelicBattleCompletedInfo> p4)
	{
		bool flag = p1 == GameStaticVar.gamePlayer._0024qkD();
		bool flag2 = RankingListUIUtil.IsMeInRank(p3);
		RelicBattleCompletedInfo completeInfo = RelicBattleRankUITask.GetCompleteInfo(p1, p4);
		if (flag)
		{
			int p5 = 0;
			if (flag2)
			{
				p5 = p3.Score;
			}
			else if (completeInfo != null)
			{
				p5 = ((p3.RankingListType == RankingListType.RankingListType_RelicBattleSkillDamage) ? completeInfo._0024slb() : completeInfo._0024Rlb());
			}
			Text relicText = RelicText;
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = RelicBattleMainUtil.GetNumWithUnit(p5));
			string text2 = (resultTextSelf.text = text);
			relicText.text = text2;
		}
		bool flag3 = p2 != RankingListType.RankingListType_RelicBattleTotalDamage && completeInfo != null;
		CommonUIStateController textState = TextState;
		string p6;
		if (flag3)
		{
			p6 = "YingLing";
		}
		else
		{
			p6 = (flag ? "Self" : "Normal");
		}
		textState.SetToUIStateExtra(p6);
		if (flag3)
		{
			LingQiHeroImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(completeInfo.RecordInfos.get_Item(0).RelicCharId));
		}
	}
}

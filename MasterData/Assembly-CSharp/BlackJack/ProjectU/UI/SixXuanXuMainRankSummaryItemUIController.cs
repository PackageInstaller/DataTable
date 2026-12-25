using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuMainRankSummaryItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Normal/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_headImage;

	[AutoBind("./Normal/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rarityImage;

	[AutoBind("./Normal/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_headFrameDummy;

	[AutoBind("./Normal/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelText;

	[AutoBind("./Normal/CourseNameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./Normal/CourseNameCardDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_nameplateDummy;

	[AutoBind("./Normal/Num", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_damageText;

	public void UpdateView(SixXuanXuRankSummaryViewData p1)
	{
		bool flag = p1 != null && p1.RankingInfo != null;
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "None");
		}
		if (p1 != null && p1.RankingInfo != null)
		{
			RankingListPlayerInfo rankingInfo = p1.RankingInfo;
			UserSummary userSummary = rankingInfo.UserSummary;
			m_nameText.SetTextSafely((userSummary != null) ? userSummary.Name : string.Empty);
			m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(rankingInfo.Score, p2: false, p3: false));
			m_levelText.SetTextSafely((userSummary != null) ? userSummary.Level.ToString() : string.Empty);
			if (userSummary != null)
			{
				UIUtility.SetPlayerHead(userSummary, m_headImage, m_rarityImage, m_headFrameDummy, p5: false);
				UIUtility.SetPlayerNameplate(m_nameplateDummy, userSummary.EquipTitleId);
			}
		}
	}
}

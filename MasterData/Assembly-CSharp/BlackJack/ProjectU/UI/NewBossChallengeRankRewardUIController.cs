using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRankRewardUIController : UIControllerBase
{
	private List<NewBossChallengeRankRewardPreviewItemUIController> m_rewardPreviewItemList = new List<NewBossChallengeRankRewardPreviewItemUIController>();

	[AutoBind("./BottomGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./BottomGroup/NameGroup/NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./BottomGroup/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./BottomGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./BottomGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./BottomGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	[AutoBind("./RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemDummy;

	[AutoBind("./Prefab/RankRewardItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./BottomGroup/CompareGroup/Image/TextState/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankChangeText;

	[AutoBind("./BottomGroup/CompareGroup/Image/ArrowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_arrowStateCtrl;

	[AutoBind("./BottomGroup/CompareGroup/Image/TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankChangeTextStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		NewBossChallengeRankRewardPreviewItemUIController p = GameObjectUtility.AddControllerToGameObject<NewBossChallengeRankRewardPreviewItemUIController>(m_rewardItemObj);
		m_rewardPreviewItemList.Clear();
		foreach (GameObject child in m_rewardItemDummy.GetChildren())
		{
			NewBossChallengeRankRewardPreviewItemUIController item = GameObjectInstanteUtil.Instantiate(p, child.transform);
			m_rewardPreviewItemList.Add(item);
		}
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public void UpdatePanel(List<int> p1, RankingListInfo p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		UIUtility.SetPlayerHead(null, m_charImage, m_rarityImage, m_headFrameDummy.transform, p5: false);
		m_levelText.text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
		m_rankText.text = ((!RankingListUIUtil.IsMeInRank(p2)) ? "--" : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaRankNum), p2.CurrRank));
		m_nameText.text = RankingListUIUtil.GetBottomName(RankingListType.RankingListType_BossChallengeExTotalScore);
		bool flag = RankingListUIUtil.HaveRank(p2) && RankingListUIUtil.IsMeInRank(p2);
		Text rankChangeText = m_rankChangeText;
		string text;
		if (flag)
		{
			text = (RankingListUIUtil.IsMeFirstInRank(p2) ? "0" : Mathf.Abs(p2.CurrRank - p2.LastRank).ToString());
		}
		else
		{
			text = string.Empty;
		}
		rankChangeText.text = text;
		if (flag)
		{
			m_arrowStateCtrl.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(p2) && p2.CurrRank > p2.LastRank) ? "Down" : "Up");
			m_rankChangeTextStateCtrl.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(p2) && p2.CurrRank > p2.LastRank) ? "Down" : "Up");
		}
		m_arrowStateCtrl.SetActiveSafely(flag);
		m_rankChangeTextStateCtrl.SetActiveSafely(flag);
		for (int i = 0; i < m_rewardPreviewItemList.Count; i++)
		{
			if (i < p1.Count)
			{
				m_rewardPreviewItemList.get_Item(i).SetActiveSafely(p2: true);
				m_rewardPreviewItemList.get_Item(i).UpdateItem(p1.get_Item(i), i);
			}
			else
			{
				m_rewardPreviewItemList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}
}

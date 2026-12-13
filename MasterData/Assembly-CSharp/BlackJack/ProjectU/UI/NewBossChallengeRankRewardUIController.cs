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
		NewBossChallengeRankRewardPreviewItemUIController newBossChallengeRankRewardPreviewItemUIController = GameObjectUtility.AddControllerToGameObject<NewBossChallengeRankRewardPreviewItemUIController>(m_rewardItemObj);
		m_rewardPreviewItemList.Clear();
		foreach (GameObject child in m_rewardItemDummy.GetChildren())
		{
			NewBossChallengeRankRewardPreviewItemUIController item = GameObjectInstanteUtil.Instantiate(newBossChallengeRankRewardPreviewItemUIController, child.transform);
			m_rewardPreviewItemList.Add(item);
		}
		m_rewardItemObj.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(List<int> _1, RankingListInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		UIUtility.SetPlayerHead(null, m_charImage, m_rarityImage, m_headFrameDummy.transform, _1: false);
		m_levelText.text = projectUPlayerContext.GamePlayer._0024uiD().ToString();
		m_rankText.text = ((!RankingListUIUtil.IsMeInRank(_1)) ? "--" : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaRankNum), _1.CurrRank));
		m_nameText.text = RankingListUIUtil.GetBottomName(RankingListType.RankingListType_BossChallengeExTotalScore);
		bool flag = RankingListUIUtil.HaveRank(_1) && RankingListUIUtil.IsMeInRank(_1);
		Text rankChangeText = m_rankChangeText;
		string text;
		if (flag)
		{
			text = (RankingListUIUtil.IsMeFirstInRank(_1) ? "0" : Mathf.Abs(_1.CurrRank - _1.LastRank).ToString());
		}
		else
		{
			text = string.Empty;
		}
		rankChangeText.text = text;
		if (flag)
		{
			m_arrowStateCtrl.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(_1) && _1.CurrRank > _1.LastRank) ? "Down" : "Up");
			m_rankChangeTextStateCtrl.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(_1) && _1.CurrRank > _1.LastRank) ? "Down" : "Up");
		}
		m_arrowStateCtrl.SetActiveSafely(flag);
		m_rankChangeTextStateCtrl.SetActiveSafely(flag);
		for (int i = 0; i < m_rewardPreviewItemList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_rewardPreviewItemList.get_Item(i).SetActiveSafely(_1: true);
				m_rewardPreviewItemList.get_Item(i).UpdateItem(_1.get_Item(i), i);
			}
			else
			{
				m_rewardPreviewItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeRewardUIController : UIControllerBase
{
	private GameObjectPool<XJChallengeRewardItemUIController> m_itemPool = new GameObjectPool<XJChallengeRewardItemUIController>();

	private List<ConfigDataBossChallengeRewardInfo> m_rewardInfos = new List<ConfigDataBossChallengeRewardInfo>();

	private int m_maxScore;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/PlayerInfo/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/PlayerInfo/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Detail/PlayerInfo/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	[AutoBind("./Detail/PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/RewardPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/RewardPanel/Prefabs/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItem;

	[AutoBind("./Detail/PlayerInfo/ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	public event Action<XJChallengeRewardItemUIController> EventOnRewardCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_maxScore = ((XianJianChallengeUtils.GetBossChallengeEntryInfo() != null) ? XianJianChallengeUtils.GetBossChallengeEntryInfo().HistoryMaxScore : 0);
		ShowHeadPanel();
		ShowList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItem.SetActiveSafely(p2: false);
		m_itemPool.Setup(m_rewardItem, m_content);
	}

	private void ShowHeadPanel()
	{
		string text = GameStaticVar.gamePlayer._0024wjD().ToString();
		m_levelText.text = text;
		m_scoreValueText.text = m_maxScore.ToString();
		int headPortrait = HeadIconTools.GetHeadPortrait(GameStaticVar.gamePlayer._0024yjD());
		UIUtility.SetSmallHeadIcon(m_charImage, m_rarityImage, headPortrait);
		UIUtility.SetSelfPlayerHeadFrame(m_headFrameDummy.transform, GameStaticVar.gamePlayer._0024zjD());
	}

	private void ShowList()
	{
		m_itemPool.Deactive();
		XianJianChallengeUtils.GetRewardInfos(ref m_rewardInfos);
		foreach (ConfigDataBossChallengeRewardInfo rewardInfo in m_rewardInfos)
		{
			bool p = false;
			m_itemPool.Allocate(out p).ShowItem(rewardInfo, m_maxScore);
		}
	}
}

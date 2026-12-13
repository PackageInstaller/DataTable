using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScoreRewardUIController : UIControllerBase
{
	private GameObjectPool<ScoreRewardItemUIController> m_itemPool = new GameObjectPool<ScoreRewardItemUIController>();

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

	private const string ShowStateName = "Show";

	private const string CloseStateName = "Close";

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int _1, IEnumerable<ScoreRewardItemData> _1)
	{
		RefreshHeadUI(_1);
		RefreshRewardList(_1, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItem.SetActiveSafely(_1: false);
		m_itemPool.Setup(m_rewardItem, m_content);
	}

	private void RefreshHeadUI(int _1)
	{
		string text = GameStaticVar.gamePlayer._0024uiD().ToString();
		m_levelText.text = text;
		m_scoreValueText.text = _1.ToString();
		int headPortrait = HeadIconTools.GetHeadPortrait(GameStaticVar.gamePlayer._0024wiD());
		UIUtility.SetSmallHeadIcon(m_charImage, m_rarityImage, headPortrait);
		UIUtility.SetSelfPlayerHeadFrame(m_headFrameDummy.transform, GameStaticVar.gamePlayer._0024xiD());
	}

	private void RefreshRewardList(int _1, IEnumerable<ScoreRewardItemData> _1)
	{
		m_itemPool.Deactive();
		foreach (ScoreRewardItemData item in _1)
		{
			m_itemPool.Allocate().RefreshUI(item.m_dropGroupId, item.m_score, _1);
		}
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryExtraScoreActorListUI : UIControllerBase
{
	public GameObjectPool<CloudGalleryExtraScoreActorItemUI> m_actorPool = new GameObjectPool<CloudGalleryExtraScoreActorItemUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/BGImages/Group/AmountGroup (1)/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_actorNumText;

	[AutoBind("./Detail/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_scrollContent;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItemPrefab;

	[AutoBind("./Detail/ButtonGroup/AmountGroup (2)/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardPerActorText;

	[AutoBind("./Detail/ButtonGroup/AmountGroup (3)/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardMaxLimitText;

	[AutoBind("./Detail/BGImages/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titletext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorPool.Setup(m_heroItemPrefab, m_scrollContent.gameObject);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		m_actorPool.Deactive();
		ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
		foreach (int scoreUpCharacterId in entryInfo.ScoreUpCharacterIdList)
		{
			CloudGalleryExtraScoreActorItemUI cloudGalleryExtraScoreActorItemUI = m_actorPool.Allocate();
			bool flag = GameStaticVar.gamePlayer._0024snD(scoreUpCharacterId) != null;
			cloudGalleryExtraScoreActorItemUI.RefreshUI(scoreUpCharacterId, !flag);
		}
		m_scrollRect.ScrollToTop();
		m_rewardPerActorText.text = "+" + entryInfo.ScoreUpCharacterAddition;
		m_rewardMaxLimitText.text = "+" + entryInfo.ScoreAdditionLimit;
		m_actorNumText.text = $"{CloudGalleryHelper.GetPlayerTotalBonusActorCount().ToString()}/{entryInfo.ScoreUpCharacterIdList.Count.ToString()}";
		m_titletext.text = entryInfo.BonusTitle;
	}
}

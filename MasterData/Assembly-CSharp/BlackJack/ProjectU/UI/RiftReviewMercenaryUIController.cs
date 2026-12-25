using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewMercenaryUIController : UIControllerBase
{
	private ConfigDataRiftReviewInfo m_confRift;

	private ConfigDataRiftReviewLevelInfo m_confLvConf;

	private GameObjectPool<RiftReviewMercenaryHeroUICtrl> m_itemLst = new GameObjectPool<RiftReviewMercenaryHeroUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./Detail/Hero/HeroGroupScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/Hero/HeroGroupScrollView/ViewPort/Content/HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroItemPrefab;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftReviewInfo p1)
	{
		m_confRift = p1;
		m_panelState.SetToUIStateExtra("Show");
		ShowDropItems();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(OnCloseCb);
		m_itemLst.Setup(m_heroItemPrefab.gameObject, m_content);
		m_heroItemPrefab.SetActiveSafely(p2: false);
	}

	private void ShowDropItems()
	{
		m_itemLst.Deactive();
		for (int i = 0; i < m_confRift.YongHeroIds.Count; i++)
		{
			RiftReviewMercenaryHeroUICtrl riftReviewMercenaryHeroUICtrl = m_itemLst.Allocate();
			int p = m_confRift.YongHeroIds.get_Item(i);
			riftReviewMercenaryHeroUICtrl.SetActiveSafely(p2: true);
			riftReviewMercenaryHeroUICtrl.ShowItem(p);
		}
	}

	private void OnCloseCb()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}
}

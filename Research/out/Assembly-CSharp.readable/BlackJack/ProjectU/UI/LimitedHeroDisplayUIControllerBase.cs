using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LimitedHeroDisplayUIControllerBase : UIControllerBase
{
	private List<ConfigDataCharacterInfo> m_limitedActors = new List<ConfigDataCharacterInfo>();

	private List<ConfigDataCharacterInfo> m_youChengActors = new List<ConfigDataCharacterInfo>();

	private List<ConfigDataCharacterInfo> m_ownedActors = new List<ConfigDataCharacterInfo>();

	private int m_ownedLimitedActorCount;

	private int m_ownedYouChengActorCount;

	private GameObjectPool<LimitedHeroDisplayItemUIControllerBase> m_limitedActorPool = new GameObjectPool<LimitedHeroDisplayItemUIControllerBase>();

	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Detail/Hero/HeroGroupScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_limitActorContent;

	[AutoBind("./Detail/MainHero/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/MainHero/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./Detail/MainHero/HeroGroupScrollView/ViewPort/Content/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemGO;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/Hero/ProportionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitedHeroProportionText;

	[AutoBind("./Detail/MainHero/ProportionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_youChengHeroProportionText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_easyPool.GetPoolInfoByName("HeroItem").prefab = m_heroItemGO;
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heroItemGO);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
		m_limitedActorPool.Setup(m_heroItemGO, m_limitActorContent.gameObject);
		m_heroItemGO.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ConfigDataCharacterInfo> p1, List<ConfigDataCharacterInfo> p2, List<ConfigDataCharacterInfo> p3)
	{
		m_youChengActors = p1;
		m_limitedActors = p2;
		m_ownedActors = p3;
		UpdateOwnerActorInfo();
		UpdateLimitedActors();
		m_scrollView.totalCount = m_youChengActors.Count;
		m_scrollView.RefillCells();
	}

	private void UpdateOwnerActorInfo()
	{
		m_ownedLimitedActorCount = 0;
		m_ownedYouChengActorCount = 0;
		foreach (ConfigDataCharacterInfo limitedActor in m_limitedActors)
		{
			if (m_ownedActors.Contains(limitedActor))
			{
				m_ownedLimitedActorCount++;
			}
		}
		foreach (ConfigDataCharacterInfo youChengActor in m_youChengActors)
		{
			if (m_ownedActors.Contains(youChengActor))
			{
				m_ownedYouChengActorCount++;
			}
		}
		m_limitedHeroProportionText.text = $"{m_ownedLimitedActorCount}/{m_limitedActors.Count}";
		m_youChengHeroProportionText.text = $"{m_ownedYouChengActorCount}/{m_youChengActors.Count}";
	}

	private void UpdateLimitedActors()
	{
		m_limitedActorPool.Deactive();
		foreach (ConfigDataCharacterInfo limitedActor in m_limitedActors)
		{
			LimitedHeroDisplayItemUIControllerBase limitedHeroDisplayItemUIControllerBase = m_limitedActorPool.Allocate();
			bool p = m_ownedActors.Contains(limitedActor);
			limitedHeroDisplayItemUIControllerBase.UpdateView(limitedActor, p);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GameObjectUtility.AddControllerToGameObject<LimitedHeroDisplayItemUIControllerBase>(p2).RegisterItemNeedFillEvent(OnHeroItemNeedFill);
	}

	private void OnHeroItemNeedFill(UIControllerBase p1)
	{
		LimitedHeroDisplayItemUIControllerBase limitedHeroDisplayItemUIControllerBase = p1 as LimitedHeroDisplayItemUIControllerBase;
		if (!(limitedHeroDisplayItemUIControllerBase == null))
		{
			int itemIndex = limitedHeroDisplayItemUIControllerBase.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_youChengActors.Count)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = m_youChengActors.get_Item(itemIndex);
				bool p2 = m_ownedActors.Contains(configDataCharacterInfo);
				limitedHeroDisplayItemUIControllerBase.UpdateView(configDataCharacterInfo, p2);
			}
		}
	}
}

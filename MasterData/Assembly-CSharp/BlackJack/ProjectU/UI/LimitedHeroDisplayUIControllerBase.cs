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
		m_heroItemGO.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ConfigDataCharacterInfo> _1, List<ConfigDataCharacterInfo> _1, List<ConfigDataCharacterInfo> _1)
	{
		m_youChengActors = _1;
		m_limitedActors = _1;
		m_ownedActors = _1;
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
			bool flag = m_ownedActors.Contains(limitedActor);
			limitedHeroDisplayItemUIControllerBase.UpdateView(limitedActor, flag);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<LimitedHeroDisplayItemUIControllerBase>(_1).RegisterItemNeedFillEvent(OnHeroItemNeedFill);
	}

	private void OnHeroItemNeedFill(UIControllerBase _1)
	{
		LimitedHeroDisplayItemUIControllerBase limitedHeroDisplayItemUIControllerBase = _1 as LimitedHeroDisplayItemUIControllerBase;
		if (!(limitedHeroDisplayItemUIControllerBase == null))
		{
			int itemIndex = limitedHeroDisplayItemUIControllerBase.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_youChengActors.Count)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = m_youChengActors.get_Item(itemIndex);
				bool flag = m_ownedActors.Contains(configDataCharacterInfo);
				limitedHeroDisplayItemUIControllerBase.UpdateView(configDataCharacterInfo, flag);
			}
		}
	}
}

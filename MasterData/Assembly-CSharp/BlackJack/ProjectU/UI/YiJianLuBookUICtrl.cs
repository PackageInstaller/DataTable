using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuBookUICtrl : UIControllerBase
{
	private List<GameObject> m_activeHeroCards;

	private List<YiJianLuBookAchievementCard> m_achievementCards;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./DetailGroup/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollRectHeros;

	[AutoBind("./DetailGroup/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./DetailGroup/LeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_layoutHeros;

	[AutoBind("./DetailGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./DetailGroup/RightTopGroup/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup;

	[AutoBind("./DetailGroup/RightTopGroup/TitleGroup/HeroNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHeroName;

	[AutoBind("./DetailGroup/RightTopGroup/DescriptionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRectDesc;

	[AutoBind("./DetailGroup/RightTopGroup/DescriptionScrollView/Viewport/ContentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./DetailGroup/RightTopGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHeroPreview;

	[AutoBind("/DetailGroup/RightBottomScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRectAchievement;

	[AutoBind("/DetailGroup/RightBottomScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layoutAchievement;

	[AutoBind("/DetailGroup/RightBottomScrollView/Viewport/Content/AchievementItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabAchievementCard;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabHeroCard;

	[AutoBind("./BottomGorup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_activityRoot;

	[AutoBind("./BottomGorup/GotGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityNameText;

	[AutoBind("./BottomGorup/GotGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityAchievementProcessText;

	[AutoBind("./BottomGorup/GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityAchievementButton;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityRewardTimeText;

	public event Action<YiJianLuBookHeroCard, ScrollItemBaseUIController> EventOnHeroCardClick;

	public event Action<YiJianLuBookHeroCard, ScrollItemBaseUIController> EventOnHeroCardNeedFill;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_prefabHeroCard);
		GameObjectUtility.AddControllerToGameObject<YiJianLuBookHeroCard>(m_prefabHeroCard);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_achievementCards = new List<YiJianLuBookAchievementCard> { GameObjectUtility.AddControllerToGameObject<YiJianLuBookAchievementCard>(m_prefabAchievementCard) };
		HideHeroDetails();
		HideAllAchievementCards();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (p1 == "HeroCardPool")
		{
			ScrollItemBaseUIController component = p2.GetComponent<ScrollItemBaseUIController>();
			YiJianLuBookHeroCard component2 = p2.GetComponent<YiJianLuBookHeroCard>();
			component.Init(component2);
			component.EventOnUIItemClick = OnHeroCardClick;
			component.EventOnUIItemNeedFill = OnHeroCardNeedFill;
		}
	}

	private void OnHeroCardClick(UIControllerBase p1)
	{
		YiJianLuBookHeroCard arg = p1 as YiJianLuBookHeroCard;
		ScrollItemBaseUIController component = p1.gameObject.GetComponent<ScrollItemBaseUIController>();
		if (EventOnHeroCardClick != null)
		{
			EventOnHeroCardClick(arg, component);
		}
	}

	private void OnHeroCardNeedFill(UIControllerBase p1)
	{
		YiJianLuBookHeroCard yiJianLuBookHeroCard = p1 as YiJianLuBookHeroCard;
		yiJianLuBookHeroCard.Initlize("YiJianLuBookHeroCard", p2: true);
		ScrollItemBaseUIController component = p1.gameObject.GetComponent<ScrollItemBaseUIController>();
		if (EventOnHeroCardNeedFill != null)
		{
			EventOnHeroCardNeedFill(yiJianLuBookHeroCard, component);
		}
	}

	public void ShowHeroCards(List<ConfigDataSwordCompetitionCharacterInfo> p1)
	{
		int totalCount = p1?.Count ?? 0;
		m_loopScrollRectHeros.totalCount = totalCount;
		m_loopScrollRectHeros.RefillCells();
	}

	public YiJianLuBookHeroCard FindHeroCardByIndex(int p1)
	{
		m_activeHeroCards = m_loopScrollRectHeros.GetActiveGameObjectListInContext(m_activeHeroCards);
		foreach (GameObject activeHeroCard in m_activeHeroCards)
		{
			ScrollItemBaseUIController component = activeHeroCard.GetComponent<ScrollItemBaseUIController>();
			if (component != null && component.ItemIndex == p1)
			{
				return activeHeroCard.GetComponent<YiJianLuBookHeroCard>();
			}
		}
		return null;
	}

	public void SelectOneHeroCard(int p1)
	{
		m_activeHeroCards = m_loopScrollRectHeros.GetActiveGameObjectListInContext(m_activeHeroCards);
		foreach (GameObject activeHeroCard in m_activeHeroCards)
		{
			ScrollItemBaseUIController component = activeHeroCard.GetComponent<ScrollItemBaseUIController>();
			YiJianLuBookHeroCard component2 = activeHeroCard.GetComponent<YiJianLuBookHeroCard>();
			bool selectState = component != null && component.ItemIndex == p1;
			if (component2 != null)
			{
				component2.SetSelectState(selectState);
			}
		}
	}

	public void ShowHeroDetails(ConfigDataSwordCompetitionCharacterInfo p1)
	{
		m_txtHeroName.SetTextSafely(p1.GetLocName());
		m_titleGroup.SetActiveSafely(p2: true);
		m_txtDesc.SetTextSafely(p1.GetLocDesc());
		m_scrollRectDesc.SetActiveSafely(p2: true);
		m_scrollRectDesc.StopMovement();
		m_scrollRectDesc.ScrollToTop();
		m_imgHeroPreview.SetActiveSafely(p2: true);
		m_imgHeroPreview.SetSpriteSafely(AssetUtility.GetSprite(p1.HeadImage));
	}

	public void HideHeroDetails()
	{
		m_txtHeroName.SetTextSafely(string.Empty);
		m_titleGroup.SetActiveSafely(p2: false);
		m_txtDesc.SetTextSafely(string.Empty);
		m_scrollRectDesc.SetActiveSafely(p2: false);
		m_imgHeroPreview.SetActiveSafely(p2: false);
		m_imgHeroPreview.SetSpriteSafely(null);
	}

	public YiJianLuBookAchievementCard CreateAchievementCard()
	{
		YiJianLuBookAchievementCard yiJianLuBookAchievementCard = GameObjectUtility.AddControllerToGameObject<YiJianLuBookAchievementCard>(GameObjectInstanteUtil.Instantiate(m_prefabAchievementCard, m_layoutAchievement.transform));
		yiJianLuBookAchievementCard.Initlize("YiJianLuBookAchievementCard", p2: true);
		m_achievementCards.Add(yiJianLuBookAchievementCard);
		return yiJianLuBookAchievementCard;
	}

	public void ShowAchievementCards(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2, Action<UIControllerBase> p3, bool p4)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ILBGamePlayerProcessingMissionBase p5 = p1.get_Item(i);
			YiJianLuBookAchievementCard yiJianLuBookAchievementCard = (m_achievementCards.IsIndexValid(i) ? m_achievementCards.get_Item(i) : CreateAchievementCard());
			yiJianLuBookAchievementCard.Inflate(p5);
			yiJianLuBookAchievementCard.SetGetRewardButtonClickListener(p3);
			yiJianLuBookAchievementCard.SetActive(p1: true);
		}
		int num2 = p2?.Count ?? 0;
		for (int j = 0; j < num2; j++)
		{
			ConfigDataMissionInfo p6 = p2.get_Item(j);
			int num3 = num + j;
			YiJianLuBookAchievementCard yiJianLuBookAchievementCard2 = (m_achievementCards.IsIndexValid(num3) ? m_achievementCards.get_Item(num3) : CreateAchievementCard());
			yiJianLuBookAchievementCard2.Inflate(p6);
			yiJianLuBookAchievementCard2.SetGetRewardButtonClickListener(p3);
			yiJianLuBookAchievementCard2.SetActive(p1: true);
		}
		for (int k = num + num2; k < m_achievementCards.Count; k++)
		{
			m_achievementCards.get_Item(k).SetActive(p1: false);
		}
		if (p4)
		{
			m_scrollRectAchievement.StopMovement();
			m_scrollRectAchievement.ScrollToTop();
		}
	}

	public void HideAllAchievementCards()
	{
		foreach (YiJianLuBookAchievementCard achievementCard in m_achievementCards)
		{
			achievementCard.SetActive(p1: false);
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshActivityInfo()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter);
		bool flag = iLBOperationalActivityBase?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		m_activityRoot.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		m_activityTimeText.SetTextSafely(OperateActivityUIUtil.GetTimeStr(iLBOperationalActivityBase));
		m_activityRewardTimeText.SetTextSafely(OperateActivityUIUtil.GetRewardTimeStr(iLBOperationalActivityBase));
		m_activityNameText.SetTextSafely(iLBOperationalActivityBase._0024Fke().Title);
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo(iLBOperationalActivityBase._0024eke());
		int count = configDataAchievementActivityExtInfo.AchievementIds.Count;
		int num = 0;
		foreach (int achievementId in configDataAchievementActivityExtInfo.AchievementIds)
		{
			if (GameStaticVar.gamePlayer._0024yKd(achievementId))
			{
				num++;
			}
		}
		m_activityAchievementProcessText.SetTextSafely($"{num}/{count}");
	}
}

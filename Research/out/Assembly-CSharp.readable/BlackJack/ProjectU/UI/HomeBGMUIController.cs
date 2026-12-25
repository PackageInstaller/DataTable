using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBGMUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_layout;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard1;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard2;

	[AutoBind("./Root/RightGroup/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChoose;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailCompose;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail1/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailComposeText;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailSinger;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail2/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailSingerText;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailHero;

	[AutoBind("./Root/RightGroup/BottomGroup/DetailLayout/Detail3/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailHeroText;

	[AutoBind("./Root/LeftGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	public List<HomeBGMCard> Cards { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		HomeBGMCard item = GameObjectUtility.AddControllerToGameObject<HomeBGMCard>(m_prefabCard1);
		HomeBGMCard item2 = GameObjectUtility.AddControllerToGameObject<HomeBGMCard>(m_prefabCard2);
		Cards = new List<HomeBGMCard> { item, item2 };
		HideAllCards();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public HomeBGMCard CreateCard(bool p1)
	{
		HomeBGMCard homeBGMCard = GameObjectUtility.AddControllerToGameObject<HomeBGMCard>(GameObjectInstanteUtil.Instantiate(p1 ? m_prefabCard1 : m_prefabCard2, m_layout.transform));
		homeBGMCard.Initlize("HomeBGMCard", p2: true);
		Cards.Add(homeBGMCard);
		return homeBGMCard;
	}

	public void ShowCards(List<ConfigDataBgmSongInfo> p1, Action<UIControllerBase> p2, int p3)
	{
		int p4 = GameStaticVar.gamePlayer._0024kce();
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataBgmSongInfo p5 = p1.get_Item(i);
			HomeBGMCard homeBGMCard = (Cards.IsIndexValid(i) ? Cards.get_Item(i) : CreateCard(i % 2 == 0));
			homeBGMCard.gameObject.name = $"Group{(i + 1).ToString()}";
			homeBGMCard.Inflate(i, p5, p4, p3);
			homeBGMCard.SetCardClickListener(p2);
			homeBGMCard.SetActive(p1: true);
		}
		for (int j = num; j < Cards.Count; j++)
		{
			Cards.get_Item(j).SetActive(p1: false);
		}
	}

	public void HideAllCards()
	{
		foreach (HomeBGMCard card in Cards)
		{
			card.SetActive(p1: false);
		}
	}

	public void RefreshDetail(string p1, string p2, string p3)
	{
		m_detailCompose.SetActiveSafely(!string.IsNullOrEmpty(p1));
		m_detailComposeText.text = ((p1 == null) ? string.Empty : p1);
		m_detailSinger.SetActiveSafely(!string.IsNullOrEmpty(p2));
		m_detailSingerText.text = ((p2 == null) ? string.Empty : p2);
		m_detailHero.SetActiveSafely(!string.IsNullOrEmpty(p3));
		m_detailHeroText.text = ((p3 == null) ? string.Empty : p3);
	}
}

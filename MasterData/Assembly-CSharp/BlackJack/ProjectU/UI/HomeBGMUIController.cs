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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public HomeBGMCard CreateCard(bool _1)
	{
		HomeBGMCard homeBGMCard = GameObjectUtility.AddControllerToGameObject<HomeBGMCard>(GameObjectInstanteUtil.Instantiate(_1 ? m_prefabCard1 : m_prefabCard2, m_layout.transform));
		homeBGMCard.Initlize("HomeBGMCard", _1: true);
		Cards.Add(homeBGMCard);
		return homeBGMCard;
	}

	public void ShowCards(List<ConfigDataBgmSongInfo> _1, Action<UIControllerBase> _1, int _1)
	{
		int num = GameStaticVar.gamePlayer._0024ibe();
		int num2 = _1?.Count ?? 0;
		for (int i = 0; i < num2; i++)
		{
			ConfigDataBgmSongInfo configDataBgmSongInfo = _1.get_Item(i);
			HomeBGMCard homeBGMCard = (Cards.IsIndexValid(i) ? Cards.get_Item(i) : CreateCard(i % 2 == 0));
			homeBGMCard.gameObject.name = $"Group{(i + 1).ToString()}";
			homeBGMCard.Inflate(i, configDataBgmSongInfo, num, _1);
			homeBGMCard.SetCardClickListener(_1);
			homeBGMCard.SetActive(_1: true);
		}
		for (int j = num2; j < Cards.Count; j++)
		{
			Cards.get_Item(j).SetActive(_1: false);
		}
	}

	public void HideAllCards()
	{
		foreach (HomeBGMCard card in Cards)
		{
			card.SetActive(_1: false);
		}
	}

	public void RefreshDetail(string _1, string _1, string _1)
	{
		m_detailCompose.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_detailComposeText.text = ((_1 == null) ? string.Empty : _1);
		m_detailSinger.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_detailSingerText.text = ((_1 == null) ? string.Empty : _1);
		m_detailHero.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_detailHeroText.text = ((_1 == null) ? string.Empty : _1);
	}
}

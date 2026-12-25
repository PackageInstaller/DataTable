using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuChapterSelectUICtrl : UIControllerBase
{
	private string m_prefabName;

	private List<YiJianLuChapterCard> m_cards;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./DetailGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./DetailGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_layout;

	[AutoBind("./DetailGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard;

	[AutoBind("./DetailGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabName = m_prefabCard.name;
		m_cards = new List<YiJianLuChapterCard> { GameObjectUtility.AddControllerToGameObject<YiJianLuChapterCard>(m_prefabCard) };
		HideAllCards();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public YiJianLuChapterCard CreateCard()
	{
		YiJianLuChapterCard yiJianLuChapterCard = GameObjectUtility.AddControllerToGameObject<YiJianLuChapterCard>(GameObjectInstanteUtil.Instantiate(m_prefabCard, m_layout.transform));
		yiJianLuChapterCard.Initlize("YiJianLuChapterCard", p2: true);
		m_cards.Add(yiJianLuChapterCard);
		return yiJianLuChapterCard;
	}

	public void ShowCards(List<ConfigDataSwordCompetitionChapterInfo> p1, Action<UIControllerBase> p2)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataSwordCompetitionChapterInfo p3 = p1.get_Item(i);
			YiJianLuChapterCard yiJianLuChapterCard = (m_cards.IsIndexValid(i) ? m_cards.get_Item(i) : CreateCard());
			yiJianLuChapterCard.name = $"{m_prefabName}_{i}";
			yiJianLuChapterCard.Inflate(p3, p2);
			yiJianLuChapterCard.SetActive(p1: true);
		}
		for (int j = num; j < m_cards.Count; j++)
		{
			m_cards.get_Item(j).SetActive(p1: false);
		}
	}

	public void HideAllCards()
	{
		foreach (YiJianLuChapterCard card in m_cards)
		{
			card.SetActive(p1: false);
		}
	}
}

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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public YiJianLuChapterCard CreateCard()
	{
		YiJianLuChapterCard yiJianLuChapterCard = GameObjectUtility.AddControllerToGameObject<YiJianLuChapterCard>(GameObjectInstanteUtil.Instantiate(m_prefabCard, m_layout.transform));
		yiJianLuChapterCard.Initlize("YiJianLuChapterCard", _1: true);
		m_cards.Add(yiJianLuChapterCard);
		return yiJianLuChapterCard;
	}

	public void ShowCards(List<ConfigDataSwordCompetitionChapterInfo> _1, Action<UIControllerBase> _1)
	{
		int num = _1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = _1.get_Item(i);
			YiJianLuChapterCard yiJianLuChapterCard = (m_cards.IsIndexValid(i) ? m_cards.get_Item(i) : CreateCard());
			yiJianLuChapterCard.name = $"{m_prefabName}_{i}";
			yiJianLuChapterCard.Inflate(configDataSwordCompetitionChapterInfo, _1);
			yiJianLuChapterCard.SetActive(_1: true);
		}
		for (int j = num; j < m_cards.Count; j++)
		{
			m_cards.get_Item(j).SetActive(_1: false);
		}
	}

	public void HideAllCards()
	{
		foreach (YiJianLuChapterCard card in m_cards)
		{
			card.SetActive(_1: false);
		}
	}
}

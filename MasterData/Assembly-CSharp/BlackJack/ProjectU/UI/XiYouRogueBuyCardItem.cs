using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueBuyCardItem : ScrollItemBaseUIController
{
	public Action<int> ActionOnCardDetailBtnClick;

	public Action<UIControllerBase> ActionOnCardBtnClick;

	private SouShenCardSimpleShortItemUIController m_cardCtrl;

	[AutoBind("./CardDummy/SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPrefab;

	[AutoBind("./CardDummy/SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardBtn;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectState;

	[AutoBind("./GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotGroup;

	[AutoBind("./GotGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gotCount;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardName;

	public bool IsSelect => m_selectState.gameObject.activeSelf;

	public int CardId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(m_cardPrefab);
		m_cardCtrl.Init();
		m_cardCtrl.EventOnDetailButtonClick = (int p1) =>
		{
			if (ActionOnCardDetailBtnClick != null)
			{
				ActionOnCardDetailBtnClick(p1);
			}
		};
		m_cardBtn.AddClickListener(OnCardBtnClick);
	}

	public void FillInfo(KeyValuePair<int, int> p1, int p2, bool p3 = false)
	{
		CardId = p1.Key;
		m_cardCtrl.UpdateItem(CardId, p2: false, p3: true, p4: true, p5: true);
		m_cardCtrl.SetCostText(p1.Value);
		m_gotCount.SetTextSafely(p2);
		m_gotGroup.SetActive(p2 > 0);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		if (configDataSouShenCardInfo != null)
		{
			m_cardName.SetTextSafely(configDataSouShenCardInfo.Name);
		}
		SetSelect(p3);
	}

	public void SetSelect(bool p1)
	{
		m_selectState.SetActive(p1);
	}

	private void OnCardBtnClick()
	{
		if (ActionOnCardBtnClick != null)
		{
			ActionOnCardBtnClick(this);
		}
	}
}

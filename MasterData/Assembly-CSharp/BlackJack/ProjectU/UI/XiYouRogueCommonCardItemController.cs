using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueCommonCardItemController : ScrollItemBaseUIController
{
	public Action<int> EventOnDetailButtonClick;

	public Action<int> EventOnButtonClick;

	private SouShenCardSimpleShortItemUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_emptyGroup;

	[AutoBind("./SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_shortCardGroup;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_valueGroup;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	public int CardId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(m_shortCardGroup.gameObject);
		m_itemCtrl.Init();
		m_itemCtrl.EventOnButtonClick = OnCardClick;
		m_itemCtrl.EventOnDetailButtonClick = OnCardDetalClick;
	}

	public void UpdateView(int p1, int p2 = 1, List<int> p3 = null, List<int> p4 = null)
	{
		CardId = p1;
		m_emptyGroup.SetActiveSafely(p1 == 0);
		m_shortCardGroup.SetActiveSafely(p1 != 0);
		m_valueGroup.SetActiveSafely(p1 != 0 && p2 > 1);
		if (p1 != 0)
		{
			m_itemCtrl.UpdateItem(p1, p2: false, p3: true, p4: true, p5: true);
			m_itemCtrl.SetCostText(SouShenCardGroupEditUtil.GetSouShenCardCost(p1, p3, p4));
			if (null != m_numTxt)
			{
				m_numTxt.text = p2.ToString();
			}
		}
	}

	public void UpdateSelect(int p1)
	{
		if (null != m_selectCtrl)
		{
			m_selectCtrl.SetToUIStateExtra((p1 == CardId) ? "Select" : "Normal");
		}
	}

	protected virtual void OnCardClick(int p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(p1);
		}
	}

	protected virtual void OnCardDetalClick(int p1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1);
		}
	}
}

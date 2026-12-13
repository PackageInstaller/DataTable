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

	public void UpdateView(int _1, int _1 = 1, List<int> _1 = null, List<int> _1 = null)
	{
		CardId = _1;
		m_emptyGroup.SetActiveSafely(_1 == 0);
		m_shortCardGroup.SetActiveSafely(_1 != 0);
		m_valueGroup.SetActiveSafely(_1 != 0 && _1 > 1);
		if (_1 != 0)
		{
			m_itemCtrl.UpdateItem(_1, false, true, true, true);
			m_itemCtrl.SetCostText(SouShenCardGroupEditUtil.GetSouShenCardCost(_1, _1, _1));
			if (null != m_numTxt)
			{
				m_numTxt.text = _1.ToString();
			}
		}
	}

	public void UpdateSelect(int _1)
	{
		if (null != m_selectCtrl)
		{
			m_selectCtrl.SetToUIStateExtra((_1 == CardId) ? "Select" : "Normal");
		}
	}

	protected virtual void OnCardClick(int _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(_1);
		}
	}

	protected virtual void OnCardDetalClick(int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1);
		}
	}
}

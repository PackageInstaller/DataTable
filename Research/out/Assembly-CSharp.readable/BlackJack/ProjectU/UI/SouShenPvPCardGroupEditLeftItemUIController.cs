using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPvPCardGroupEditLeftItemUIController : UIControllerBase
{
	public Action<int> EventOnDetailButtonClick;

	public Action<int> EventOnButtonClick;

	private SouShenCardSimpleShortItemUIController m_cardCtrl;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_cardNum;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_cardNumParent;

	[AutoBind("./SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_cardRoot;

	[AutoBind("./SearchGodShortCardPrefab/Root/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iconNumTxt;

	public int CardId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_cardRoot)
		{
			m_cardCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(m_cardRoot.gameObject);
		}
	}

	public void Init()
	{
		m_cardCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(m_cardRoot.gameObject);
		m_cardCtrl.Init();
		SouShenCardSimpleShortItemUIController cardCtrl = m_cardCtrl;
		cardCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(cardCtrl.EventOnDetailButtonClick, new Action<int>(OnDetailButtonClick));
		SouShenCardSimpleShortItemUIController cardCtrl2 = m_cardCtrl;
		cardCtrl2.EventOnButtonClick = (Action<int>)Delegate.Combine(cardCtrl2.EventOnButtonClick, new Action<int>(OnButtonClick));
	}

	public void UpdateView(int p1, int p2, int p3, bool p4, bool p5 = false)
	{
		CardId = p1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
		{
			if (null != m_cardRoot)
			{
				m_cardCtrl.UpdateItem(p1, p2: false, p3: true, p4, p5);
			}
			m_cardNumParent.SetActiveSafely(p3 > 1);
			if (null != m_cardNum)
			{
				m_cardNum.text = p3.ToString();
			}
			m_iconNumTxt.text = p2.ToString();
		}
	}

	private void OnDetailButtonClick(int p1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1);
		}
	}

	private void OnButtonClick(int p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(p1);
		}
	}
}

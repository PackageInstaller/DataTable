using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditLeftItemUIController : ScrollItemBaseUIController
{
	public Action<int, int> EventOnDetailButtonClick;

	private SouShenCardGroupEditItemCommonUIController m_cardCommonCtrl;

	private SouShenCardGroupEditCharItemUIController m_cardCharCtrl;

	private SouShenCardGroupEditMonsterItemUIController m_cardMonsterCtrl;

	private SouShenCardGroupEditSpellItemUIController m_cardSpellCtrl;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_cardNum;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_cardNumParent;

	[AutoBind("./CardDummy/SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_cardRoot;

	public int GroupId { get; private set; }

	public int CardId { get; private set; }

	public ENSouShenCardGroupCardType CardType { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_cardRoot)
		{
			m_cardCommonCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditItemCommonUIController>(m_cardRoot.gameObject);
			m_cardCommonCtrl.EventOnDetailButtonClick = OnDetailButtonClick;
			m_cardCommonCtrl.EnableRootButton(p1: false);
		}
	}

	public void UpdateView(int p1, ENSouShenCardGroupCardType p2, int p3)
	{
		CardId = p1;
		CardType = p2;
		GroupId = p3;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			projectUPlayerContext.GamePlayer._0024IFe(p3);
		}
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (null != m_cardCommonCtrl)
		{
			m_cardCommonCtrl.UpdateView(p1, p3, p2);
		}
		if (null != m_cardRoot)
		{
			switch (p2)
			{
			case ENSouShenCardGroupCardType.Character:
				if (null == m_cardCharCtrl)
				{
					m_cardCharCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditCharItemUIController>(m_cardRoot.gameObject);
				}
				m_cardCharCtrl.UpdateView(p1, p3, p2);
				break;
			case ENSouShenCardGroupCardType.Monster:
				if (null == m_cardMonsterCtrl)
				{
					m_cardMonsterCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditMonsterItemUIController>(m_cardRoot.gameObject);
				}
				m_cardMonsterCtrl.UpdateView(p1, p3, p2);
				break;
			case ENSouShenCardGroupCardType.Spell:
				if (null == m_cardSpellCtrl)
				{
					m_cardSpellCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditSpellItemUIController>(m_cardRoot.gameObject);
				}
				m_cardSpellCtrl.UpdateView(p1, p3, p2);
				break;
			}
		}
		int cardNumInGroup = SouShenCardGroupEditUtil.GetCardNumInGroup(p1, p3, p2);
		m_cardNumParent.SetActiveSafely(cardNumInGroup > 1);
		if (null != m_cardNum)
		{
			m_cardNum.text = cardNumInGroup.ToString();
		}
	}

	private void OnDetailButtonClick(int p1, int p2)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1, p2);
		}
	}
}

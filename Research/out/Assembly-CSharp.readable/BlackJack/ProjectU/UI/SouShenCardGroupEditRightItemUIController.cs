using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditRightItemUIController : ScrollItemBaseUIController
{
	public Action<int, int> EventOnDetailButtonClick;

	public Action<int, int, ENSouShenCardGroupCardType> EventOnSelectButtonClick;

	private SouShenCardGroupEditItemCommonUIController m_cardCommonCtrl;

	private SouShenCardGroupEditCharItemUIController m_cardCharCtrl;

	private SouShenCardGroupEditMonsterItemUIController m_cardMonsterCtrl;

	private SouShenCardGroupEditSpellItemUIController m_cardSpellCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNameTxt;

	[AutoBind("./NexText", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_newTag;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectGroup;

	[AutoBind("./SelectGroup/SelectTips", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_selectBtn;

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
		if (null != m_selectBtn)
		{
			m_selectBtn.OnClick.AddListener(OnSelectButtonClick);
		}
	}

	public void UpdateView(int p1, ENSouShenCardGroupCardType p2, int p3)
	{
		bool flag = SouShenCardGroupEditUtil.IsCardInGroup(p1, p3, p2);
		GroupId = (flag ? p3 : 0);
		CardId = p1;
		CardType = p2;
		if (null != m_cardCommonCtrl)
		{
			m_cardCommonCtrl.UpdateView(p1, GroupId, p2);
		}
		switch (p2)
		{
		case ENSouShenCardGroupCardType.Character:
			if (null == m_cardCharCtrl)
			{
				m_cardCharCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditCharItemUIController>(m_cardRoot.gameObject);
			}
			m_cardCharCtrl.UpdateView(p1, GroupId, p2);
			break;
		case ENSouShenCardGroupCardType.Monster:
			if (null == m_cardMonsterCtrl)
			{
				m_cardMonsterCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditMonsterItemUIController>(m_cardRoot.gameObject);
			}
			m_cardMonsterCtrl.UpdateView(p1, GroupId, p2);
			break;
		case ENSouShenCardGroupCardType.Spell:
			if (null == m_cardSpellCtrl)
			{
				m_cardSpellCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditSpellItemUIController>(m_cardRoot.gameObject);
			}
			m_cardSpellCtrl.UpdateView(p1, GroupId, p2);
			break;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		int cardNum = SouShenCardGroupEditUtil.GetCardNum(p1, p2);
		int cardNumInGroup = SouShenCardGroupEditUtil.GetCardNumInGroup(p1, GroupId, p2);
		string p4;
		if (cardNumInGroup > 1)
		{
			p4 = "Select22";
		}
		else if (cardNumInGroup <= 0)
		{
			p4 = ((cardNum > 1) ? "Tip2" : "Hide");
		}
		else
		{
			p4 = ((cardNum > 1) ? "Select21" : "Select11");
		}
		m_selectGroup.SetToUIStateExtra(p4);
		m_cardNameTxt.text = ((configDataSouShenCardInfo != null) ? configDataSouShenCardInfo.Name : "weizhi");
		m_newTag.SetActiveSafely(cardNum > 0 && SouShenCardGroupEditUtil.HaveRedPoint(p2, CardId));
		if (cardNum > 0)
		{
			SouShenCardGroupEditUtil.RemoveRedPoint(p2, CardId);
		}
	}

	private void OnDetailButtonClick(int p1, int p2)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1, p2);
		}
	}

	private void OnSelectButtonClick()
	{
		if (EventOnSelectButtonClick != null)
		{
			EventOnSelectButtonClick(CardId, GroupId, CardType);
		}
	}
}

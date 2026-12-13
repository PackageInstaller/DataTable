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
			m_cardCommonCtrl.EnableRootButton(_1: false);
		}
		if (null != m_selectBtn)
		{
			m_selectBtn.OnClick.AddListener(OnSelectButtonClick);
		}
	}

	public void UpdateView(int _1, ENSouShenCardGroupCardType _1, int _1)
	{
		bool flag = SouShenCardGroupEditUtil.IsCardInGroup(_1, _1, _1);
		GroupId = (flag ? _1 : 0);
		CardId = _1;
		CardType = _1;
		if (null != m_cardCommonCtrl)
		{
			m_cardCommonCtrl.UpdateView(_1, GroupId, _1);
		}
		switch (_1)
		{
		case ENSouShenCardGroupCardType.Character:
			if (null == m_cardCharCtrl)
			{
				m_cardCharCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditCharItemUIController>(m_cardRoot.gameObject);
			}
			m_cardCharCtrl.UpdateView(_1, GroupId, _1);
			break;
		case ENSouShenCardGroupCardType.Monster:
			if (null == m_cardMonsterCtrl)
			{
				m_cardMonsterCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditMonsterItemUIController>(m_cardRoot.gameObject);
			}
			m_cardMonsterCtrl.UpdateView(_1, GroupId, _1);
			break;
		case ENSouShenCardGroupCardType.Spell:
			if (null == m_cardSpellCtrl)
			{
				m_cardSpellCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditSpellItemUIController>(m_cardRoot.gameObject);
			}
			m_cardSpellCtrl.UpdateView(_1, GroupId, _1);
			break;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		int cardNum = SouShenCardGroupEditUtil.GetCardNum(_1, _1);
		int cardNumInGroup = SouShenCardGroupEditUtil.GetCardNumInGroup(_1, GroupId, _1);
		string text;
		if (cardNumInGroup > 1)
		{
			text = "Select22";
		}
		else if (cardNumInGroup <= 0)
		{
			text = ((cardNum > 1) ? "Tip2" : "Hide");
		}
		else
		{
			text = ((cardNum > 1) ? "Select21" : "Select11");
		}
		m_selectGroup.SetToUIStateExtra(text);
		m_cardNameTxt.text = ((configDataSouShenCardInfo != null) ? configDataSouShenCardInfo.Name : "weizhi");
		m_newTag.SetActiveSafely(cardNum > 0 && SouShenCardGroupEditUtil.HaveRedPoint(_1, CardId));
		if (cardNum > 0)
		{
			SouShenCardGroupEditUtil.RemoveRedPoint(_1, CardId);
		}
	}

	private void OnDetailButtonClick(int _1, int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1, _1);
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

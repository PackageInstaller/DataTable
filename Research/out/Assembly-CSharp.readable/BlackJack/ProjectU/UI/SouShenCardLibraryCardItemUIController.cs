using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardLibraryCardItemUIController : UIControllerBase
{
	private int m_cardId;

	private SouShenCardSimpleShortItemUIController m_cardCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./CardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardRoot;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedObj;

	[AutoBind("./CanSynthesized", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeObj;

	[AutoBind("./NexText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTag;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countGroup;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardCtrl = SouShenCardSimpleShortItemUIController.CreateUIController(m_cardRoot.transform);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		EventOnButtonClick = null;
		m_cardCtrl = m_cardRoot.GetComponentInChildren<SouShenCardSimpleShortItemUIController>();
		m_cardCtrl.Init();
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(int p1, int p2)
	{
		m_cardId = p1;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		ENSouShenCardGroupCardType eNCardType = SouShenUIUtility.GetENCardType(configDataSouShenCardInfo.CardType);
		m_cardCtrl.UpdateItem(m_cardId, p2: false, p3: false, SouShenCardGroupEditUtil.HaveCard(p1, eNCardType), p5: true);
		int p3 = 0;
		m_composeObj.SetActiveSafely(GameStaticVar.gamePlayer._0024XFe(m_cardId, out p3));
		m_selectedObj.SetActiveSafely(m_cardId == p2);
		m_nameText.SetTextSafely(configDataSouShenCardInfo.Name);
		int cardNum = SouShenCardGroupEditUtil.GetCardNum(p1, eNCardType);
		m_countText.text = cardNum.ToString();
		m_newTag.SetActiveSafely(cardNum > 0 && SouShenCardGroupEditUtil.HaveRedPoint(eNCardType, m_cardId));
		if (cardNum > 0)
		{
			SouShenCardGroupEditUtil.RemoveRedPoint(eNCardType, m_cardId);
		}
		m_countGroup.SetActiveSafely(cardNum > 1);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_cardId);
		}
	}
}

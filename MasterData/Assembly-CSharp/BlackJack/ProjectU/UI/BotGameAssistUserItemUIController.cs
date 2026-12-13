using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistUserItemUIController : UIControllerBase
{
	private BotGameAssistUserInfo m_userInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SelectedState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDunmmy;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameObj;

	public event Action<string> EventOnButtonClick;

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public int GetItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(BotGameAssistUserInfo _1, bool _1)
	{
		m_userInfo = _1;
		CommonUIStateController numStateCtrl = m_numStateCtrl;
		string text;
		if (m_userInfo.Rank == 1)
		{
			text = "One";
		}
		else if (m_userInfo.Rank == 2)
		{
			text = "Two";
		}
		else
		{
			text = ((m_userInfo.Rank == 3) ? "Third" : "Num");
		}
		numStateCtrl.SetToUIStateExtra(text);
		m_rankText.SetTextSafely(m_userInfo.Rank);
		m_nameText.SetTextSafely(m_userInfo.UserInfoRT.Name);
		m_levelText.SetTextSafely(m_userInfo.UserInfoRT.Level);
		UIUtility.SetPlayerHead(m_userInfo.UserInfoRT, m_charImage, m_rarityImage, m_headFrameObj, _1: false);
		UIUtility.SetPlayerNameplate(m_nameTagDunmmy, m_userInfo.UserInfoRT.EquipTitleId);
		if (m_scrollItemCtrl != null)
		{
			m_selectStateCtrl.SetToUIStateExtra(_1 ? "Selected" : "Normal");
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null && m_userInfo != null)
		{
			EventOnButtonClick(m_userInfo._0024yfb());
		}
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetRankItemUIControllerBase : UIControllerBase
{
	protected RankingListPlayerInfo m_playerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numStateCtrl;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./HeadGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroButton;

	[AutoBind("./HeadGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadGroup/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./HeadGroup/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./HeadGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, p2: false);
		m_heroButton.onClick.RemoveListener(OnPlayerStrongCharClickCb);
		m_heroButton.onClick.AddListener(OnPlayerStrongCharClickCb);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, p1);
	}

	protected void UpdateBaseInfo(int p1, RankingListPlayerInfo p2)
	{
		m_playerInfo = p2;
		UIUtility.SetPlayerHead(m_playerInfo.UserSummary, m_charImage, m_rarityImage, m_frameImage, p5: false);
		m_levelText.text = m_playerInfo.UserSummary.Level.ToString();
		m_nameText.text = m_playerInfo.UserSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, m_playerInfo.UserSummary.EquipTitleId);
		m_stateCtrl.SetToUIStateExtra((p1 % 2 == 0) ? "White" : "Empty");
		m_numStateCtrl.SetToUIStateExtra(p1 switch
		{
			2 => "three", 
			1 => "two", 
			0 => "one", 
			_ => "Num", 
		});
		m_numText.SetTextSafely(p1 + 1);
	}

	protected void OnPlayerStrongCharClickCb()
	{
		if (m_playerInfo != null && EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(m_playerInfo.UserSummary);
		}
	}
}

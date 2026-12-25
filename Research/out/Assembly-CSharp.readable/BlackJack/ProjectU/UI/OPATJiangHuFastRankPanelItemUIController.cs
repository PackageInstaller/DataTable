using System;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJiangHuFastRankPanelItemUIController : UIControllerBase
{
	private RankingListPlayerInfo m_playerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numState;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./HeadDummy01/HeasdImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadDummy01/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameGroup/Image01/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameGroup/TextGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./HeadDummy01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strongCharBtn;

	public int ItemIndex => m_scrollCtrl.ItemIndex;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public void Init()
	{
		m_scrollCtrl.Init(this, p2: false);
		EventOnStrongCharBtnClick = null;
		m_strongCharBtn.onClick.RemoveListener(OnPlayerStrongCharClickCb);
		m_strongCharBtn.onClick.AddListener(OnPlayerStrongCharClickCb);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdatePanel(RankingListPlayerInfo p1, int p2)
	{
		m_playerInfo = p1;
		m_switchState.SetToUIStateExtra((p2 % 2 == 0) ? "State01" : "State02");
		m_numState.SetToUIStateExtra(p2 switch
		{
			2 => "three", 
			1 => "two", 
			0 => "one", 
			_ => "Num", 
		});
		m_numText.text = (p2 + 1).ToString();
		UIUtility.SetPlayerHead(p1.UserSummary, m_charImage, m_rarityImage, m_frameImage, p5: false);
		m_levelText.text = p1.UserSummary.Level.ToString();
		m_nameText.text = p1.UserSummary.Name;
		int currChannelIdFromUserId = CommonUtility.GetCurrChannelIdFromUserId(p1.UserSummary.UserId);
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			if (server.m_bornChannelId == currChannelIdFromUserId)
			{
				m_serverText.text = server.m_serverName;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(99999 - p1.Score);
		stringBuilder.Append(ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip));
		m_scoreText.SetTextSafely(stringBuilder.ToString());
	}

	private void OnPlayerStrongCharClickCb()
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(m_playerInfo.UserSummary);
		}
	}
}

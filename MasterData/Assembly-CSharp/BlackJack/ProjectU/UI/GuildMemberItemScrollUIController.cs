using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildMemberItemScrollUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_onlineCtrl;

	[AutoBind("./IdentityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_identyCtrl;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarity;

	[AutoBind("./RarityImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_head;

	[AutoBind("./RarityImage/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrame;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./IdentityState/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./CombatText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battle;

	[AutoBind("./ActiveText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityText;

	[AutoBind("./FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_offlineText;

	private string switchStateName
	{
		get
		{
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && memeberInfo != null && memeberInfo.Summary != null && memeberInfo.Summary.UserId == projectUPlayerContext.GamePlayer._0024PeD())
			{
				return "Self";
			}
			if (ItemIndex % 2 != 0)
			{
				return "Normal";
			}
			return "White";
		}
	}

	public GuildMemberInfo memeberInfo { get; private set; }

	public void UpdateInfo(GuildMemberInfo _1)
	{
		memeberInfo = _1;
		if (memeberInfo != null && memeberInfo.Summary != null)
		{
			UIUtility.SetPlayerHead(memeberInfo.Summary, m_head, m_rarity, m_headFrame);
			TimeSpan timeSpan = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now) - memeberInfo.Summary.LogoutTime;
			m_offlineText.text = (memeberInfo.Summary.Online ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildOnline) : UIUtility.TimeSpanToString5(timeSpan));
			m_level.text = memeberInfo.Summary.Level.ToString();
			m_name.text = memeberInfo.Summary.Name;
			m_activityText.text = memeberInfo.ActivityPoint.ToString();
			m_battle.text = memeberInfo.Summary.AllCharBattlePower.ToString();
			m_title.text = GuildUIUtil.GetTitleName(memeberInfo.Title);
			string text;
			if (memeberInfo.Title == GuildTitle.Chairman)
			{
				text = "Red";
			}
			else
			{
				text = ((memeberInfo.Title == GuildTitle.Oridinary) ? "Gray" : "Yellow");
			}
			text = (memeberInfo.Summary.Online ? text : "Grey");
			m_identyCtrl.SetToUIStateExtra(text);
			m_onlineCtrl.SetToUIStateExtra(memeberInfo.Summary.Online ? "Online" : "Offline");
			m_stateCtrl.SetToUIStateExtra(memeberInfo.Summary.Online ? "Online" : "Offline");
			m_switchCtrl.SetToUIStateExtra(switchStateName);
		}
	}

	public void UpdateSelect(GuildMemberInfo _1)
	{
	}
}

using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRemindBattleItemController : ScrollItemBaseUIController
{
	private GuildMemberInfo m_memberInfo;

	public ButtonEx m_remindBtn;

	public CommonUIStateController m_remindCtrl;

	public CommonUIStateController m_stateCtrl;

	public Image m_rarity;

	public Image m_head;

	public Transform m_headFrame;

	public Text m_leveTxt;

	public Text m_playerNameTxt;

	public Text m_stageValueTxt;

	public Text m_seasonValueTxt;

	private event Action<GuildMemberInfo> m_eventOnRemindBtnClick;

	private event Action<string> m_eventOnPlayerItemClick;

	public void Init()
	{
		Init(this);
		m_remindBtn = transform.Find("ButtonGroup/RemindButton").GetComponent<ButtonEx>();
		m_remindCtrl = transform.Find("ButtonGroup/RemindButton").GetComponent<CommonUIStateController>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_remindBtn.OnClick.AddListener(OnRemindBtnClick);
		transform.Find("HeadFrameGroup/CharImage").GetComponent<ButtonEx>().OnClick.AddListener(OnPlayerItemBtnClick);
		m_rarity = transform.Find("HeadFrameGroup/CharImage/RarityImage").GetComponent<Image>();
		m_head = transform.Find("HeadFrameGroup/CharImage/CharImage").GetComponent<Image>();
		m_headFrame = transform.Find("HeadFrameGroup/CharImage/HeroFrameDummy");
		m_leveTxt = transform.Find("HeadFrameGroup/LevelValueText").GetComponent<Text>();
		m_playerNameTxt = transform.Find("NameText").GetComponent<Text>();
		m_seasonValueTxt = transform.Find("SeasonValueText").GetComponent<Text>();
		m_stageValueTxt = transform.Find("StageValueText").GetComponent<Text>();
	}

	public void UpdateView(GuildMemberInfo p1, Action<GuildMemberInfo> p2, Action<string> p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		m_memberInfo = p1;
		if (m_memberInfo != null && m_memberInfo.Summary != null && guild != null)
		{
			m_eventOnPlayerItemClick = p3;
			m_eventOnRemindBtnClick = p2;
			string p4 = ((ItemIndex % 2 == 0) ? "WithWhiteBG" : "WithNoWhiteBG");
			if (m_memberInfo.UserId == projectUPlayerContext.GamePlayer._0024qkD())
			{
				p4 = "WithOrangeBG";
			}
			m_stateCtrl.SetToUIStateExtra(p4, p2: true, p3: false);
			UIUtility.SetPlayerHeadIcon(m_memberInfo.Summary, m_head, m_rarity, m_headFrame);
			m_leveTxt.text = m_memberInfo.Summary.Level.ToString();
			m_playerNameTxt.text = m_memberInfo.Summary.Name;
			bool flag = m_memberInfo.GuildBattleStageBattleTimes >= guild._0024McC();
			m_remindBtn.interactable = !m_memberInfo.IsUrgeAttack && !flag;
			m_remindBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra((!m_remindBtn.interactable) ? "Grey" : "Normal");
			m_stageValueTxt.text = m_memberInfo.GuildBattleStageBattleTimes.ToString();
			m_seasonValueTxt.text = m_memberInfo.GuildBattleSeasonBattleTimes.ToString();
		}
	}

	private void OnRemindBtnClick()
	{
		if (m_eventOnRemindBtnClick != null)
		{
			m_eventOnRemindBtnClick(m_memberInfo);
		}
	}

	private void OnPlayerItemBtnClick()
	{
		if (m_memberInfo != null && m_eventOnPlayerItemClick != null)
		{
			m_eventOnPlayerItemClick(m_memberInfo.UserId);
		}
	}
}

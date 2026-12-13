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

public class GuildBattleReportPastSubItemController : MonoBehaviour
{
	private GuildBattleSeasonRecordGuildInfo m_info;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_numberState;

	public Image m_rarity;

	public Image m_head;

	public Transform m_headFrame;

	public ButtonEx m_distanceTipBtn;

	public Text m_leveTxt;

	public Text m_playerNameTxt;

	public Text m_distanceTxt;

	public Text m_rankTxt;

	private event Action<string> m_eventOnPlayerItemClick;

	private void Awake()
	{
		m_rarity = transform.Find("CharImage/CharImage (1)/RarityImage").GetComponent<Image>();
		m_head = transform.Find("CharImage/CharImage (1)/CharImage").GetComponent<Image>();
		m_headFrame = transform.Find("CharImage/CharImage (1)/HeadFrameDummy");
		m_leveTxt = transform.Find("LevelImage/LevelText").GetComponent<Text>();
		m_playerNameTxt = transform.Find("NameText").GetComponent<Text>();
		m_stateCtrl = transform.Find("SwitchState").GetComponent<CommonUIStateController>();
		m_numberState = transform.Find("NumState").GetComponent<CommonUIStateController>();
		m_distanceTxt = transform.Find("IntegralValue1").GetComponent<Text>();
		m_rankTxt = transform.Find("NumState/Rank").GetComponent<Text>();
		m_distanceTipBtn = transform.Find("ClickArea").GetComponent<ButtonEx>();
		m_distanceTipBtn.OnClick.AddListener(OnDistanceTipBtnClick);
		transform.Find("CharImage/CharImage (1)").GetComponent<ButtonEx>().OnClick.AddListener(OnPlayerItemBtnClick);
	}

	public void UpdateView(int _1, GuildBattleSeasonRecordGuildInfo _1, Action<string> _1)
	{
		m_eventOnPlayerItemClick = _1;
		m_info = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && _1.Chairman != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			IGuild guild = projectUPlayerContext.GamePlayer._0024mxd();
			UIUtility.SetPlayerHeadIcon(_1.Chairman.HeadIcon, m_head, m_rarity, m_headFrame);
			m_leveTxt.text = _1.Chairman.Level.ToString();
			m_playerNameTxt.text = _1.GuildName;
			m_distanceTxt.text = _1.Distance.ToString();
			string text = ((_1 < 1) ? "None" : "Other");
			switch (_1)
			{
			case 1:
				text = "First";
				break;
			case 2:
				text = "Second";
				break;
			case 3:
				text = "Third";
				break;
			}
			m_numberState.SetToUIStateExtra(text);
			m_stateCtrl.SetToUIStateExtra((transform.GetSiblingIndex() % 2 == 1) ? "White" : "Normal");
			if (guild != null && guild._0024wAC() == _1.GuildId)
			{
				m_stateCtrl.SetToUIStateExtra("Orange");
			}
			m_rankTxt.text = _1.ToString();
		}
	}

	private void OnDistanceTipBtnClick()
	{
		GuildBattleUtil.ShowDistanceDesc(m_distanceTipBtn.gameObject);
	}

	private void OnPlayerItemBtnClick()
	{
		if (m_info != null && m_info.Chairman != null && m_eventOnPlayerItemClick != null)
		{
			m_eventOnPlayerItemClick(m_info.Chairman.UserId);
		}
	}
}

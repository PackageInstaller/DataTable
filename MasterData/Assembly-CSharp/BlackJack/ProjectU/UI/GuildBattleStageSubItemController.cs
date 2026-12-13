using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageSubItemController : MonoBehaviour
{
	private GuildBattleStageRecordGuildInfo m_info;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_numberState;

	public Image m_rarity;

	public Image m_head;

	public Transform m_headFrame;

	public ButtonEx m_distanceTipBtn;

	public ButtonEx m_scoreTipBtn;

	public Text m_leveTxt;

	public Text m_playerNameTxt;

	public Text m_distanceTxt;

	public Text m_scoreTxt;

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
		m_rankTxt = transform.Find("NumState/Rank").GetComponent<Text>();
		m_distanceTxt = transform.Find("IntegralValue2").GetComponent<Text>();
		m_scoreTxt = transform.Find("IntegralValue1").GetComponent<Text>();
		m_distanceTipBtn = transform.Find("Button2").GetComponent<ButtonEx>();
		m_distanceTipBtn.OnClick.AddListener(OnDistanceTipBtnClick);
		m_scoreTipBtn = transform.Find("Button1").GetComponent<ButtonEx>();
		m_scoreTipBtn.OnClick.AddListener(OnScoreTipBtnClick);
		transform.Find("CharImage/CharImage (1)").GetComponent<ButtonEx>().OnClick.AddListener(OnPlayerItemBtnClick);
	}

	public void UpdateView(int _1, GuildBattleStageRecordGuildInfo _1, Action<string> _1)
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
			int num = ((_1.Distance > _1.LastDistance) ? (_1.Distance - _1.LastDistance) : 0);
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleStageReachTargetHint);
			m_distanceTxt.text = ((_1.LastDistance >= GuildBattleMainUIUtil.GetBattleGroupMaxScore()) ? text : ("+" + num));
			m_scoreTxt.text = _1.Score.ToString();
			string text2 = ((_1 < 1) ? "None" : "Other");
			switch (_1)
			{
			case 1:
				text2 = "First";
				break;
			case 2:
				text2 = "Second";
				break;
			case 3:
				text2 = "Third";
				break;
			}
			m_numberState.SetToUIStateExtra(text2);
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

	private void OnScoreTipBtnClick()
	{
		GuildBattleUtil.ShowDistanceDesc(m_scoreTipBtn.gameObject);
	}

	private void OnPlayerItemBtnClick()
	{
		if (m_info != null && m_info.Chairman != null && m_eventOnPlayerItemClick != null)
		{
			m_eventOnPlayerItemClick(m_info.Chairman.UserId);
		}
	}
}

using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleReportBattleItemController : ScrollItemBaseUIController
{
	private GuildBattleReportInfo m_reportInfo;

	public ButtonEx m_replayBtn;

	public ButtonEx m_scoreTipBtn;

	public CommonUIStateController m_replayCtrl;

	public CommonUIStateController m_stateCtrl;

	public Image m_rarity;

	public Image m_head;

	public Transform m_headFrame;

	public Text m_leveTxt;

	public Text m_plusTxt;

	public Text m_playerNameTxt;

	public Text m_attackNameTxt;

	public Text m_typeTxt;

	private bool IsValidReport
	{
		get
		{
			if (m_reportInfo == null)
			{
				return false;
			}
			return m_reportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value;
		}
	}

	private string TypeName
	{
		get
		{
			if (m_reportInfo == null)
			{
				return string.Empty;
			}
			if (m_reportInfo.BattleType == GuildBattleReportBattleType.GuildAttack)
			{
				return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReplayGuildName), m_reportInfo.DefenderGuildName);
			}
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReplayPVEName);
		}
	}

	private string PlayerName
	{
		get
		{
			if (m_reportInfo == null)
			{
				return string.Empty;
			}
			if (m_reportInfo.BattleType == GuildBattleReportBattleType.GuildAttack)
			{
				return m_reportInfo.DefenderName;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_reportInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey);
		}
	}

	private event Action<GuildBattleReportInfo> m_eventOnReplayBtnClick;

	private event Action<string> m_eventOnPlayerItemClick;

	public void Init()
	{
		Init(this);
		m_replayBtn = transform.Find("ButtonGroup/ReviewButton").GetComponent<ButtonEx>();
		m_replayCtrl = transform.Find("ButtonGroup/ReviewButton").GetComponent<CommonUIStateController>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_replayBtn.OnClick.AddListener(OnReplayBtnClick);
		m_scoreTipBtn = transform.Find("ItemGroup").GetComponent<ButtonEx>();
		m_scoreTipBtn.OnClick.AddListener(OnScoreTipBtnClick);
		transform.Find("HeadFrameGroup/CharImage").GetComponent<ButtonEx>().OnClick.AddListener(OnPlayerItemBtnClick);
		m_rarity = transform.Find("HeadFrameGroup/CharImage/RarityImage").GetComponent<Image>();
		m_head = transform.Find("HeadFrameGroup/CharImage/CharImage").GetComponent<Image>();
		m_headFrame = transform.Find("HeadFrameGroup/CharImage/HeadFrameDummy");
		m_leveTxt = transform.Find("HeadFrameGroup/LevelValueText").GetComponent<Text>();
		m_plusTxt = transform.Find("ItemGroup/PlusText").GetComponent<Text>();
		m_playerNameTxt = transform.Find("GameVategoryGroup/NameText1").GetComponent<Text>();
		m_attackNameTxt = transform.Find("GameVategoryGroup/NameText").GetComponent<Text>();
		m_typeTxt = transform.Find("GameVategoryGroup/CategoryText").GetComponent<Text>();
	}

	public void UpdateView(GuildBattleReportInfo p1, Action<GuildBattleReportInfo> p2, Action<string> p3)
	{
		m_eventOnPlayerItemClick = p3;
		m_eventOnReplayBtnClick = p2;
		m_reportInfo = p1;
		string p4 = ((ItemIndex % 2 == 0) ? "WithWhiteBG" : "WithNoWhiteBG");
		m_stateCtrl.SetToUIStateExtra(p4, p2: true, p3: false);
		m_replayCtrl.SetToUIStateExtra(IsValidReport ? "Normal" : "Grey", p2: true, p3: false);
		if (m_reportInfo != null)
		{
			UIUtility.SetPlayerHeadIcon(p1.AttackerInfo.HeadIcon, m_head, m_rarity, m_headFrame);
			m_leveTxt.text = p1.AttackerInfo.Level.ToString();
			m_playerNameTxt.text = PlayerName;
			m_attackNameTxt.text = p1.AttackerInfo.Name;
			m_typeTxt.text = TypeName;
			m_plusTxt.text = "+" + p1.AttackerInfo.Score;
		}
	}

	private void OnReplayBtnClick()
	{
		if (IsValidReport && m_eventOnReplayBtnClick != null)
		{
			m_eventOnReplayBtnClick(m_reportInfo);
		}
	}

	private void OnPlayerItemBtnClick()
	{
		if (m_reportInfo != null && m_reportInfo.AttackerInfo != null && m_eventOnPlayerItemClick != null)
		{
			m_eventOnPlayerItemClick(m_reportInfo.AttackerInfo.UserId);
		}
	}

	private void OnScoreTipBtnClick()
	{
		GuildBattleUtil.ShowScoreItemDesc(m_scoreTipBtn.gameObject);
	}
}

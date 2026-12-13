using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditPlayerItem : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Image m_head;

	public Image m_rarity;

	public Transform m_headFrame;

	public Text m_name;

	public GameObject m_dotText;

	public Text m_level;

	public Text m_power;

	public GameObject m_selectImage;

	private GuildMemberInfo m_info;

	public int ItemIndex { get; private set; }

	public event Action<GuildExpeditPlayerItem> EventOnScrollCellIndex;

	public event Action<GuildMemberInfo> EventOnItemClick;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_head = transform.Find("IconImage").GetComponent<Image>();
		m_rarity = transform.Find("QaulityImage").GetComponent<Image>();
		m_headFrame = transform.Find("HeadFrameDummy");
		m_name = transform.Find("NameText").GetComponent<Text>();
		m_dotText = ((null != m_name) ? m_name.transform.Find("DotText").gameObject : null);
		m_level = transform.Find("LevelText").GetComponent<Text>();
		m_power = transform.Find("PowerText").GetComponent<Text>();
		m_selectImage = transform.Find("SelectImage").gameObject;
		transform.GetComponent<PoolObject>().EventOnScrollCellIndex += OnScrollCellIndex;
		transform.GetComponent<ButtonEx>().onClick.AddListener(OnPlayerBtnClick);
	}

	private void OnScrollCellIndex(int _1)
	{
		ItemIndex = _1;
		if (EventOnScrollCellIndex != null)
		{
			EventOnScrollCellIndex(this);
		}
	}

	private void OnPlayerBtnClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_info);
		}
	}

	public void ShowPlayerInfo(GuildMemberInfo _1)
	{
		m_info = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_info != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && m_info.Summary != null)
		{
			bool flag = GuildUIUtilExpedit.HaveFightLatestBoss(m_info.UserId);
			bool flag2 = m_info.Summary.Online || projectUPlayerContext.GamePlayer._0024PeD() == m_info.UserId;
			m_power.text = GuildUIUtilExpedit.GetFightLatestBossValue(m_info.UserId).ToString();
			m_level.text = m_info.Summary.Level.ToString();
			m_name.text = m_info.Summary.Name;
			m_dotText.SetActiveSafely(m_name.preferredWidth > m_name.rectTransform.sizeDelta.x);
			UIUtility.SetPlayerHead(m_info.Summary, m_head, m_rarity, m_headFrame, !flag && !flag2);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (flag)
			{
				text = "Normal";
			}
			else
			{
				text = ((!flag2) ? "Offline" : "Normal");
			}
			stateCtrl.SetToUIStateExtra(text);
			m_power.gameObject.SetActiveSafely(flag);
			m_selectImage.SetActiveSafely(flag);
		}
	}
}

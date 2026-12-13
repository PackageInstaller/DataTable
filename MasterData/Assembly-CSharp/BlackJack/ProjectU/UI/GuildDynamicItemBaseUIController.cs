using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicItemBaseUIController : MonoBehaviour
{
	public Action<GuildMomentInfo> EventOnMomentItemClick;

	public Action<GuildMomentInfo> EventOnMomentHeadItemClick;

	public Transform m_sendTime;

	public Text m_sendTimeTxt;

	public Transform m_charImageGroup;

	public Transform m_charNameGroup;

	public GuildMomentInfo MomentInfo { get; protected set; }

	private void Awake()
	{
		Init();
	}

	protected virtual void Init()
	{
		m_sendTime = transform.Find("Time");
		if (null != m_sendTime)
		{
			m_sendTimeTxt = transform.Find("Time/FrameImage/Text").GetComponent<Text>();
		}
		m_charImageGroup = transform.Find("Info/RarityImage");
		m_charNameGroup = transform.Find("Info/InfoGroup");
		ButtonEx clickBtn = GetClickBtn();
		if (null != clickBtn)
		{
			clickBtn.OnClick.AddListener(SpeedBtnClick);
		}
		if (m_charImageGroup != null)
		{
			Button component = m_charImageGroup.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(HeadIconBtnClick);
			}
		}
	}

	protected ButtonEx GetClickBtn()
	{
		Transform transform = base.transform.Find("Info/DetailGroup/Button");
		if (!(null != transform))
		{
			return null;
		}
		return transform.GetComponent<ButtonEx>();
	}

	public virtual void UpdateInfo(GuildMomentInfo _1, bool _1)
	{
		MomentInfo = _1;
		if (_1 != null)
		{
			UpdateSystemTimeTxt();
			UpdateCharGroup();
		}
	}

	protected void UpdateSystemTimeTxt()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_sendTime == null || MomentInfo == null || projectUPlayerContext == null)
		{
			return;
		}
		m_sendTime.SetActiveSafely(_1: true);
		if (m_sendTimeTxt != null)
		{
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			DateTime sendTime = MomentInfo.SendTime;
			if (sendTime.Day < currServerTime.Day)
			{
				string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
				m_sendTimeTxt.text = sendTime.ToString(text);
			}
			else
			{
				m_sendTimeTxt.text = sendTime.ToString("HH:mm");
			}
		}
	}

	protected void UpdateCharGroup()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GuildMemberInfo guildMemeberInfoByUserId = GuildUIUtil.GetGuildMemeberInfoByUserId(MomentInfo.UserId);
		if (MomentInfo != null && projectUPlayerContext != null && guildMemeberInfoByUserId != null && guildMemeberInfoByUserId.Summary != null)
		{
			if (m_charImageGroup != null)
			{
				Image component = m_charImageGroup.GetComponent<Image>();
				Image component2 = m_charImageGroup.Find("CharImage").GetComponent<Image>();
				Transform transform = m_charImageGroup.Find("CharImage/HeadFrameDummy");
				m_charImageGroup.Find("CharImage/LevelImage/Text").GetComponent<Text>().text = guildMemeberInfoByUserId.Summary.Level.ToString();
				UIUtility.SetPlayerHead(guildMemeberInfoByUserId.Summary, component2, component, transform);
			}
			if (m_charNameGroup != null)
			{
				GuildTitle titleByUserId = GuildUIUtil.GetTitleByUserId(MomentInfo.UserId);
				string titleName = GuildUIUtil.GetTitleName(titleByUserId);
				m_charNameGroup.Find("Title").GetComponent<CommonUIStateController>().SetToUIStateExtra((titleByUserId == GuildTitle.Chairman) ? "Red" : "Yellow");
				m_charNameGroup.Find("Title/Text").GetComponent<Text>().text = titleName;
				m_charNameGroup.Find("NameText").GetComponent<Text>().text = guildMemeberInfoByUserId.Summary.Name;
			}
		}
	}

	protected void SpeedBtnClick()
	{
		if (EventOnMomentItemClick != null)
		{
			EventOnMomentItemClick(MomentInfo);
		}
	}

	protected void HeadIconBtnClick()
	{
		if (EventOnMomentHeadItemClick != null)
		{
			EventOnMomentHeadItemClick(MomentInfo);
		}
	}
}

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

public sealed class PlayerSimpleInfoUIController : UIControllerBase
{
	private BusinessCard m_playerInfo;

	private UserSummary m_userSummary;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelRoot;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerIcon;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/CharImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerGreyIcon;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameTransform;

	[AutoBind("./Detail/PlayerInfo/CharHeadState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charHeadState;

	[AutoBind("./Detail/PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/PlayerInfo/NameFrame/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/PlayerInfo/NameFrame/Image/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Detail/PlayerInfo/UnionNameFrame", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unionNameFrame;

	[AutoBind("./Detail/PlayerInfo/UnionNameFrame/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unionText;

	[AutoBind("./Detail/PlayerInfo/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_frameState;

	[AutoBind("./Detail/PlayerInfo/FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_frameText;

	[AutoBind("./Detail/Button/MessageImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_watchButton;

	[AutoBind("./Detail/Button/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deleteFriendButton;

	[AutoBind("./Detail/Button/ChatImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatButton;

	[AutoBind("./Detail/Button/RecruitUnion", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recruitBtn;

	[AutoBind("./Detail/Button/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendButton;

	[AutoBind("./Detail/Button/ShieldImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shieldButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGButton;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelOpenOrCloseStateCtrl;

	[AutoBind("./Detail/Button/ReportImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reportButton;

	[AutoBind("./Detail/Button/Discuss", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_discuss;

	[AutoBind("./Detail/Button/TopArenaDiscuss", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_peakArenaPVPButton;

	[AutoBind("./Detail/Button/ZhuluDiscuss", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_peakArenaPlusPVPButton;

	public Vector2 PanelSize => GetPanelSize();

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UserSummary> EventOnReportButtonClick;

	public event Action<UserSummary> EventOnRecruitBtnClick;

	public event Action<string> EventOnWatchCardButtonClick;

	public event Action EventOnPrivateChatButtonClick;

	public event Action<UserSummary> EventOnDeleteFriendButtonClick;

	public event Action<string> EventOnAddFriendButtonClick;

	public event Action<string> EventOnBlockButtonClick;

	public event Action<string> EventOnLikeButtonClick;

	public event Action EventOnBGButtonClick;

	public event Action<UserSummary> EventOnPvpButtonClick;

	public event Action<UserSummary, bool> EventOnPeakArenaPVPButtonClick;

	public void UpdatePlayerInfo(UserSummary _1, bool _1, bool _1, bool _1, bool _1, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType _1)
	{
		m_userSummary = _1;
		m_playerNameText.text = m_userSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, m_userSummary.EquipTitleId);
		m_levelText.text = m_userSummary.Level.ToString();
		bool online = m_userSummary.Online;
		UIUtility.SetPlayerHeadIcon(m_userSummary, m_playerIcon, m_rarityImage, m_headFrameTransform, !online);
		m_frameState.SetToUIStateExtra(online ? "Online" : "Offline");
		if (online)
		{
			m_frameText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FriendOnline);
		}
		else
		{
			TimeSpan timeSpan = m_playerContext.GetCurrServerTime() - m_userSummary.LogoutTime;
			m_frameText.text = UIUtility.TimeSpanToString5(timeSpan);
		}
		m_chatButton.SetActiveSafely(_1: true);
		m_addFriendButton.SetActiveSafely(_1: false);
		m_deleteFriendButton.SetActiveSafely(_1: false);
		m_shieldButton.SetActiveSafely(_1: false);
		if (_1)
		{
			m_deleteFriendButton.SetActiveSafely(_1: true);
		}
		else
		{
			m_shieldButton.SetActiveSafely(_1: true);
			m_addFriendButton.SetActiveSafely(_1: true);
		}
		m_reportButton.SetActiveSafely(_1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Chat && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ReportPlayerButton, _1: false));
		m_discuss.SetActiveSafely(_1 && (_1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Chat || _1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend));
		m_peakArenaPVPButton.SetActiveSafely(IsShowPeakArenaPVPButton(_1, _1, _1));
		m_peakArenaPlusPVPButton.SetActiveSafely(IsShowPeakArenaPlusPVPButton(_1, _1, _1));
		GuildTitle guildTitle = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? GuildUIUtil.GetTitleByUserId(projectUPlayerContext.GamePlayer._0024PeD()) : GuildTitle.Oridinary);
		m_recruitBtn.SetActiveSafely(guildTitle == GuildTitle.Chairman || guildTitle == GuildTitle.ViceChairman);
		bool flag = !string.IsNullOrEmpty(_1.GuildName);
		m_unionNameFrame.SetToUIStateExtra(flag ? "normal" : "gray");
		if (flag)
		{
			m_unionText.text = _1.GuildName;
		}
	}

	public void ShowOrHide(bool _1)
	{
		m_panelOpenOrCloseStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public Rect GetViewRect()
	{
		Vector3[] array = new Vector3[4];
		(m_bGButton.gameObject.transform as RectTransform).GetWorldCorners(array);
		return new Rect(size: new Vector2(array[3].x - array[0].x, array[1].y - array[0].y), position: array[0]);
	}

	public Vector2 GetPanelSize()
	{
		Canvas.ForceUpdateCanvases();
		Vector3[] array = new Vector3[4];
		(m_panelRoot.transform as RectTransform).GetWorldCorners(array);
		return new Vector2(Mathf.Abs(array[2].x - array[0].x), Mathf.Abs(array[2].y - array[0].y));
	}

	public void SetPanelPosition(Vector3 _1)
	{
		m_panelRoot.transform.position = _1;
		Vector3 localPosition = m_panelRoot.transform.localPosition;
		m_panelRoot.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_watchButton.onClick.AddListener(OnWatchCardButtonClick);
		m_chatButton.onClick.AddListener(OnPrivateChatButtonClick);
		m_deleteFriendButton.onClick.AddListener(OnDeleteFriendButtonClick);
		m_addFriendButton.onClick.AddListener(OnAddFriendButtonClick);
		m_shieldButton.onClick.AddListener(OnBlockButtonClick);
		m_bGButton.onClick.AddListener(OnBGButtonClick);
		m_reportButton.onClick.AddListener(OnReportButtonClick);
		m_discuss.onClick.AddListener(OnPvpButtonClick);
		m_peakArenaPVPButton.onClick.AddListener(() =>
		{
			OnPeakArenaPVPButtonClick(_1: false);
		});
		m_peakArenaPlusPVPButton.onClick.AddListener(() =>
		{
			OnPeakArenaPVPButtonClick(_1: true);
		});
		m_recruitBtn.onClick.AddListener(OnRecruitBtnClick);
	}

	private bool IsShowPeakArenaPVPButton(UserSummary _1, bool _1, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType _1)
	{
		if (_1 && (_1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Chat || _1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend))
		{
			return PeakArenaUtils.IsFuncOpen(_1: false);
		}
		return false;
	}

	private bool IsShowPeakArenaPlusPVPButton(UserSummary _1, bool _1, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType _1)
	{
		if (_1 && (_1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Chat || _1 == PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend))
		{
			if (!PeakArenaUtils.IsPlusFuncOpen(_1: false))
			{
				return PeakArenaUtils.CanMultiMatch();
			}
			return true;
		}
		return false;
	}

	private void OnRecruitBtnClick()
	{
		if (EventOnRecruitBtnClick != null)
		{
			EventOnRecruitBtnClick(m_userSummary);
		}
	}

	private void OnWatchCardButtonClick()
	{
		if (EventOnWatchCardButtonClick != null)
		{
			EventOnWatchCardButtonClick(m_userSummary.UserId);
		}
	}

	private void OnPrivateChatButtonClick()
	{
		if (EventOnPrivateChatButtonClick != null)
		{
			EventOnPrivateChatButtonClick();
		}
	}

	private void OnDeleteFriendButtonClick()
	{
		if (EventOnDeleteFriendButtonClick != null)
		{
			EventOnDeleteFriendButtonClick(m_userSummary);
		}
	}

	private void OnAddFriendButtonClick()
	{
		if (EventOnAddFriendButtonClick != null)
		{
			EventOnAddFriendButtonClick(m_userSummary.UserId);
		}
	}

	private void OnBlockButtonClick()
	{
		if (EventOnBlockButtonClick != null)
		{
			EventOnBlockButtonClick(m_userSummary.UserId);
		}
	}

	private void OnLikeButtonClick()
	{
		if (EventOnLikeButtonClick != null)
		{
			EventOnLikeButtonClick(m_userSummary.UserId);
		}
	}

	private void OnBGButtonClick()
	{
		if (EventOnBGButtonClick != null)
		{
			EventOnBGButtonClick();
		}
	}

	private void OnReportButtonClick()
	{
		if (EventOnReportButtonClick != null)
		{
			EventOnReportButtonClick(m_userSummary);
		}
	}

	private void OnPvpButtonClick()
	{
		if (EventOnPvpButtonClick != null)
		{
			EventOnPvpButtonClick(m_userSummary);
		}
	}

	private void OnPeakArenaPVPButtonClick(bool _1)
	{
		if (EventOnPeakArenaPVPButtonClick != null)
		{
			EventOnPeakArenaPVPButtonClick(m_userSummary, _1);
		}
	}
}

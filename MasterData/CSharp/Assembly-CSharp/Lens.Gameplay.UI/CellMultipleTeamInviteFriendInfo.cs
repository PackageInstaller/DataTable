using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamInviteFriendInfo : UIModule
{
	protected const string ACTIVE_BTN_INVITE = "active_btn_invite";

	protected const string ACTIVE_BTN_PASS = "active_btn_pass";

	protected const string ACTIVE_BTN_REFUSE = "active_btn_refuse";

	protected const string TEXT_LEVEL = "text_level";

	protected const string ACTIVE_BTN_INVITE_WAIT = "active_btn_invite_wait";

	protected const string TEXT_WAIT_TIME = "text_wait_time";

	protected const string TEXT_NO_SIGN_NAME = "text_no_sign_name";

	protected const string ON_CLICK_INVITE = "on_click_invite";

	protected const string ON_CLICK_WAIT = "on_click_wait";

	protected const string TEXT_PLAYER_NAME = "text_player_name";

	protected const string TEXT_SIGN = "text_sign";

	protected const string ACTIVE_SIGN = "active_sign";

	protected const string ACTIVE_NO_TITLE = "active_noTitle";

	protected GameObjectBinderWrapBool m_activeBtnInvite;

	protected GameObjectBinderWrapBool m_activeBtnPass;

	protected GameObjectBinderWrapBool m_activeBtnRefuse;

	protected LTextMeshProUGUIBinderWrap<string> m_textLevel;

	protected GameObjectBinderWrapBool m_activeBtnInviteWait;

	protected LTextMeshProUGUIBinderWrap<string> m_textWaitTime;

	protected LTextMeshProUGUIBinderWrap<string> m_textNoSignName;

	protected LButtonBinderWrap<UnityAction> m_onClickInvite;

	protected LButtonBinderWrap<UnityAction> m_onClickWait;

	protected LTextMeshProUGUIBinderWrap<string> m_textPlayerName;

	protected LTextMeshProUGUIBinderWrap<string> m_textSign;

	protected GameObjectBinderWrapBool m_activeSign;

	protected GameObjectBinderWrapBool m_activeNoTitle;

	protected const string BTN_GAMEPAD_SUBMIT = "btn_gamepad_submit";

	protected const string BTN_INVITE = "btn_invite";

	protected const string BTN_WAIT = "btn_wait";

	protected const string TRAN_HEAD = "tran_head";

	protected LButton m_btnGamepadSubmit;

	protected LButton m_btnInvite;

	protected LButton m_btnWait;

	protected RectTransform m_tranHead;

	private ModuleHeadPic m_headPic;

	private TeamMatchStore m_teamMatchStore;

	private PlayerInfoData m_playerInfo;

	private CampaignType m_campaignType;

	private int m_systemId;

	private int m_timerId;

	private float m_cdEndTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepadSubmit = bind.GetComponent<LButton>("btn_gamepad_submit");
		m_btnInvite = bind.GetComponent<LButton>("btn_invite");
		m_btnWait = bind.GetComponent<LButton>("btn_wait");
		m_tranHead = bind.GetComponent<RectTransform>("tran_head");
		m_activeBtnInvite = new GameObjectBinderWrapBool("active_btn_invite", bind);
		m_activeBtnPass = new GameObjectBinderWrapBool("active_btn_pass", bind);
		m_activeBtnRefuse = new GameObjectBinderWrapBool("active_btn_refuse", bind);
		m_textLevel = new LTextMeshProUGUIBinderWrap<string>("text_level", bind);
		m_activeBtnInviteWait = new GameObjectBinderWrapBool("active_btn_invite_wait", bind);
		m_textWaitTime = new LTextMeshProUGUIBinderWrap<string>("text_wait_time", bind);
		m_textNoSignName = new LTextMeshProUGUIBinderWrap<string>("text_no_sign_name", bind);
		m_onClickInvite = new LButtonBinderWrap<UnityAction>("on_click_invite", bind);
		m_onClickWait = new LButtonBinderWrap<UnityAction>("on_click_wait", bind);
		m_textPlayerName = new LTextMeshProUGUIBinderWrap<string>("text_player_name", bind);
		m_textSign = new LTextMeshProUGUIBinderWrap<string>("text_sign", bind);
		m_activeSign = new GameObjectBinderWrapBool("active_sign", bind);
		m_activeNoTitle = new GameObjectBinderWrapBool("active_noTitle", bind);
	}

	public override void Created()
	{
		m_headPic = AddModule<ModuleHeadPic, GameObject>(this, m_tranHead.gameObject);
		m_teamMatchStore = StoreManager.GetStore<TeamMatchStore>();
		m_onClickInvite.Add = _OnClickInvite;
		m_onClickWait.Add = _OnClickWait;
		m_btnGamepadSubmit?.onClick.AddListener(_OnClickGamepadSubmit);
		m_textNoSignName.Value = TDWordsTable.GetValue("residual_code_cellfriendchatinfo_02");
		m_activeBtnRefuse.Value = false;
		m_activeBtnInviteWait.Value = false;
		m_activeBtnPass.Value = false;
	}

	public override void OnClose()
	{
		_StopInviteCDTimer();
		m_onClickInvite.Remove = _OnClickInvite;
		m_onClickWait.Remove = _OnClickWait;
		m_btnGamepadSubmit?.onClick.RemoveAllListeners();
		base.OnClose();
	}

	public void SetData(PlayerInfoData playerInfo, CampaignType campaignType, int systemId)
	{
		if (playerInfo != null)
		{
			m_playerInfo = playerInfo;
			m_campaignType = campaignType;
			m_systemId = systemId;
			_Refresh();
		}
	}

	private void _Refresh()
	{
		_RefreshPlayerInfo();
		_RefreshWaitingState();
	}

	private void _RefreshPlayerInfo()
	{
		m_headPic.SetHeadPic(m_playerInfo.id, null);
		m_textLevel.Value = m_playerInfo.level.ToString();
		if ((m_playerInfo.preffixTitle == 0 || m_playerInfo.preffixTitle == 171000) && (m_playerInfo.suffixTitle == 0 || m_playerInfo.suffixTitle == 172000))
		{
			m_activeSign.Value = false;
			m_activeNoTitle.Value = true;
		}
		else
		{
			string playerTitle = TDPlayerTitleTable.GetPlayerTitle(m_playerInfo.preffixTitle, m_playerInfo.suffixTitle);
			if (string.IsNullOrEmpty(playerTitle))
			{
				m_activeSign.Value = false;
				m_activeNoTitle.Value = true;
			}
			else
			{
				m_activeSign.Value = true;
				m_activeNoTitle.Value = false;
				m_textSign.Value = playerTitle;
			}
		}
		m_textPlayerName.Value = m_playerInfo.playerName;
	}

	private void _RefreshWaitingState()
	{
		bool flag = m_teamMatchStore.IsInviteInCD(m_playerInfo.id);
		m_activeBtnInvite.Value = !flag;
		m_activeBtnInviteWait.Value = flag;
		if (flag)
		{
			m_cdEndTime = (float)m_teamMatchStore.GetInviteCdEndInterval(m_playerInfo.id);
			_StartInviteCDTimer();
		}
	}

	private void _StartInviteCDTimer()
	{
		_StopInviteCDTimer();
		m_timerId = TimerMgr.instance.Once(_OnInviteTimerEnd, (float)m_teamMatchStore.GetInviteCdEndInterval(m_playerInfo.id), m_teamMatchStore.GetInviteCdTimerTag());
	}

	private void _StopInviteCDTimer()
	{
		if (m_timerId > 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = 0;
		}
	}

	private void _OnInviteTimerEnd(float delta)
	{
		_StopInviteCDTimer();
		_RefreshWaitingState();
	}

	private void _OnClickInvite()
	{
		if (m_playerInfo != null)
		{
			m_teamMatchStore.req_InviteFriendJoinTeam(m_campaignType, m_systemId, m_playerInfo.id);
			_RefreshWaitingState();
		}
	}

	private void _OnClickWait()
	{
		if (m_playerInfo == null)
		{
			return;
		}
		double num = math.floor(m_teamMatchStore.GetInviteCdEndInterval(m_playerInfo.id));
		if (num <= 0.0)
		{
			if (num < 0.0)
			{
				MJLog.LogError("邀请好友倒计时错误，剩余时间： {0}s", num);
			}
			_StopInviteCDTimer();
			_RefreshWaitingState();
		}
		else
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", StringTool.Format(TDWordsTable.GetValue("notice_multiplayer_tips"), num));
		}
	}

	private void _OnClickGamepadSubmit()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeBtnInviteWait.Value)
			{
				m_btnWait?.PerformClick();
			}
			else if (m_activeBtnInvite.Value)
			{
				m_btnInvite?.PerformClick();
			}
		}
	}

	private void _OnFriendReject(TeamMatchEvents eType, VarList varList)
	{
		varList.GetUint(0);
		_ = m_playerInfo.id;
	}
}

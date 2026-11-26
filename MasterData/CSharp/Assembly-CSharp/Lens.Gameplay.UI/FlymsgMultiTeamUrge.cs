using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgMultiTeamUrge : FlymsgModule
{
	public class TeamUrgeParam : IClass
	{
		public ulong id;

		public string name;

		public string des;

		public string title;

		public Action refuseCall;

		public Action acceptCall;

		public Action acceptJumpCall;

		public Action<bool> openOrCloseCall;

		public float timeLen;

		public int bubbleType;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			id = 0uL;
			name = null;
			des = null;
			title = null;
			refuseCall = null;
			acceptCall = null;
			acceptJumpCall = null;
			openOrCloseCall = null;
		}
	}

	private const string txt_name = "txt_name";

	private const string txt_desc = "txt_desc";

	private const string txt_title = "txt_title";

	private const string imgFill = "imgFill";

	private const string active_keyBtnY = "active_keyBtnY";

	private const string active_keyBtnN = "active_keyBtnN";

	private const string anim_playAnimation = "anim_playAnimation";

	private const string rectHeadPic = "cellHeadPic";

	private const string onClickAccept = "onClickAccept";

	private const string onClickNo = "onClickNo";

	private const string onAnimEnd = "onAnimEnd";

	private ulong playerID;

	private string playerName;

	private string des;

	private string title;

	private bool hasHandledResult;

	private bool hasExecutedClose;

	private bool isAccepted;

	private bool isClosing;

	private int timerHideAnim;

	private int timerHandleSlider;

	private Tween detailCountdownTween;

	private ModuleHeadPic headPic;

	private Action m_acceptCall;

	private Action m_refuseCall;

	private Action m_acceptJumpCall;

	private float m_timeLen;

	private const string TimeKey = "FlymsgMultiTeamUrgeTimeKey";

	private Action<bool> m_openOrCloseCall;

	private int bubbleType;

	public override void Created()
	{
		base.Created();
		RectTransform rectTransform = bind.Get<RectTransform>("cellHeadPic");
		headPic = AddModule<ModuleHeadPic, GameObject>(this, rectTransform.gameObject);
		bind.SetAction("onClickAccept", DoAccept);
		bind.SetAction("onClickNo", DoReject);
		bind.SetActionString("onAnimEnd", OnTimerHideAnimFinish);
		des = TDWordsTable.Get("nestcoop_invite_hurry_text1");
		m_acceptCall = OnAccept;
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.CloseAllBubble, OnCloseAllBubble);
	}

	protected override void SetData(object data)
	{
		TeamUrgeParam teamUrgeParam = data as TeamUrgeParam;
		bubbleType = 0;
		if (teamUrgeParam != null)
		{
			bubbleType = teamUrgeParam.bubbleType;
			m_refuseCall = teamUrgeParam.refuseCall;
			m_acceptCall = teamUrgeParam.acceptCall;
			des = teamUrgeParam.des;
			title = teamUrgeParam.title;
			m_acceptJumpCall = teamUrgeParam.acceptJumpCall;
			m_timeLen = teamUrgeParam.timeLen;
			playerID = teamUrgeParam.id;
			playerName = teamUrgeParam.name;
			m_openOrCloseCall = teamUrgeParam.openOrCloseCall;
		}
		else
		{
			m_timeLen = TDGameTable.QueryFloat(ConstType.NESTCOOP_WINDOW_TIME_URGE, 3f);
			m_acceptJumpCall = DefaultJump;
			(playerID, playerName) = ((ulong, string))data;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		m_openOrCloseCall?.Invoke(obj: true);
		string val = TDWordsTable.Get("nestcoop_invite_source", playerName);
		bind.SetString("txt_name", val);
		bind.SetString("txt_desc", des);
		if (!string.IsNullOrEmpty(title))
		{
			bind.SetString("txt_title", title);
		}
		bind.SetString("anim_playAnimation", "anim_nestcoop_readyInvite_show");
		headPic.SetHeadPic(playerID, null, isGetNewBaseInfo: true);
		timerHandleSlider = TimerMgr.instance.Once(OnTimerHandleSlider, 0.5f, "handleSliderMulti");
		if (AppConfigManager.IsPcPlatformForUI)
		{
			bind.SetBool("active_keyBtnY", val: true);
			bind.SetBool("active_keyBtnN", val: true);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, DoAccept);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, DoReject);
		}
		else
		{
			bind.SetBool("active_keyBtnY", val: false);
			bind.SetBool("active_keyBtnN", val: false);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_openOrCloseCall?.Invoke(obj: false);
		m_openOrCloseCall = null;
		detailCountdownTween?.Kill();
		detailCountdownTween = null;
		TimerMgr.instance.Stop(timerHideAnim);
		TimerMgr.instance.Stop(timerHandleSlider);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, DoAccept);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, DoReject);
		m_acceptCall = null;
		m_acceptJumpCall = null;
		m_refuseCall = null;
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.CloseAllBubble, OnCloseAllBubble);
	}

	private void DoAccept(bool isPress)
	{
		DoAccept();
	}

	private void OnAccept()
	{
		if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanResponseMultiFlyMsg())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("notice_cannot_goscene4"));
		}
	}

	private void OnCloseAllBubble(TeamMatchEvents eventEnum, VarList pram)
	{
		if (bubbleType == 1)
		{
			CloseFlymsg();
		}
	}

	private void DoAccept()
	{
		if (!isClosing && !hasHandledResult)
		{
			m_acceptCall();
			hasHandledResult = true;
			isAccepted = true;
			PlayHideAnimation();
		}
	}

	private void DoReject(bool isPress)
	{
		DoReject();
	}

	private void DoReject()
	{
		if (!isClosing && !hasHandledResult)
		{
			m_refuseCall?.Invoke();
			hasHandledResult = true;
			isAccepted = false;
			PlayHideAnimation();
		}
	}

	private void PlayHideAnimation()
	{
		isClosing = true;
		bind.SetString("anim_playAnimation", "anim_nestcoop_readyInvite_hide");
		if (timerHideAnim > 0)
		{
			TimerMgr.instance.Stop(timerHideAnim);
		}
		timerHideAnim = TimerMgr.instance.Once(OnTimerHideAnimFinish, 1f, "SafeCloseTimer");
	}

	private void OnTimerHandleSlider(float t)
	{
		bind.SetFloat("imgFill", 1f);
		float timeLen = m_timeLen;
		detailCountdownTween?.Kill();
		detailCountdownTween = DOTween.To(DetailGetter, DetailSetter, 0f, timeLen).SetEase(Ease.Linear).OnComplete(PlayHideAnimation);
	}

	private void OnTimerHideAnimFinish(float t)
	{
		OnTimerHideAnimFinish();
	}

	private void OnTimerHideAnimFinish(string animName)
	{
		if (!(m_timeLen > 0f))
		{
			OnTimerHideAnimFinish();
		}
	}

	private void DefaultJump()
	{
		UIManager.BackToRoot((bool success) =>
		{
			if (success)
			{
				LSharedCommonAlert.Shared.Close(null);
				UIManager.Open("pageNestTeam");
			}
		});
	}

	private void OnTimerHideAnimFinish()
	{
		if (!hasExecutedClose)
		{
			hasExecutedClose = true;
			if (isAccepted)
			{
				m_acceptJumpCall?.Invoke();
			}
			CloseFlymsg();
		}
	}

	private float DetailGetter()
	{
		return bind.Get<LImage>("imgFill").fillAmount;
	}

	private void DetailSetter(float value)
	{
		bind.SetFloat("imgFill", value);
	}
}

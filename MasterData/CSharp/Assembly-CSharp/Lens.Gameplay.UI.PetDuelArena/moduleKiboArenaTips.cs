using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

public class moduleKiboArenaTips : UIModule
{
	protected const string TXT_TIPS = "txt_Tips";

	protected const string RAPID = "rapid";

	protected const string ERROR = "error";

	protected const string NORMAL = "normal";

	protected const string ANIMATION = "animation";

	protected const string ANIMATION_END = "animation_end";

	protected const string TXT_RAPID_TIP = "txt_rapidTip";

	protected const string TXT_ERROR_TIP = "txt_errorTip";

	protected const string TXT_NORMAL_TIP = "txt_normalTip";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected GameObjectBinderWrapBool m_rapid;

	protected GameObjectBinderWrapBool m_error;

	protected GameObjectBinderWrapBool m_normal;

	protected LAnimationBinderWrap<string> m_animation;

	protected LAnimationBinderWrap<UnityAction<string>> m_animationEnd;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRapidTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtErrorTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalTip;

	private Animation anim;

	private LAnimation Lanim;

	private bool IsForever;

	private bool m_restoreForeverTips;

	private CanvasGroup _canvasGroup;

	private TimerComponent m_timer;

	private RectTransform m_rectTransform;

	private float m_originalPosY;

	private const float KILL_NOTIFY_OFFSET_Y = -100f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_Tips", bind);
		m_rapid = new GameObjectBinderWrapBool("rapid", bind);
		m_error = new GameObjectBinderWrapBool("error", bind);
		m_normal = new GameObjectBinderWrapBool("normal", bind);
		m_animation = new LAnimationBinderWrap<string>("animation", bind);
		m_animationEnd = new LAnimationBinderWrap<UnityAction<string>>("animation_end", bind);
		m_txtRapidTip = new LTextMeshProUGUIBinderWrap<string>("txt_rapidTip", bind);
		m_txtErrorTip = new LTextMeshProUGUIBinderWrap<string>("txt_errorTip", bind);
		m_txtNormalTip = new LTextMeshProUGUIBinderWrap<string>("txt_normalTip", bind);
	}

	public override void Created()
	{
		anim = gameObject.GetComponent<Animation>();
		anim.enabled = false;
		Lanim = gameObject.GetComponent<LAnimation>();
		Lanim.enabled = false;
		m_timer = AddComponent<TimerComponent>();
		IsForever = false;
		_canvasGroup = gameObject.GetComponent<CanvasGroup>();
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		m_originalPosY = m_rectTransform.anchoredPosition.y;
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaInFightChange, OnSummonCallback);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KillNotifyVisibleChanged, OnKillNotifyVisibleChanged);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.ShowTips, OnShowTipsHandler);
		ClearTips();
	}

	public override void OnClose()
	{
		ClearTips();
		base.OnClose();
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaInFightChange, OnSummonCallback);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KillNotifyVisibleChanged, OnKillNotifyVisibleChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ShowTips, OnShowTipsHandler);
	}

	private void OnServerStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFinish)
		{
			ClearTips();
			SCKiboDuelArenaResultInfo kiboDuelArenaResultInfo = AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo;
			string text = string.Empty;
			bool flag = false;
			switch (kiboDuelArenaResultInfo.result)
			{
			case KiboDuelFinType.KiboDuelFinDraw:
				switch (kiboDuelArenaResultInfo.reason)
				{
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonInvalid:
					text = "ui_kiboDuel_53";
					break;
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonBattle:
					text = "ui_kiboDuel_53";
					break;
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonTimeout:
					text = "ui_kiboDuel_56";
					break;
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonPlayerQuit:
					text = "ui_kiboDuel_58";
					break;
				}
				if (!string.IsNullOrEmpty(text))
				{
					m_normal.Value = true;
				}
				break;
			case KiboDuelFinType.KiboDuelFinCamp1Win:
				flag = AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Blue;
				break;
			case KiboDuelFinType.KiboDuelFinCamp2Win:
				flag = AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Red;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				switch (kiboDuelArenaResultInfo.reason)
				{
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonBattle:
					return;
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonTimeout:
					text = (flag ? "ui_kiboDuel_54" : "ui_kiboDuel_55");
					break;
				case KiboDuelArenaFinReason.KiboDuelArenaFinReasonPlayerQuit:
					text = (flag ? "ui_kiboDuel_57" : "ui_kiboDuel_58");
					break;
				}
				if (!string.IsNullOrEmpty(text))
				{
					GameObjectBinderWrapBool gameObjectBinderWrapBool = (flag ? m_rapid : m_error);
					gameObjectBinderWrapBool.Value = true;
				}
			}
			ShowTips(text);
		}
		else
		{
			_ = AzurWorld.KiboDuelArenaMgr.serverStatus;
			_ = 6;
		}
	}

	private void OnSummonCallback(EWorldEvent e, VarList v)
	{
		if (e == EWorldEvent.KiboArenaSummon || e == EWorldEvent.KiboArenaInFightChange)
		{
			UpdateScore();
		}
	}

	private void UpdateScore()
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusFinish && (!m_restoreForeverTips || !m_timer.FindTimer("AnimHide")))
		{
			int count = AzurWorld.KiboDuelArenaMgr.GetSelfListEnitityId().Count;
			int count2 = AzurWorld.KiboDuelArenaMgr.GetEnemyListEnitityId().Count;
			_ = string.Empty;
			int num = 0;
			if (count == 0 && count2 > 0)
			{
				num = -1;
			}
			if (num != 0)
			{
				ClearTips();
				IsForever = true;
				GameObjectBinderWrapBool gameObjectBinderWrapBool = ((num > 0) ? m_rapid : m_error);
				gameObjectBinderWrapBool.Value = true;
				string tipsKey = ((num > 0) ? "ui_kiboDuel_50" : "ui_kiboDuel_49");
				ShowTips(tipsKey);
			}
			else
			{
				ClearTips();
			}
		}
	}

	private void ShowTips(string tipsKey)
	{
		if (tipsKey == string.Empty)
		{
			ClearTips();
			return;
		}
		SetText(TDWordsTable.GetValue(tipsKey));
		_canvasGroup.alpha = 1f;
		if (!IsForever)
		{
			m_timer.AddTimerOnce("AnimHide", AnimHide, 2f);
		}
	}

	private void AnimHide(float time)
	{
		bool restoreForeverTips = m_restoreForeverTips;
		ClearTips();
		if (restoreForeverTips)
		{
			UpdateScore();
		}
	}

	private void AnimHide(string animName)
	{
		if (animName.Equals("anim_petDuel_tips_show"))
		{
			if (!IsForever)
			{
				m_animation.Value = "anim_petDuel_tips_hide";
				anim.Play();
			}
		}
		else
		{
			ClearTips();
		}
	}

	private void OnKillNotifyVisibleChanged(EKiboDuelEvent e, VarList v)
	{
		bool flag = v.GetBool(0);
		Vector2 anchoredPosition = m_rectTransform.anchoredPosition;
		anchoredPosition.y = (flag ? (m_originalPosY + -100f) : m_originalPosY);
		m_rectTransform.anchoredPosition = anchoredPosition;
	}

	private void OnShowTipsHandler(EKiboArenaSystemEvent e, VarList v)
	{
		string text = v?.GetString(0);
		if (!string.IsNullOrEmpty(text))
		{
			bool restoreForeverTips = IsForever || m_restoreForeverTips;
			ClearTips();
			m_restoreForeverTips = restoreForeverTips;
			m_rapid.Value = true;
			SetText(text);
			_canvasGroup.alpha = 1f;
			m_timer.AddTimerOnce("AnimHide", AnimHide, 2f);
		}
	}

	private void ClearTips()
	{
		if (m_timer.FindTimer("AnimHide"))
		{
			m_timer.RemoveTimer("AnimHide");
		}
		IsForever = false;
		m_restoreForeverTips = false;
		m_rapid.Value = false;
		m_error.Value = false;
		m_normal.Value = false;
		m_txtTips.Value = string.Empty;
		_canvasGroup.alpha = 0f;
	}

	private void SetText(string txt)
	{
		m_txtTips.Value = txt;
		m_txtNormalTip.Value = txt;
		m_txtRapidTip.Value = txt;
		m_txtErrorTip.Value = txt;
	}
}

using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public abstract class CellDungeonEntrustEntrance : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string IMG_BANNER = "img_banner";

	protected const string ACTIVE_LOCKED = "active_locked";

	protected const string ON_CLICK_ENTER = "on_click_enter";

	protected const string ACTIVE_PROGRESS = "active_progress";

	protected const string ACTIVE_PROGRESS_ICON = "active_progress_icon";

	protected const string ACTIVE_PROGRESS_DESC = "active_progress_desc";

	protected const string IMG_PROGRESS_ICON = "img_progress_icon";

	protected const string TXT_PROGRESS_DESC = "txt_progress_desc";

	protected const string TXT_PROGRESS_VALUE = "txt_progress_value";

	protected const string ACTIVE_COUNT_DOWN = "active_count_down";

	protected const string TXT_LEFT_TIME = "txt_left_time";

	protected const string ACTIVE_SELF = "active_self";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string IMG_LOCK_MASK = "img_lock_mask";

	protected const string INTERACTABLE_BTN = "interactable_btn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgBanner;

	protected GameObjectBinderWrapBool m_activeLocked;

	protected LButtonBinderWrap<UnityAction> m_onClickEnter;

	protected GameObjectBinderWrapBool m_activeProgress;

	protected GameObjectBinderWrapBool m_activeProgressIcon;

	protected GameObjectBinderWrapBool m_activeProgressDesc;

	protected LImageBinderWrap<string> m_imgProgressIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgressDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgressValue;

	protected GameObjectBinderWrapBool m_activeCountDown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLeftTime;

	protected GameObjectBinderWrapBool m_activeSelf;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LImageBinderWrap<string> m_imgLockMask;

	protected LButtonBinderWrapBool m_interactableBtn;

	protected const string TRAN_EXTRA_INFO = "tran_extraInfo";

	protected const string TRAN_REDDOT = "tran_reddot";

	protected const string TRAN_REWARD_UP = "tran_rewardUp";

	protected const string RECT_NEW_RED_DOT = "rect_new_redDot";

	protected RectTransform m_tranExtraInfo;

	protected RectTransform m_tranReddot;

	protected RectTransform m_tranRewardUp;

	protected RectTransform m_rectNewRedDot;

	private const float TIP_TIME = 3f;

	private const string TRAINING_LUA_RED_KEY = "EntrustTrainEnter";

	protected ModuleRewardUp moduleRewardUp;

	protected TDDungeonEntrustType config;

	protected Action<Action<Action<bool>>> onEnter;

	protected string progressIcon;

	protected string progressDesc;

	protected string progressVal;

	protected double endTime;

	protected float timeRefreshInterval = 60f;

	private int m_timerId = -1;

	private string m_entranceImg;

	private bool m_unlock;

	protected DungeonEntrustEntranceExInfoPosition extraInfoPos;

	protected RectTransform tranNewRedDot => m_rectNewRedDot;

	protected GameObject go_redDot => m_tranReddot.gameObject;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranExtraInfo = bind.GetComponent<RectTransform>("tran_extraInfo");
		m_tranReddot = bind.GetComponent<RectTransform>("tran_reddot");
		m_tranRewardUp = bind.GetComponent<RectTransform>("tran_rewardUp");
		m_rectNewRedDot = bind.GetComponent<RectTransform>("rect_new_redDot");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgBanner = new LImageBinderWrap<string>("img_banner", bind);
		m_activeLocked = new GameObjectBinderWrapBool("active_locked", bind);
		m_onClickEnter = new LButtonBinderWrap<UnityAction>("on_click_enter", bind);
		m_activeProgress = new GameObjectBinderWrapBool("active_progress", bind);
		m_activeProgressIcon = new GameObjectBinderWrapBool("active_progress_icon", bind);
		m_activeProgressDesc = new GameObjectBinderWrapBool("active_progress_desc", bind);
		m_imgProgressIcon = new LImageBinderWrap<string>("img_progress_icon", bind);
		m_txtProgressDesc = new LTextMeshProUGUIBinderWrap<string>("txt_progress_desc", bind);
		m_txtProgressValue = new LTextMeshProUGUIBinderWrap<string>("txt_progress_value", bind);
		m_activeCountDown = new GameObjectBinderWrapBool("active_count_down", bind);
		m_txtLeftTime = new LTextMeshProUGUIBinderWrap<string>("txt_left_time", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_imgLockMask = new LImageBinderWrap<string>("img_lock_mask", bind);
		m_interactableBtn = new LButtonBinderWrapBool("interactable_btn", bind);
	}

	public override void Created()
	{
		moduleRewardUp = AddModule<ModuleRewardUp, GameObject>(this, m_tranRewardUp.gameObject);
		m_onClickEnter.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
	}

	public override void OnClose()
	{
		m_onClickEnter.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		_StopTimer();
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetEntranceRedDotName(config.id));
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		_RefreshAll();
	}

	public void SetData(int typeId, Action<Action<Action<bool>>> onClickEntrance, string entranceImg)
	{
		config = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(typeId);
		if (!(config == null))
		{
			onEnter = onClickEntrance;
			m_entranceImg = entranceImg;
			_RefreshAll();
			BindRed();
		}
	}

	protected void _RefreshAll()
	{
		if (!(config == null))
		{
			if (_RefreshShowAndLock())
			{
				SetExtraInfo();
			}
			_RefreshConfigContent();
			_RefreshExInfoPosition();
			_RefreshProgress();
			_RefreshEndTime();
			_RefreshDoubleDrop();
			if (m_unlock)
			{
				_RefreshNewRedDot();
			}
			else if ((bool)tranNewRedDot)
			{
				tranNewRedDot.gameObject.SetActive(value: false);
			}
		}
	}

	protected virtual void SetExtraInfo()
	{
	}

	private bool _RefreshShowAndLock()
	{
		bool flag = config.ifShow == 1;
		m_unlock = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(config.systemUnLockId);
		m_activeSelf.Value = flag;
		m_activeLocked.Value = !m_unlock;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_interactableBtn.Value = m_unlock || InputManager.IsEnableGamePad;
		}
		if (flag)
		{
			return m_unlock;
		}
		return false;
	}

	private void _RefreshConfigContent()
	{
		m_imgBanner.Value = m_entranceImg;
		m_imgLockMask.Value = m_entranceImg;
		m_txtName.Value = config.name?.value ?? string.Empty;
	}

	private void _RefreshExInfoPosition()
	{
		switch (extraInfoPos.anchor)
		{
		case DungeonEntrustEntranceExInfoAnchor.BottomLeft:
			m_tranExtraInfo.pivot = Vector2.zero;
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, extraInfoPos.offset.x, 1f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, extraInfoPos.offset.y, 1f);
			break;
		case DungeonEntrustEntranceExInfoAnchor.BottomRight:
			m_tranExtraInfo.pivot = new Vector2(1f, 0f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, extraInfoPos.offset.x, 1f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, extraInfoPos.offset.y, 1f);
			break;
		case DungeonEntrustEntranceExInfoAnchor.TopLeft:
			m_tranExtraInfo.pivot = new Vector2(0f, 1f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, extraInfoPos.offset.x, 1f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, extraInfoPos.offset.y, 1f);
			break;
		case DungeonEntrustEntranceExInfoAnchor.TopRight:
			m_tranExtraInfo.pivot = Vector2.one;
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, extraInfoPos.offset.x, 1f);
			m_tranExtraInfo.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, extraInfoPos.offset.y, 1f);
			break;
		}
	}

	private void _RefreshProgress()
	{
		bool flag = !string.IsNullOrEmpty(progressIcon);
		bool flag2 = !string.IsNullOrEmpty(progressDesc);
		bool flag3 = !string.IsNullOrEmpty(progressVal);
		if (!flag && !flag2 && !flag3)
		{
			m_activeProgress.Value = false;
			return;
		}
		m_activeProgress.Value = true;
		m_activeProgressIcon.Value = flag;
		m_activeProgressDesc.Value = flag2;
		if (flag)
		{
			m_imgProgressIcon.Value = progressIcon;
		}
		if (flag2)
		{
			m_txtProgressDesc.Value = progressDesc;
		}
		if (flag3)
		{
			m_txtProgressValue.Value = progressVal;
		}
	}

	private void _RefreshEndTime()
	{
		if (!CountDownValid())
		{
			m_activeCountDown.Value = false;
			OnTimerEnd();
			return;
		}
		_StopTimer();
		m_activeCountDown.Value = true;
		_RefreshLeftTime(0f);
		m_timerId = TimerMgr.instance.Repeat(_RefreshLeftTime, timeRefreshInterval);
	}

	protected virtual void _RefreshDoubleDrop()
	{
		if (moduleRewardUp != null)
		{
			moduleRewardUp.RefreshVisible();
		}
	}

	protected virtual void _RefreshNewRedDot()
	{
	}

	private void _RefreshLeftTime(float delta)
	{
		if (!CountDownValid())
		{
			_StopTimer();
			OnTimerEnd();
		}
		else
		{
			m_txtLeftTime.Value = GetCountDownText();
		}
	}

	protected virtual bool CountDownValid()
	{
		return endTime > 0.0;
	}

	protected virtual string GetCountDownText()
	{
		return TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
	}

	private void _StopTimer()
	{
		if (m_timerId > 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = -1;
		}
	}

	protected virtual void OnTimerEnd()
	{
	}

	protected virtual void BindRed()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetEntranceRedDotName(config.id), m_tranReddot.gameObject);
	}

	private void _OnClick()
	{
		if (m_unlock)
		{
			onEnter?.Invoke(Enter);
		}
		else
		{
			_OnClickLock();
		}
	}

	protected virtual void _OnClickLock()
	{
		if (!(config == null))
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(config.systemUnLockId, 3f);
		}
	}

	protected virtual void Enter(Action<bool> onOpened)
	{
		Enter();
		onOpened?.Invoke(obj: true);
	}

	protected virtual void Enter()
	{
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		m_interactableBtn.Value = m_unlock || InputManager.IsEnableGamePad;
	}
}

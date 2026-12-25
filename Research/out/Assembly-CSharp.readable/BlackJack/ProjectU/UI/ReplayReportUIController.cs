using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ReplayReportUIController : UIControllerBase
{
	public enum EState
	{
		None,
		Normal,
		Pause
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	private ButtonEx m_preTurnBtn;

	private ButtonEx m_preStepBtn;

	private ButtonEx m_playBtn;

	private ButtonEx m_nextStepBtn;

	private ButtonEx m_nextTurnBtn;

	private ButtonEx m_pauseBtn;

	private ButtonEx m_changeWatchPlayerButton;

	public Action actionOnPreTurnBtnClicked;

	public Action actionOnPreStepBtnClicked;

	public Action actionOnPlayBtnClicked;

	public Action actionOnStopBtnClicked;

	public Action actionOnNextStepBtnClicked;

	public Action actionOnNextTurnBtnClicked;

	public Action actionOnChangeWatchPlayerBtnClicked;

	private EState m_state;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (BattleCardGameHelper.IsCardGame())
		{
			m_preTurnBtn = transform.Find("ButtonsGroup/PreTurnButton").GetComponent<ButtonEx>();
			m_preStepBtn = transform.Find("ButtonsGroup/PreStepButton").GetComponent<ButtonEx>();
			m_playBtn = transform.Find("ButtonsGroup/ContinueButton").GetComponent<ButtonEx>();
			m_nextStepBtn = transform.Find("ButtonsGroup/NextStepButton").GetComponent<ButtonEx>();
			m_nextTurnBtn = transform.Find("ButtonsGroup/NextTurnButton").GetComponent<ButtonEx>();
			m_pauseBtn = transform.Find("PauseButton").GetComponent<ButtonEx>();
			m_pauseBtn.onClick.AddListener(OnPlayBtnClicked);
			m_changeWatchPlayerButton = transform.Find("ChangeRivalButton").GetComponent<ButtonEx>();
			m_changeWatchPlayerButton.onClick.AddListener(OnChangeWatchPlayerBtnClicked);
		}
		else
		{
			m_preTurnBtn = transform.Find("PreTurnButton").GetComponent<ButtonEx>();
			m_preStepBtn = transform.Find("PreStepButton").GetComponent<ButtonEx>();
			m_playBtn = transform.Find("PauseButton").GetComponent<ButtonEx>();
			m_nextStepBtn = transform.Find("NextStepButton").GetComponent<ButtonEx>();
			m_nextTurnBtn = transform.Find("NextTurnButton").GetComponent<ButtonEx>();
		}
		m_preTurnBtn.onClick.AddListener(OnPreTurnBtnClicked);
		m_preStepBtn.onClick.AddListener(OnPreStepBtnClicked);
		m_playBtn.onClick.AddListener(OnPlayBtnClicked);
		m_nextStepBtn.onClick.AddListener(OnNextStepBtnClicked);
		m_nextTurnBtn.onClick.AddListener(OnNextTurnBtnClicked);
	}

	public void SetState(EState p1)
	{
		string p2 = string.Empty;
		if (m_state == EState.None)
		{
			switch (p1)
			{
			case EState.Normal:
				p2 = "Normal";
				break;
			case EState.Pause:
				p2 = "Pause";
				break;
			}
		}
		else
		{
			switch (p1)
			{
			case EState.Normal:
				p2 = "PauseToNormal";
				break;
			case EState.Pause:
				p2 = "NormalToPause";
				break;
			}
		}
		m_state = p1;
		m_canClick = false;
		m_mainStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag) =>
		{
			m_canClick = true;
		});
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnPreTurnBtnClicked()
	{
		if (m_canClick && actionOnPreTurnBtnClicked != null)
		{
			actionOnPreTurnBtnClicked();
		}
	}

	private void OnPreStepBtnClicked()
	{
		if (m_canClick && actionOnPreStepBtnClicked != null)
		{
			actionOnPreStepBtnClicked();
		}
	}

	private void OnPlayBtnClicked()
	{
		if (!m_canClick)
		{
			return;
		}
		if (m_state == EState.Normal)
		{
			if (actionOnStopBtnClicked != null)
			{
				actionOnStopBtnClicked();
			}
		}
		else if (m_state == EState.Pause && actionOnPlayBtnClicked != null)
		{
			actionOnPlayBtnClicked();
		}
	}

	private void OnNextStepBtnClicked()
	{
		if (m_canClick && actionOnNextStepBtnClicked != null)
		{
			actionOnNextStepBtnClicked();
		}
	}

	private void OnNextTurnBtnClicked()
	{
		if (m_canClick && actionOnNextTurnBtnClicked != null)
		{
			actionOnNextTurnBtnClicked();
		}
	}

	private void OnChangeWatchPlayerBtnClicked()
	{
		if (m_canClick && actionOnChangeWatchPlayerBtnClicked != null)
		{
			actionOnChangeWatchPlayerBtnClicked();
		}
	}
}

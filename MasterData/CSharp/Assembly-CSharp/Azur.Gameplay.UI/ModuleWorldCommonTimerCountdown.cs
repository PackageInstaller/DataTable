using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleWorldCommonTimerCountdown : ModuleWorldCommonTimerBase
{
	protected const string M_TIME_TEXT_SECOND_ONE = "m_timeTextSecondOne";

	protected const string M_TIME_TEXT_SECOND_TEN = "m_timeTextSecondTen";

	protected const string M_TIME_TEXT_MINUTE_ONE = "m_timeTextMinuteOne";

	protected const string M_TIME_TEXT_MINUTE_TEN = "m_timeTextMinuteTen";

	protected const string M_TIME_TEXT_HOUR_ONE = "m_timeTextHourOne";

	protected const string M_TIME_TEXT_HOUR_TEN = "m_timeTextHourTen";

	protected const string TIMER_ANIMATOR = "timerAnimator";

	protected const string TIME01_LINE = "time01_line";

	protected ComboSingleTextController m_mTimeTextSecondOne;

	protected ComboSingleTextController m_mTimeTextSecondTen;

	protected ComboSingleTextController m_mTimeTextMinuteOne;

	protected ComboSingleTextController m_mTimeTextMinuteTen;

	protected ComboSingleTextController m_mTimeTextHourOne;

	protected ComboSingleTextController m_mTimeTextHourTen;

	protected Animator m_timerAnimator;

	protected RectTransform m_time01Line;

	private const float maxWidth = 462f;

	private LangString m_TipLangStr;

	private long m_TotalCountdownTime;

	private long m_WarnTime;

	private int m_MinuteNum;

	private int m_SecNum;

	private int m_MilliSecNum;

	private bool m_IsInHurry;

	public override EPlayTimerMode timerMode => EPlayTimerMode.CountDown;

	public long TotalCountdownTime => m_TotalCountdownTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTimeTextSecondOne = bind.GetComponent<ComboSingleTextController>("m_timeTextSecondOne");
		m_mTimeTextSecondTen = bind.GetComponent<ComboSingleTextController>("m_timeTextSecondTen");
		m_mTimeTextMinuteOne = bind.GetComponent<ComboSingleTextController>("m_timeTextMinuteOne");
		m_mTimeTextMinuteTen = bind.GetComponent<ComboSingleTextController>("m_timeTextMinuteTen");
		m_mTimeTextHourOne = bind.GetComponent<ComboSingleTextController>("m_timeTextHourOne");
		m_mTimeTextHourTen = bind.GetComponent<ComboSingleTextController>("m_timeTextHourTen");
		m_timerAnimator = bind.GetComponent<Animator>("timerAnimator");
		m_time01Line = bind.GetComponent<RectTransform>("time01_line");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_timerAnimator.SetBool("Show", value: true);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	protected override void InitDataFromOption()
	{
		ResetConfigData();
		ResetTimerData();
		if (options is WorldCommonTimerCountdownOptions worldCommonTimerCountdownOptions)
		{
			TDWords data = TDWordsTable.GetData(worldCommonTimerCountdownOptions.tipKey);
			if (data != null)
			{
				m_TipLangStr = data.words;
			}
			m_TotalCountdownTime = worldCommonTimerCountdownOptions.totalCountdownTime;
			m_WarnTime = worldCommonTimerCountdownOptions.warnTime;
		}
	}

	protected override void RefreshUIDisplay()
	{
		RefreshTipString();
		RefreshTimerNumber();
	}

	protected void RefreshTimerNumber()
	{
		m_mTimeTextHourTen?.SetNumber(m_MinuteNum / 10, needAnim: false);
		m_mTimeTextHourOne?.SetNumber(m_MinuteNum % 10, needAnim: false);
		m_mTimeTextMinuteTen?.SetNumber(m_SecNum / 10, needAnim: false);
		m_mTimeTextMinuteOne?.SetNumber(m_SecNum % 10, needAnim: false);
		m_mTimeTextSecondTen?.SetNumber(m_MilliSecNum / 10, needAnim: false);
		m_mTimeTextSecondOne?.SetNumber(m_MilliSecNum % 10, needAnim: false);
		if (m_time01Line != null)
		{
			float num = ((m_TotalCountdownTime > 0) ? Mathf.Clamp01((float)(m_TotalCountdownTime - m_CurTime) / (float)m_TotalCountdownTime) : 1f);
			Vector2 sizeDelta = m_time01Line.sizeDelta;
			sizeDelta.x = 462f * num;
			m_time01Line.sizeDelta = sizeDelta;
		}
		long num2 = m_TotalCountdownTime - m_CurTime;
		if (m_WarnTime > 0 && num2 < m_WarnTime && !m_IsInHurry)
		{
			m_IsInHurry = true;
			SetTimerAnim();
		}
	}

	private void SetTimerAnim()
	{
		if (!(m_timerAnimator == null) && m_timerAnimator.GetBool("HurryUp") != m_IsInHurry)
		{
			m_timerAnimator.SetBool("HurryUp", m_IsInHurry);
		}
	}

	private void RefreshTipString()
	{
	}

	protected override void SetCurTime(long curTime)
	{
		m_CurTime = curTime;
		if (m_CurTime > m_TotalCountdownTime)
		{
			m_CurTime = m_TotalCountdownTime;
		}
		long num = m_TotalCountdownTime - m_CurTime;
		m_MilliSecNum = (int)(num % 1000 / 10);
		int num2 = (int)(num / 1000);
		m_SecNum = num2 % 60;
		m_MinuteNum = num2 / 60;
	}

	protected override void ResetTimerData()
	{
		m_MinuteNum = 0;
		m_SecNum = 0;
		m_MilliSecNum = 0;
		m_IsInHurry = false;
		SetTimerAnim();
		base.ResetTimerData();
	}

	protected override void ResetConfigData()
	{
		m_TotalCountdownTime = 0L;
		m_TipLangStr = null;
		m_WarnTime = 0L;
	}

	public void PlayCloseAnim()
	{
		m_timerAnimator.SetBool("Show", value: false);
	}
}

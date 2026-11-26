using Azur.Gameplay.PlayTimer;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleWorldCommonTimer : ModuleWorldCommonTimerBase
{
	protected const string M_TIME_TEXT_SECOND_ONE = "m_timeTextSecondOne";

	protected const string M_TIME_TEXT_SECOND_TEN = "m_timeTextSecondTen";

	protected const string M_TIME_TEXT_MINUTE_ONE = "m_timeTextMinuteOne";

	protected const string M_TIME_TEXT_MINUTE_TEN = "m_timeTextMinuteTen";

	protected const string M_TIME_TEXT_HOUR_ONE = "m_timeTextHourOne";

	protected const string M_TIME_TEXT_HOUR_TEN = "m_timeTextHourTen";

	protected const string TIMER_ANIMATOR = "timerAnimator";

	protected ComboSingleTextController m_mTimeTextSecondOne;

	protected ComboSingleTextController m_mTimeTextSecondTen;

	protected ComboSingleTextController m_mTimeTextMinuteOne;

	protected ComboSingleTextController m_mTimeTextMinuteTen;

	protected ComboSingleTextController m_mTimeTextHourOne;

	protected ComboSingleTextController m_mTimeTextHourTen;

	protected RectTransform m_timerAnimator;

	private EPlayTimerMode m_TimerMode = EPlayTimerMode.Timer;

	private int m_HourNum;

	private int m_MinuteNum;

	private int m_SecNum;

	private long m_TotalCountdownTime;

	public override EPlayTimerMode timerMode => m_TimerMode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTimeTextSecondOne = bind.GetComponent<ComboSingleTextController>("m_timeTextSecondOne");
		m_mTimeTextSecondTen = bind.GetComponent<ComboSingleTextController>("m_timeTextSecondTen");
		m_mTimeTextMinuteOne = bind.GetComponent<ComboSingleTextController>("m_timeTextMinuteOne");
		m_mTimeTextMinuteTen = bind.GetComponent<ComboSingleTextController>("m_timeTextMinuteTen");
		m_mTimeTextHourOne = bind.GetComponent<ComboSingleTextController>("m_timeTextHourOne");
		m_mTimeTextHourTen = bind.GetComponent<ComboSingleTextController>("m_timeTextHourTen");
		m_timerAnimator = bind.GetComponent<RectTransform>("timerAnimator");
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is WorldCommonTimerUIOptions worldCommonTimerUIOptions && (worldCommonTimerUIOptions.timerMode == EPlayTimerMode.Timer || worldCommonTimerUIOptions.timerMode == EPlayTimerMode.Timer_CountDown))
		{
			m_TimerMode = worldCommonTimerUIOptions.timerMode;
		}
		base.SetOptions(newOptions);
	}

	protected override void InitDataFromOption()
	{
		ResetTimerData();
		ResetConfigData();
		if (options is WorldCommonTimerTimerCountDownOptions worldCommonTimerTimerCountDownOptions)
		{
			m_TotalCountdownTime = worldCommonTimerTimerCountDownOptions.totalCountdownTime;
		}
	}

	protected override void ResetConfigData()
	{
		m_TotalCountdownTime = 0L;
	}

	protected override void RefreshUIDisplay()
	{
		m_mTimeTextHourTen?.SetNumber(m_HourNum / 10, needAnim: false);
		m_mTimeTextHourOne?.SetNumber(m_HourNum % 10, needAnim: false);
		m_mTimeTextMinuteTen?.SetNumber(m_MinuteNum / 10, needAnim: false);
		m_mTimeTextMinuteOne?.SetNumber(m_MinuteNum % 10, needAnim: false);
		m_mTimeTextSecondTen?.SetNumber(m_SecNum / 10, needAnim: false);
		m_mTimeTextSecondOne?.SetNumber(m_SecNum % 10, needAnim: false);
	}

	protected override void SetCurTime(long curTime)
	{
		m_CurTime = curTime;
		if (m_TimerMode == EPlayTimerMode.Timer_CountDown)
		{
			if (m_CurTime > m_TotalCountdownTime)
			{
				m_CurTime = m_TotalCountdownTime;
			}
			long num = m_TotalCountdownTime - m_CurTime;
			m_SecNum = (int)(num % 1000 / 10);
			int num2 = (int)(num / 1000);
			m_MinuteNum = num2 % 60;
			m_HourNum = num2 / 60;
		}
		else
		{
			int num3 = (int)(m_CurTime / 1000);
			m_SecNum = num3 % 60;
			m_MinuteNum = num3 / 60 % 60;
			m_HourNum = num3 / 3600;
		}
	}

	protected override void ResetTimerData()
	{
		m_HourNum = 0;
		m_MinuteNum = 0;
		m_SecNum = 0;
		base.ResetTimerData();
	}
}

using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.UI;

public class ModuleWorldCommonTimerNormal : ModuleWorldCommonTimerBase
{
	private const string TXT_TIMER_NUMBER = "txt_timer_number";

	private LTextMeshProUGUI m_txtTimerNumber;

	private EPlayTimerMode m_TimerMode = EPlayTimerMode.Normal;

	private long m_TotalCountdownTime;

	private LangString m_CountdownText;

	private int m_LastDisplaySecond = -1;

	private int m_MinuteNum;

	private int m_SecNum;

	public override EPlayTimerMode timerMode => m_TimerMode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTimerNumber = bind.GetComponent<LTextMeshProUGUI>("txt_timer_number");
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is WorldCommonTimerNormalOptions worldCommonTimerNormalOptions)
		{
			m_TimerMode = worldCommonTimerNormalOptions.timerMode;
		}
		base.SetOptions(newOptions);
	}

	protected override void RefreshUIDisplay()
	{
		int num = m_MinuteNum * 60 + m_SecNum;
		if (m_LastDisplaySecond != num)
		{
			m_LastDisplaySecond = num;
			if (m_TimerMode == EPlayTimerMode.Normal_CountDown)
			{
				string arg = StringTool.Format("{0:D2}:{1:D2}", m_MinuteNum, m_SecNum);
				m_txtTimerNumber.SetTextFormat(m_CountdownText.value, arg);
			}
			else
			{
				m_txtTimerNumber.SetTextFormat("{0:D2}:{1:D2}", m_MinuteNum, m_SecNum);
			}
		}
	}

	protected override void SetCurTime(long curTime)
	{
		m_CurTime = curTime;
		int num = (int)(m_CurTime / 1000);
		if (m_TimerMode.IsCountDown())
		{
			num = (int)((Math.Max(0L, m_TotalCountdownTime - Math.Max(0L, m_CurTime)) + 999) / 1000);
		}
		m_SecNum = num % 60;
		m_MinuteNum = num / 60;
	}

	protected override void InitDataFromOption()
	{
		ResetConfigData();
		if (options is WorldCommonTimerNormalOptions worldCommonTimerNormalOptions)
		{
			m_TotalCountdownTime = worldCommonTimerNormalOptions.totalCountdownTime;
			if (worldCommonTimerNormalOptions.timerMode == EPlayTimerMode.Normal_CountDown)
			{
				m_CountdownText = TDWordsTable.GetData("ui_moduleBattleLimitTime").words;
			}
		}
		ResetTimerData();
	}

	protected override void ResetConfigData()
	{
		m_TotalCountdownTime = 0L;
		m_CountdownText = null;
	}

	protected override void ResetTimerData()
	{
		base.ResetTimerData();
		m_LastDisplaySecond = -1;
		SetCurTime(0L);
	}
}

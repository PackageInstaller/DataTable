using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.UI;

public class ModuleDungeonTimerCountdown : ModuleDungeonTimerBase
{
	private const string TXT_TIMER_TIP = "txt_timer_tip";

	private const string ACTIVE_TIMER_TIP = "active_timer_tip";

	private const string COLOR_TIMER_NUMBER = "color_timer_number";

	private const string ACTIVE_BG_RED = "active_bg_red";

	private LTextMeshProUGUIBinderWrap<string> m_txtTimerTip;

	private GameObjectBinderWrapBool m_activeTimerTip;

	private LTextMeshProUGUIBinderWrapColor m_colorTimerNumber;

	private GameObjectBinderWrapBool m_activeBgRed;

	private const string TXT_TIMER_NUMBER = "txt_timer_number";

	private LTextMeshProUGUI m_txtTimerNumber;

	private LangString m_TipLangStr;

	private long m_TotalCountdownTime;

	private long m_WarnTime;

	private int m_remainSecNum;

	private string m_WarnSfx;

	private int m_LastWarnSfxRemainSec;

	public override EPlayTimerMode timerMode => EPlayTimerMode.CountDown;

	public long TotalCountdownTime => m_TotalCountdownTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTimerNumber = bind.GetComponent<LTextMeshProUGUI>("txt_timer_number");
		m_txtTimerTip = new LTextMeshProUGUIBinderWrap<string>("txt_timer_tip", bind);
		m_activeTimerTip = new GameObjectBinderWrapBool("active_timer_tip", bind);
		m_colorTimerNumber = new LTextMeshProUGUIBinderWrapColor("color_timer_number", bind);
		m_activeBgRed = new GameObjectBinderWrapBool("active_bg_red", bind);
	}

	protected override void InitDataFromOption()
	{
		ResetData();
		if (options is DungeonTimerCountdownOption dungeonTimerCountdownOption)
		{
			m_TipLangStr = (string.IsNullOrEmpty(dungeonTimerCountdownOption.tipKey) ? null : TDWordsTable.GetData(dungeonTimerCountdownOption.tipKey).words);
			m_TotalCountdownTime = dungeonTimerCountdownOption.totalCountdownTime;
			m_WarnTime = dungeonTimerCountdownOption.warnTime;
			m_WarnSfx = dungeonTimerCountdownOption.warnSfx;
			SetCurTime(0L);
		}
	}

	protected override void RefreshUIDisplay()
	{
		RefreshTipString();
		RefreshTimerNumber();
	}

	protected override void RefreshTimerNumber()
	{
		bool flag = m_WarnTime > 0 && m_CurTime > m_TotalCountdownTime - m_WarnTime;
		m_activeBgRed.Value = flag;
		TryPlayWarnSfx(flag);
		m_txtTimerNumber.SetText(TimeUtility.SecondToString(m_remainSecNum));
	}

	private void TryPlayWarnSfx(bool isWarn)
	{
		if (!isWarn || string.IsNullOrEmpty(m_WarnSfx))
		{
			m_LastWarnSfxRemainSec = int.MinValue;
		}
		else if (m_remainSecNum != m_LastWarnSfxRemainSec)
		{
			m_LastWarnSfxRemainSec = m_remainSecNum;
			GameAudioManager.PlaySound(m_WarnSfx);
		}
	}

	private void RefreshTipString()
	{
		if (m_TipLangStr != null)
		{
			m_activeTimerTip.Value = true;
			m_txtTimerTip.Value = ZString.Format(m_TipLangStr.value, (float)m_TotalCountdownTime / 1000f);
		}
		else
		{
			m_activeTimerTip.Value = false;
		}
	}

	protected override void SetCurTime(long curTime)
	{
		m_CurTime = curTime;
		if (m_CurTime > m_TotalCountdownTime)
		{
			m_CurTime = m_TotalCountdownTime;
		}
		long num = m_TotalCountdownTime - m_CurTime;
		m_remainSecNum = (int)((num > 0) ? ((num + 999) / 1000) : 0);
	}

	protected override void ResetData()
	{
		m_TipLangStr = null;
		m_TotalCountdownTime = 0L;
		m_WarnTime = 0L;
		m_remainSecNum = 0;
		m_WarnSfx = null;
		m_LastWarnSfxRemainSec = int.MinValue;
		base.ResetData();
	}
}

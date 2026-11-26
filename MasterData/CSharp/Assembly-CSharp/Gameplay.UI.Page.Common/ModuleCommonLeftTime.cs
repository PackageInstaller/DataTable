using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Common;

public class ModuleCommonLeftTime : UIModule
{
	protected const string TXT_TIME = "txt_time";

	protected const string COLOR_CLOCK = "color_clock";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LImageBinderWrapColor m_colorClock;

	private TimerComponent m_timer;

	private string m_refreshLeftTimer = "RefreshTimer";

	private float m_endTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_colorClock = new LImageBinderWrapColor("color_clock", bind);
	}

	public override void Created()
	{
		RegistEvent();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	private void UnregistEvent()
	{
		m_timer.RemoveTimer(m_refreshLeftTimer);
	}

	public void SetLeftTime(float time, string colorHtml = null)
	{
		m_endTime = time;
		string value = TimeUtility.LeftCountdownShow(time, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_txtTime.Value = value;
		if (!string.IsNullOrEmpty(colorHtml))
		{
			ColorUtility.TryParseHtmlString(colorHtml, out var color);
			m_colorClock.Value = color;
		}
		else
		{
			m_colorClock.Value = Color.white;
		}
		m_timer.AddTimer(m_refreshLeftTimer, RefreshLeftTimerCB, 1f);
	}

	public void RefreshLeftTimerCB(float deltaTime)
	{
		string value = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_txtTime.Value = value;
	}
}

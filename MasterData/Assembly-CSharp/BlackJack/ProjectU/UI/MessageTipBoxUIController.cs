using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MessageTipBoxUIController : UIControllerBase
{
	private DateTime m_endTime = DateTime.MinValue;

	private float m_lastUpdateTime;

	public Action ActionOnClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./MainRoot/BGImages/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./MainRoot/BGImages/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./MainRoot/Detail1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentText;

	[AutoBind("./MainRoot/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.AddClickListener(OnCloseBtn);
	}

	public void ShowUI(string _1, string _1, DateTime _1)
	{
		m_titleText.SetTextSafely(_1);
		m_contentText.SetTextSafely(_1);
		m_endTime = _1;
		if (_1 != DateTime.MinValue)
		{
			m_timeText.SetTextSafely(GetTimeText(_1));
			m_timeText.SetActiveSafely(_1: true);
		}
		else
		{
			m_timeText.SetActiveSafely(_1: false);
		}
		m_mainState.SetToUIStateExtra("Open");
	}

	private void OnCloseBtn()
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && ActionOnClose != null)
			{
				ActionOnClose();
			}
		});
	}

	private void Update()
	{
		if (m_endTime != DateTime.MinValue && Time.time - m_lastUpdateTime >= 1f)
		{
			m_timeText.SetTextSafely(GetTimeText(m_endTime));
			m_lastUpdateTime = Time.time;
		}
	}

	private string GetTimeText(DateTime _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		TimeSpan timeSpan = _1 - currServerTime;
		return StringTableId.StringTableId_RemainTimeTip.GetString() + UIUtility.TimeSpanToString(timeSpan, true);
	}
}

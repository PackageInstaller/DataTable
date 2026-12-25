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

	public void ShowUI(string p1, string p2, DateTime p3)
	{
		m_titleText.SetTextSafely(p1);
		m_contentText.SetTextSafely(p2);
		m_endTime = p3;
		if (p3 != DateTime.MinValue)
		{
			m_timeText.SetTextSafely(GetTimeText(p3));
			m_timeText.SetActiveSafely(p2: true);
		}
		else
		{
			m_timeText.SetActiveSafely(p2: false);
		}
		m_mainState.SetToUIStateExtra("Open");
	}

	private void OnCloseBtn()
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (p1 && ActionOnClose != null)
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

	private string GetTimeText(DateTime p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		TimeSpan p2 = p1 - currServerTime;
		return StringTableId.StringTableId_RemainTimeTip.GetString() + UIUtility.TimeSpanToString(p2, p2: true);
	}
}

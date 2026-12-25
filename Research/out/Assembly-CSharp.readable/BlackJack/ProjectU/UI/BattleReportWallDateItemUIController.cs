using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallDateItemUIController : UIControllerBase
{
	private DateTime m_time;

	[AutoBind("./InactiveText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_inactiveText;

	[AutoBind("./ActiveText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ItemWidthUIController m_widthCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public event Action<DateTime> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(DateTime p1, bool p2)
	{
		m_time = p1;
		string text = p1.ToString(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), "MM", "dd"));
		m_inactiveText.text = text;
		m_activeText.text = text;
		m_widthCtrl.ExpendItem(p2);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Active" : "Inactive");
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_time);
		}
	}
}

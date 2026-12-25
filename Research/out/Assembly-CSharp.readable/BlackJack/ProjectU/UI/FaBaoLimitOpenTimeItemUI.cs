using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoLimitOpenTimeItemUI : UIControllerBase
{
	[AutoBind("./SmallTopicText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public void RefreshUI(FaBaoModeLimitOpenInfo p1)
	{
		m_titleText.text = p1.LimitModeConf.Name;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		TimeSpan timeSpan = p1.EndDate - currServerTime;
		string text = StringTableId.StringTableId_Time_Day.GetString();
		string text2 = StringTableId.StringTableId_Time_Hour.GetString();
		string text3 = StringTableId.StringTableId_Time_Minute.GetString();
		string text4 = StringTableId.StringTableId_Time_Second.GetString();
		m_timeText.text = $"{timeSpan.Days:00}{text}{timeSpan.Hours:00}{text2}{timeSpan.Minutes:00}{text3}{timeSpan.Seconds:00}{text4}";
	}
}

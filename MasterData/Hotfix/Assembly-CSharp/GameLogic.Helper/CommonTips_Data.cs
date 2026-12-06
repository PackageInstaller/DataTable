using System;

namespace GameLogic.Helper;

public class CommonTips_Data
{
	public string _text;

	public string _title;

	public Action _sure;

	public Action _cancel;

	public bool clickSpace = true;

	public string sureStr = "";

	public string cancelStr = "";

	public bool isShowTodayNotips;

	public bool isTodayNotTips;

	public Action<bool> _todayNotTipsAction;
}

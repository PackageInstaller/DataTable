using System;

namespace GameLogic.UI;

public class UI_TaskEveryDay : UIBase
{
	public enum PageType
	{
		Root = 0,
		SevenDay = 1,
		Active = 2,
		CheckIn = 3,
		MonthCard = 4,
		GrowthFund = 5,
		LimitedSign = 6,
		Business = 7,
		WeekCard = 8,
		DailyActive = 1001,
		SeasonActive = 1002,
		LimitedSignPage = 1101
	}

	public enum TabDisplayType
	{
		Default
	}

	protected override void callBack_Release_A(int in_index)
	{
		throw new NotImplementedException();
	}

	protected override void callBack_Release_B(int in_index)
	{
		throw new NotImplementedException();
	}

	protected override void setupDelegateCmd()
	{
		throw new NotImplementedException();
	}
}

using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class MainMenuModel : IDataModel
{
	private int _tick;

	public EMonth CurrentMonth { get; set; }

	public DayOfWeek CurrentWeek { get; set; }

	public int CurrentDay { get; set; }

	public EWeather CurrentWeather { get; set; }

	public string CurrentTime { get; set; }

	public void RefreshTimeData()
	{
		int nowSecond = Misc.GetNowSecond();
		if (nowSecond >= 60 || nowSecond < _tick)
		{
			CurrentMonth = (EMonth)Misc.GetNowMonth();
			CurrentWeek = Misc.GetNowWeek();
			CurrentDay = Misc.GetNowDay();
			CurrentTime = Misc.GetNowShortTime();
		}
		_tick = nowSecond;
	}

	public void Reset()
	{
		CurrentMonth = (EMonth)Misc.GetNowMonth();
		CurrentWeek = Misc.GetNowWeek();
		CurrentDay = Misc.GetNowDay();
		CurrentTime = Misc.GetNowShortTime();
		CurrentWeather = EWeather.Sun;
		_tick = Misc.GetNowSecond();
	}

	public void Dispose()
	{
	}
}

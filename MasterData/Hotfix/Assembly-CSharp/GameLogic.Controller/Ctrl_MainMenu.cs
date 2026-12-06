using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_MainMenu : UIController<MainMenuModel>
{
	private static readonly float TIME_UPDATE_INTERVAL = 0.5f;

	private float _interval;

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	private void Update()
	{
		if (Time.realtimeSinceStartup - _interval >= TIME_UPDATE_INTERVAL)
		{
			_interval = Time.realtimeSinceStartup;
			RecordData();
		}
	}

	public void RP_RefreshUIData()
	{
		FlushData_RefreshTime();
		FlushData_RefreshDate();
		FlushData_RefreshBattery();
		FlushData_RefreshWeather();
	}

	public void RP_Close()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_MainMenu });
	}

	private void FlushData_RefreshTime()
	{
		MainMenuModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetTime>()?.Invoke(bindModel.CurrentTime);
	}

	private void FlushData_RefreshDate()
	{
		MainMenuModel bindModel = GetBindModel();
		DayOfWeek currentWeek = bindModel.CurrentWeek;
		EMonth currentMonth = bindModel.CurrentMonth;
		int currentDay = bindModel.CurrentDay;
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetDate>()?.Invoke(currentWeek, currentMonth, currentDay);
	}

	private void FlushData_RefreshBattery()
	{
		float num = MonoSingleton<VGMain>.Get().battery;
		if (num < 0f)
		{
			num *= -1f;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetBattery>()?.Invoke(num);
	}

	private void FlushData_RefreshWeather()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetWeather>()?.Invoke(EWeather.Sun);
	}

	private void RecordData()
	{
		GetBindModel().RefreshTimeData();
		FlushData_RefreshDate();
		FlushData_RefreshTime();
	}
}

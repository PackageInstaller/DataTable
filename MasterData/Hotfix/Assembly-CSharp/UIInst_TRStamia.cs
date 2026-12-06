using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIInst_TRStamia : MonoBehaviour
{
	public UI2DSprite sprite_icon;

	public UILabel uiLabel_stamina;

	public UILabel uiLabel_staminaMax;

	public UILabel uiLabel_timeCount;

	private int _latestSecond;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateStaminaTime>(CallBack_RefreshStaminaTime);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(3);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_icon, data.Coin);
		}
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		CallBack_RefreshStamina(master.Stamina, master.MaxStaminia);
	}

	public void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateStaminaTime>(CallBack_RefreshStaminaTime);
	}

	private void CallBack_RefreshStamina(int stamina, int staminaMax)
	{
		uiLabel_stamina.text = Mathf.Min(999, stamina).ToString();
		uiLabel_staminaMax.text = "/ " + staminaMax;
	}

	private void CallBack_RefreshStaminaTime(long nextTimeStamp)
	{
		if (nextTimeStamp == 0L)
		{
			GLMisc.SetActive(uiLabel_timeCount, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiLabel_timeCount, in_enable: true);
		long timestamp = Misc.GetTimestamp();
		TimeSpan timeSpan = TimeSpan.FromSeconds(nextTimeStamp - timestamp);
		if (_latestSecond - timeSpan.Seconds < 0 || _latestSecond - timeSpan.Seconds >= 1)
		{
			uiLabel_timeCount.text = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
			_latestSecond = timeSpan.Seconds;
		}
	}

	public void CB_AddHealth()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeStamina });
	}

	public void CB_ShowMenu()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Menu_CN });
	}
}

using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIOverlay_Title : UIBase
{
	public UILabel uiLabel_title;

	public GameObject uiObj_detail;

	public GameObject uiObj_btnShare;

	private static readonly string SHARE_DAY_KEY = "ShareBtnDay_UI_GrowUp";

	private static readonly string SHARE_SORT = "2";

	public static bool GrowUpSessionActive = false;

	private string _page = string.Empty;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		RefreshShareBtnVisible();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Title_SetTitle>(CallBack_SetTitle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Title_SetTitleContent>(CallBack_SetTitleContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Title_RefreshShare>(CallBack_RefreshShare);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (GLMisc.GetActive(uiObj_btnShare))
		{
			float num = 1f + Mathf.Sin(Time.time * 3f) * 0.05f;
			uiObj_btnShare.transform.localScale = new Vector3(num, num, 1f);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Title_SetTitle>(CallBack_SetTitle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Title_SetTitleContent>(CallBack_SetTitleContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Title_RefreshShare>(CallBack_RefreshShare);
		_page = string.Empty;
	}

	public void CB_share()
	{
		string text = GLMisc.CaptureScreen(SHARE_SORT);
		Debug.LogError("share debug1: " + text);
		int value = DateTime.Now.Year * 1000 + DateTime.Now.DayOfYear;
		PlayerPrefs.SetInt(SHARE_DAY_KEY, value);
		PlayerPrefs.Save();
		GLMisc.SetActive(uiObj_btnShare, in_enable: false);
		if (!string.IsNullOrEmpty(text))
		{
			Debug.LogError("share debug2: " + text);
			MonoSingleton<ChannelSDKBridge>.Get()?.screenToShare(SHARE_SORT, text, isAutoScreenListener: false);
			string url = Proto_shareReward.GetUrl(SHARE_SORT);
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_shareReward proto, string errorOrText) =>
			{
			});
		}
	}

	private void CallBack_RefreshShare()
	{
		RefreshShareBtnVisible();
	}

	private void RefreshShareBtnVisible()
	{
		int num = DateTime.Now.Year * 1000 + DateTime.Now.DayOfYear;
		bool in_enable = PlayerPrefs.GetInt(SHARE_DAY_KEY, 0) != num && GrowUpSessionActive;
		GLMisc.SetActive(uiObj_btnShare, in_enable);
	}

	public void CB_CheckDetail()
	{
		CommonUI.ShowPageHelp(DataMisc.GetPageHelp(_page));
	}

	private void CallBack_SetTitle(string key, string pageName)
	{
		_page = pageName;
		List<GameData_Help> pageHelp = DataMisc.GetPageHelp(_page);
		GLMisc.SetActive(uiObj_detail, pageHelp != null);
		uiLabel_title.text = Localization.Get(key);
		RefreshShareBtnVisible();
	}

	private void CallBack_SetTitleContent(string context, string pageName)
	{
		_page = pageName;
		List<GameData_Help> pageHelp = DataMisc.GetPageHelp(_page);
		GLMisc.SetActive(uiObj_detail, pageHelp != null);
		uiLabel_title.text = context;
		RefreshShareBtnVisible();
	}
}

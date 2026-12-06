using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_DownloadTip : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_info;

	public UILabel uiLabel_prog;

	public UILabel uiLabel_speed;

	public UI2DSprite uiSprite_prog;

	public UILabel uiLabel_title;

	public GameObject uiObj_btnCancel;

	private Action _canelAction;

	private float _startTime;

	private long _current;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_DownloadTip_InitData>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownload>(CallBack_RefreshProg);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DownloadTip_InitData>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownload>(CallBack_RefreshProg);
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_canelAction?.Invoke();
	}

	private void CallBack_InitAction(string title, Action cancel)
	{
		GLMisc.SetActive(uiObj_btnCancel, in_enable: true);
		uiLabel_title.text = (string.IsNullOrEmpty(title) ? GLMisc.StringText("UI_Localize_Download") : title);
		uiLabel_info.text = Localization.Get("UI_Localize_Downloading");
		uiLabel_prog.text = "0.0%";
		uiLabel_speed.text = "--";
		_current = 0L;
		_startTime = Time.realtimeSinceStartup;
	}

	private void CallBack_RefreshProg(string bundleName, long processed, long total)
	{
		float num = (float)processed / (float)total;
		uiSprite_prog.fillAmount = num;
		uiLabel_prog.text = Mathf.Min(num * 100f, 100f).ToString("f1");
		float num2 = Time.realtimeSinceStartup - _startTime;
		long num3 = processed - _current;
		if (num2 > 0f)
		{
			uiLabel_speed.text = ((double)num3 / 1048576.0 / (double)num2).ToString("f1");
		}
		else
		{
			uiLabel_speed.text = "--";
		}
		_startTime = Time.realtimeSinceStartup;
		_current = processed;
	}
}

using System;
using System.Collections;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_FlashScreen : UIBase
{
	public static readonly string AGREE = "tempAgree";

	[Header("Agreement")]
	public UIWidget uiWidget_agree;

	public GameObject uiObj_tempconfirm;

	public GameObject uiObj_tempWeb;

	public GameObject uiObj_tempNo;

	public UIWidget uiWidget_tempAgreeContent;

	[Header("Company")]
	public UIWidget uiWidget_com;

	[Header("Warning")]
	public UIWidget uiWidget_warn;

	[Header("Loading")]
	public UIWidget uiWidget_loading;

	public Animation anim;

	private bool _showCom;

	private bool _showWarn;

	private bool _agree;

	private bool _checkAgreement;

	private bool _checkDownload;

	private Coroutine _process;

	private UniWebView _view;

	private Ctrl_FlashScreen _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_FlashScreen_CheckComplete>(CallBack_CheckComplete);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_FlashScreen>();
		uiWidget_agree.alpha = 0f;
		uiWidget_com.alpha = 0f;
		uiWidget_warn.alpha = 0f;
		uiWidget_loading.alpha = 0f;
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		_process = StartCoroutine("Process");
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_FlashScreen_CheckComplete>(CallBack_CheckComplete);
		if (_process != null)
		{
			StopCoroutine(_process);
		}
		if (anim != null)
		{
			anim.Stop();
		}
		if (_view != null)
		{
			UnityEngine.Object.Destroy(_view.gameObject);
		}
		_view = null;
	}

	public void CB_url1()
	{
		GLMisc.SetActive(uiObj_tempconfirm, in_enable: false);
		GLMisc.SetActive(uiObj_tempWeb, in_enable: true);
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().Env != null && !MonoSingleton<VGMain>.Get().Env.urlAgreement.IsNullOrEmpty())
		{
			OpenUrl(MonoSingleton<VGMain>.Get().Env.urlAgreement);
		}
		else
		{
			Debug.LogError("null url 1");
		}
	}

	public void CB_url2()
	{
		GLMisc.SetActive(uiObj_tempconfirm, in_enable: false);
		GLMisc.SetActive(uiObj_tempWeb, in_enable: true);
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().Env != null && !MonoSingleton<VGMain>.Get().Env.urlPrivacy.IsNullOrEmpty())
		{
			OpenUrl(MonoSingleton<VGMain>.Get().Env.urlPrivacy);
		}
		else
		{
			Debug.LogError("null url 2");
		}
	}

	public void CB_tempAgreeYes()
	{
		PlayerPrefs.SetInt(AGREE, 1);
		PlayerPrefs.Save();
		_agree = true;
	}

	public void CB_tempAgreeNo()
	{
		GLMisc.SetActive(uiObj_tempconfirm, in_enable: false);
		GLMisc.SetActive(uiObj_tempNo, in_enable: true);
	}

	public void CB_tempAgreeNo_Yes()
	{
		GLMisc.SetActive(uiObj_tempconfirm, in_enable: true);
		GLMisc.SetActive(uiObj_tempNo, in_enable: false);
	}

	public void CB_tempAgreeNo_No()
	{
		if (_process != null)
		{
			StopCoroutine(_process);
		}
		Application.Quit();
	}

	public void CB_tempAgreeCloseWeb()
	{
		if (_view != null)
		{
			UnityEngine.Object.Destroy(_view.gameObject);
		}
		GLMisc.SetActive(uiObj_tempconfirm, in_enable: true);
		GLMisc.SetActive(uiObj_tempWeb, in_enable: false);
	}

	private void CallBack_CheckComplete()
	{
		_checkDownload = true;
	}

	private IEnumerator Process()
	{
		WaitForSeconds waitTransition = new WaitForSeconds(1.6f);
		yield return new WaitForSeconds(0.6f);
		uiWidget_com.alpha = 1f;
		MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, null);
		yield return waitTransition;
		MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
		{
			_showCom = true;
		});
		yield return new WaitUntil(() => _showCom);
		uiWidget_com.alpha = 0f;
		uiWidget_warn.alpha = 1f;
		MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, null);
		yield return waitTransition;
		MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
		{
			_showWarn = true;
		});
		yield return new WaitUntil(() => _showWarn);
		SSReport.Init();
		SSReport.SetUserData_channel();
		SSReport.FlashScreen();
		uiWidget_warn.alpha = 0f;
		uiWidget_agree.alpha = 0f;
		uiWidget_loading.alpha = 1f;
		PlayLoading();
		MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, null);
		yield return waitTransition;
		_ctrl.RP_StartBoot();
		yield return new WaitUntil(() => _checkDownload);
		MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
		{
			_ctrl.RP_Continue();
		});
	}

	private void PlayLoading()
	{
		if (anim != null)
		{
			anim.Play();
		}
	}

	private void OpenUrl(string in_url)
	{
		if (!in_url.IsNullOrEmpty())
		{
			if (_view != null)
			{
				UnityEngine.Object.Destroy(_view.gameObject);
			}
			_view = new GameObject("tempAgreewWebview").AddComponent<UniWebView>();
			_view.BackgroundColor = new Color(1f, 1f, 1f, 0.2f);
			_view.SetOpenLinksInExternalBrowser(flag: true);
			_view.SetZoomEnabled(enabled: false);
			_view.SetHorizontalScrollBarEnabled(enabled: false);
			_view.SetLoadWithOverviewMode(flag: true);
			_view.SetUseWideViewPort(flag: true);
			_view.Frame = MonoSingleton<GUIRoot>.Get().GetPixelRect(uiWidget_tempAgreeContent);
			_view.Load(in_url);
			_view.Show();
		}
	}
}

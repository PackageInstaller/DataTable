using System;
using Framework.Helper;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_SignoutStep : UIBase
{
	private static readonly int _COOLDOWN = 15;

	[Header("步骤切页")]
	public UIWidget uiWidget_step1_2;

	public UIWidget uiWidget_step3;

	[Header("步骤1_2")]
	public UILabel uiLabel_title;

	[Header("协议1")]
	public UIWidget uiWidget_agree1;

	public GameObject uiObj_check1;

	public UILabel uiLabel_cdText1;

	public UILabel uiLabel_cd1;

	[Header("协议2")]
	public UIWidget uiWidget_agree2;

	public GameObject uiObj_check2;

	public UILabel uiLabel_cdText2;

	public UILabel uiLabel_cd2;

	[Header("Web")]
	public UIPanel uiPanel_web;

	public UIWidget uiWidget_webContent;

	[Header("步骤3")]
	public UILabel uiLabel_id;

	public UILabel uiLabel_name;

	public UILabel uiLabel_level;

	private UniWebView _view;

	private int _step = 1;

	private bool _check1;

	private bool _check2;

	private bool _cooldown;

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
		_step = 1;
		_check1 = false;
		_check2 = false;
		_cooldown = false;
		uiLabel_id.text = Singleton<PlayerManager>.Get().Master.Code;
		uiLabel_name.text = Singleton<PlayerManager>.Get().Master.Name;
		uiLabel_level.text = Singleton<PlayerManager>.Get().Master.Level.ToString();
		GLMisc.SetActive(uiPanel_web.gameObject, in_enable: false);
		RefreshStep();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		ProcessStep1();
	}

	public override void Term()
	{
		base.Term();
		if (_view != null)
		{
			UnityEngine.Object.Destroy(_view.gameObject);
		}
		_view = null;
	}

	public void CB_Agree1()
	{
		if (_cooldown)
		{
			_check1 = !_check1;
			GLMisc.SetActive(uiObj_check1, _check1);
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Account_Tips1"));
		}
	}

	public void CB_Agree2()
	{
		if (_cooldown)
		{
			_check2 = !_check2;
			GLMisc.SetActive(uiObj_check2, _check2);
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Account_Tips2"));
		}
	}

	public void CB_Next()
	{
		if (_step == 1)
		{
			if (_check1 && _cooldown)
			{
				ProcessStep2();
				RefreshStep();
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Account_Tips1"));
			}
		}
		else if (_step == 2)
		{
			if (_check2 && _cooldown)
			{
				ProcessStep3();
				RefreshStep();
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Account_Tips2"));
			}
		}
	}

	public void CB_Confirm()
	{
		string url = Proto_deleteAccount_vr.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_deleteAccount_vr proto, string errorOrText) =>
		{
			if (proto.RESULT == 1)
			{
				CommonUI.ShowConfirmTips(Localization.Get("UI_Account_SignoutSuccess"), Localization.Get("UI_Account_SignoutSuccessTitle"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
					SessionVarify.Reset();
				}, clickSpace: false, Localization.Get("UI_Account_ConfirmAndQuit"));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void CB_OpenWeb()
	{
		GLMisc.SetActive(uiPanel_web.gameObject, in_enable: true);
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().Env != null && !MonoSingleton<VGMain>.Get().Env.urlDeactivate.IsNullOrEmpty())
		{
			string urlDeactivate = MonoSingleton<VGMain>.Get().Env.urlDeactivate;
			if (VGMain.SCI != null && !VGMain.SCI.urlDeactivate.IsNullOrEmpty())
			{
				urlDeactivate = VGMain.SCI.urlDeactivate;
			}
			OpenUrl(urlDeactivate);
		}
	}

	public void CB_CloseWeb()
	{
		if (_view != null)
		{
			UnityEngine.Object.Destroy(_view.gameObject);
		}
		GLMisc.SetActive(uiPanel_web.gameObject, in_enable: false);
	}

	private void RefreshStep()
	{
		if (_step == 1)
		{
			uiWidget_step1_2.alpha = 1f;
			uiWidget_step3.alpha = 0f;
			uiWidget_agree1.alpha = 1f;
			uiWidget_agree2.alpha = 0f;
			uiLabel_title.text = Localization.Get("UI_Account_Title1");
			GLMisc.SetActive(uiObj_check1, _check1);
			if (_cooldown)
			{
				uiLabel_cdText1.alpha = 0f;
				uiLabel_cd1.alpha = 0f;
			}
			else
			{
				uiLabel_cdText1.alpha = 1f;
				uiLabel_cd1.alpha = 1f;
			}
		}
		else if (_step == 2)
		{
			uiWidget_step1_2.alpha = 1f;
			uiWidget_step3.alpha = 0f;
			uiWidget_agree1.alpha = 0f;
			uiWidget_agree2.alpha = 1f;
			uiLabel_title.text = Localization.Get("UI_Account_Title2");
			GLMisc.SetActive(uiObj_check2, _check2);
			if (_cooldown)
			{
				uiLabel_cdText2.alpha = 0f;
				uiLabel_cd2.alpha = 0f;
			}
			else
			{
				uiLabel_cdText2.alpha = 1f;
				uiLabel_cd2.alpha = 1f;
			}
		}
		else
		{
			uiWidget_step1_2.alpha = 0f;
			uiWidget_step3.alpha = 1f;
		}
	}

	private void ProcessStep1()
	{
		_step = 1;
		StartCoolDown();
	}

	private void ProcessStep2()
	{
		_step = 2;
		StartCoolDown();
	}

	private void ProcessStep3()
	{
		_step = 3;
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
			_view.Frame = MonoSingleton<GUIRoot>.Get().GetPixelRect(uiWidget_webContent);
			_view.Load(in_url);
			_view.Show();
		}
	}

	private void StartCoolDown()
	{
		_cooldown = false;
		UILabel uILabel = uiLabel_cd1;
		int cOOLDOWN = _COOLDOWN;
		uILabel.text = cOOLDOWN + "s";
		ClearDelayFunc();
		float ori = 0f;
		DelayInvokeOnce(_COOLDOWN, (float pass, float delta) =>
		{
			pass = Mathf.Floor(pass);
			if (pass > ori)
			{
				ori = pass;
				if (_step == 1)
				{
					uiLabel_cd1.text = _COOLDOWN - (int)ori + "s";
				}
				else if (_step == 2)
				{
					uiLabel_cd2.text = _COOLDOWN - (int)ori + "s";
				}
			}
		}, () =>
		{
			_cooldown = true;
			if (_step == 1)
			{
				if (uiLabel_cdText1 != null)
				{
					uiLabel_cdText1.alpha = 0f;
				}
				if (uiLabel_cd1 != null)
				{
					uiLabel_cd1.alpha = 0f;
				}
			}
			else if (_step == 2)
			{
				if (uiLabel_cdText2 != null)
				{
					uiLabel_cdText2.alpha = 0f;
				}
				if (uiLabel_cd2 != null)
				{
					uiLabel_cd2.alpha = 0f;
				}
			}
		});
	}
}

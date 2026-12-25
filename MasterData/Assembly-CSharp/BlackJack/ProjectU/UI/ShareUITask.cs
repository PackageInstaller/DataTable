using System;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;

namespace BlackJack.ProjectU.UI;

public sealed class ShareUITask(string p1) : UITask(p1)
{
	public const int UnValidType = -1;

	public const int TenCardType = 0;

	public const int LifeType = 1;

	public const int OneCardType = 2;

	public const int DestinyType = 3;

	private int ShareRes;

	public Action OnCaptureFrameStart;

	public Action OnCaptureFrameEnd;

	public Action OnEnterShare;

	public Action OnBeforeShare;

	public Action<int> OnCloseShare;

	private List<ConfigDataCharacterInfo> HeroList;

	private ConfigDataCharacterInfo HeroCfg;

	public ShareChooseUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ShareChooseUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SharePrefab_ABS/ShareChooseUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ShareChooseUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ShareChooseUICtrl"),
			m_ctrlName = "ShareChooseUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ShareUITask StartTask(Action p1, Action p2, Action p3, Action p4, Action<int> p5, List<ConfigDataCharacterInfo> p6 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShareUITask).Name);
		uIIntentCustom.SetParam("ActionStart", p1);
		uIIntentCustom.SetParam("ActionEnd", p2);
		uIIntentCustom.SetParam("ActionEnterShare", p3);
		uIIntentCustom.SetParam("ActionBeforeShare", p4);
		uIIntentCustom.SetParam("ActionCloseShare", p5);
		uIIntentCustom.SetParam("CardHeros", p6);
		if (p6 != null)
		{
			uIIntentCustom.SetParam("ShareType", 0);
		}
		else
		{
			uIIntentCustom.SetParam("ShareType", -1);
		}
		return UIManager.Instance.StartUITask(uIIntentCustom) as ShareUITask;
	}

	public static ShareUITask StartSingleCardTask(Action p1, Action p2, Action p3, Action p4, Action<int> p5, ConfigDataCharacterInfo p6)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShareUITask).Name);
		uIIntentCustom.SetParam("ActionStart", p1);
		uIIntentCustom.SetParam("ActionEnd", p2);
		uIIntentCustom.SetParam("ActionEnterShare", p3);
		uIIntentCustom.SetParam("ActionBeforeShare", p4);
		uIIntentCustom.SetParam("ActionCloseShare", p5);
		uIIntentCustom.SetParam("CardHero", p6);
		if (p6 != null)
		{
			uIIntentCustom.SetParam("ShareType", 2);
		}
		else
		{
			uIIntentCustom.SetParam("ShareType", -1);
		}
		return UIManager.Instance.StartUITask(uIIntentCustom) as ShareUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (PDSDK.Instance != null)
		{
			PDSDK.Instance.EventOnDoShareCallBack -= OnShareRes;
			PDSDK.Instance.EventOnDoShareCancel -= OnShareCancel;
			PDSDK.Instance.EventOnSaveImageRet -= OnSaveImageRet;
		}
		DeleteShareFile();
	}

	protected override void OnPause()
	{
		base.OnPause();
		DeleteShareFile();
	}

	private void DeleteShareFile()
	{
		string shareImagePath = SDKHelper.ShareImagePath;
		if (File.Exists(shareImagePath))
		{
			File.Delete(shareImagePath);
		}
		string shareThumbImagePath = SDKHelper.ShareThumbImagePath;
		if (File.Exists(shareThumbImagePath))
		{
			File.Delete(shareThumbImagePath);
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ShareChooseUICtrl;
		}
		m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
		m_mainCtrl.SetButtonClickListener("m_btnShareWb", (UIControllerBase p1) =>
		{
			OnShare(SDKHelper.SharePlatform.WeiBo);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareWC", (UIControllerBase p1) =>
		{
			OnShare(SDKHelper.SharePlatform.WeChat);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareFriend", (UIControllerBase p1) =>
		{
			OnShare(SDKHelper.SharePlatform.WeChatFriend);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareQQ", (UIControllerBase p1) =>
		{
			OnShare(SDKHelper.SharePlatform.QQ);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareQQSpace", (UIControllerBase p1) =>
		{
			OnShare(SDKHelper.SharePlatform.QQFriend);
		});
		m_mainCtrl.onShareEnd = OnShareEnd;
		PDSDK.Instance.EventOnDoShareCallBack += OnShareRes;
		PDSDK.Instance.EventOnDoShareCancel += OnShareCancel;
		PDSDK.Instance.EventOnSaveImageRet += OnSaveImageRet;
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom) || (!m_currPipeLineCtx.m_isTaskResume && !m_currPipeLineCtx.m_isInitPipeLine))
		{
			return;
		}
		ShareRes = 2;
		if (OnEnterShare != null)
		{
			OnEnterShare();
		}
		int sharetype = -1;
		if (uIIntentCustom.TryGetParam("ShareType", out var p))
		{
			sharetype = (int)p;
		}
		m_mainCtrl.m_bAutoSaveMode = true;
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), (UIProcess uIProcess, bool flag) =>
		{
			if (sharetype == 0)
			{
				m_mainCtrl.Show(OnCaptureFrameStart, OnCaptureFrameEnd, HeroList);
			}
			else if (sharetype == 2)
			{
				m_mainCtrl.Show(OnCaptureFrameStart, OnCaptureFrameEnd, HeroCfg);
			}
			else
			{
				m_mainCtrl.Show(OnCaptureFrameStart, OnCaptureFrameEnd);
			}
		});
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcessSafe(m_mainCtrl.CreateHideUIProcess(), (UIProcess uIProcess, bool flag) =>
		{
			if (OnCloseShare != null)
			{
				OnCloseShare(ShareRes);
			}
			Stop();
		});
	}

	private void OnShare(SDKHelper.SharePlatform p1)
	{
		if (OnBeforeShare != null)
		{
			OnBeforeShare();
		}
		Singleton<SDKProxy>.Instance.Share((int)p1, 0, 0, 0uL);
	}

	private void OnShareRes(bool p1)
	{
		if (p1)
		{
			ShareRes = 0;
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ShareSucceed);
		}
		else
		{
			ShareRes = 1;
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ShareFailed);
		}
	}

	private void OnShareCancel()
	{
		ShareRes = 2;
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ShareCancel);
	}

	private void OnSaveImageRet(bool p1)
	{
		if (!p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveFailed);
		}
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.TryGetParam("ActionStart", out var p2);
			OnCaptureFrameStart = (Action)p2;
			uIIntentCustom.TryGetParam("ActionEnd", out p2);
			OnCaptureFrameEnd = (Action)p2;
			uIIntentCustom.TryGetParam("ActionEnterShare", out p2);
			OnEnterShare = (Action)p2;
			uIIntentCustom.TryGetParam("ActionBeforeShare", out p2);
			OnBeforeShare = (Action)p2;
			uIIntentCustom.TryGetParam("ActionCloseShare", out p2);
			OnCloseShare = (Action<int>)p2;
			uIIntentCustom.TryGetParam("CardHeros", out p2);
			HeroList = (List<ConfigDataCharacterInfo>)p2;
			uIIntentCustom.TryGetParam("CardHero", out p2);
			HeroCfg = (ConfigDataCharacterInfo)p2;
		}
	}

	public void OnShareEnd()
	{
		if (m_mainCtrl.m_bAutoSaveMode)
		{
			m_mainCtrl.OnSave();
		}
	}
}

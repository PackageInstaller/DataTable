using System;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;

namespace BlackJack.ProjectU.UI;

public sealed class ShareUITask(string _1) : UITask(_1)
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

	public static ShareUITask StartTask(Action _1, Action _1, Action _1, Action _1, Action<int> _1, List<ConfigDataCharacterInfo> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShareUITask).Name);
		uIIntentCustom.SetParam("ActionStart", _1);
		uIIntentCustom.SetParam("ActionEnd", _1);
		uIIntentCustom.SetParam("ActionEnterShare", _1);
		uIIntentCustom.SetParam("ActionBeforeShare", _1);
		uIIntentCustom.SetParam("ActionCloseShare", _1);
		uIIntentCustom.SetParam("CardHeros", _1);
		if (_1 != null)
		{
			uIIntentCustom.SetParam("ShareType", 0);
		}
		else
		{
			uIIntentCustom.SetParam("ShareType", -1);
		}
		return UIManager.Instance.StartUITask(uIIntentCustom) as ShareUITask;
	}

	public static ShareUITask StartSingleCardTask(Action _1, Action _1, Action _1, Action _1, Action<int> _1, ConfigDataCharacterInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShareUITask).Name);
		uIIntentCustom.SetParam("ActionStart", _1);
		uIIntentCustom.SetParam("ActionEnd", _1);
		uIIntentCustom.SetParam("ActionEnterShare", _1);
		uIIntentCustom.SetParam("ActionBeforeShare", _1);
		uIIntentCustom.SetParam("ActionCloseShare", _1);
		uIIntentCustom.SetParam("CardHero", _1);
		if (_1 != null)
		{
			uIIntentCustom.SetParam("ShareType", 2);
		}
		else
		{
			uIIntentCustom.SetParam("ShareType", -1);
		}
		return UIManager.Instance.StartUITask(uIIntentCustom) as ShareUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		m_mainCtrl.SetButtonClickListener("m_btnShareWb", delegate
		{
			OnShare(SDKHelper.SharePlatform.WeiBo);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareWC", delegate
		{
			OnShare(SDKHelper.SharePlatform.WeChat);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareFriend", delegate
		{
			OnShare(SDKHelper.SharePlatform.WeChatFriend);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareQQ", delegate
		{
			OnShare(SDKHelper.SharePlatform.QQ);
		});
		m_mainCtrl.SetButtonClickListener("m_btnShareQQSpace", delegate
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
		if (uIIntentCustom.TryGetParam("ShareType", out var ))
		{
			sharetype = (int);
		}
		m_mainCtrl.m_bAutoSaveMode = false;
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), delegate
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

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	private void OnClose(UIControllerBase _1)
	{
		PlayUIProcessSafe(m_mainCtrl.CreateHideUIProcess(), delegate
		{
			if (OnCloseShare != null)
			{
				OnCloseShare(ShareRes);
			}
			Stop();
		});
	}

	private void OnShare(SDKHelper.SharePlatform _1)
	{
		if (OnBeforeShare != null)
		{
			OnBeforeShare();
		}
		Singleton<SDKProxy>.Instance.Share((int)_1, 0, 0, 0uL);
	}

	private void OnShareRes(bool _1)
	{
		if (_1)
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

	private void OnSaveImageRet(bool _1)
	{
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSucceed);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveFailed);
		}
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.TryGetParam("ActionStart", out var _2);
			OnCaptureFrameStart = (Action)_2;
			uIIntentCustom.TryGetParam("ActionEnd", out _2);
			OnCaptureFrameEnd = (Action)_2;
			uIIntentCustom.TryGetParam("ActionEnterShare", out _2);
			OnEnterShare = (Action)_2;
			uIIntentCustom.TryGetParam("ActionBeforeShare", out _2);
			OnBeforeShare = (Action)_2;
			uIIntentCustom.TryGetParam("ActionCloseShare", out _2);
			OnCloseShare = (Action<int>)_2;
			uIIntentCustom.TryGetParam("CardHeros", out _2);
			HeroList = (List<ConfigDataCharacterInfo>)_2;
			uIIntentCustom.TryGetParam("CardHero", out _2);
			HeroCfg = (ConfigDataCharacterInfo)_2;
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

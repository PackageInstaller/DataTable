using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Login;
using Lens.Gameplay.PreDownload;
using MJUnionSDK;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleDownload : UIModule
{
	private const string ACTIVE_DOWNLOAD = "active_download";

	private const string ACTIVE_FINISH_DOWNLOAD = "active_finishDownload";

	private const string ACTIVE_DOWNLOAD_RED = "active_downloadRed";

	private const string TXT_DOWNLOAD = "txt_download";

	private const string BTN_CLICK = "btn_click";

	private GameObjectBinderWrapBool m_activeDownload;

	private GameObjectBinderWrapBool m_activeFinishDownload;

	private GameObjectBinderWrapBool m_activeDownloadRed;

	private LTextMeshProUGUIBinderWrap<string> m_txtDownload;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private bool isDownloadEnd;

	private bool isPreDownload;

	private bool isShowPreDownloadRed;

	private bool isOnCreated;

	private Action<MJSDKData> m_loginOutHandle;

	private Action<MJSDKData> m_loginEndHandle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeDownload = new GameObjectBinderWrapBool("active_download", bind);
		m_activeFinishDownload = new GameObjectBinderWrapBool("active_finishDownload", bind);
		m_activeDownloadRed = new GameObjectBinderWrapBool("active_downloadRed", bind);
		m_txtDownload = new LTextMeshProUGUIBinderWrap<string>("txt_download", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
		if (m_loginOutHandle == null)
		{
			m_loginOutHandle = (MJSDKData _) =>
			{
				OnLogin();
			};
		}
		if (m_loginEndHandle == null)
		{
			m_loginEndHandle = (MJSDKData _) =>
			{
				OnLogin();
			};
		}
		MJSDKManager.AddListener(EMJSDKType.Logout, m_loginOutHandle);
		MJSDKManager.AddListener(EMJSDKType.Login, m_loginEndHandle);
		LCommonAlert.OnOpened -= OnSharedCommonAlertOpen;
		LCommonAlert.OnOpened += OnSharedCommonAlertOpen;
		LCommonAlert.OnClosed -= OnSharedCommonAlertClose;
		LCommonAlert.OnClosed += OnSharedCommonAlertClose;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		isOnCreated = false;
		ShowDownloadInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (isOnCreated)
		{
			ShowDownloadInfo();
		}
		isOnCreated = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnBtnClick;
		MJSDKManager.RemoveListener(EMJSDKType.Logout, m_loginOutHandle);
		MJSDKManager.RemoveListener(EMJSDKType.Login, m_loginEndHandle);
		LCommonAlert.OnOpened -= OnSharedCommonAlertOpen;
		LCommonAlert.OnClosed -= OnSharedCommonAlertClose;
	}

	private void OnLogin()
	{
		if (isOnCreated)
		{
			ShowDownloadInfo();
		}
	}

	private void ShowDownloadInfo()
	{
		if (AppConfigManager.IsPcPlatform || !MJSDKManager.isLogin)
		{
			gameObject.ActiveTrans(isActive: false);
			return;
		}
		gameObject.ActiveTrans(isActive: true);
		if (InfoManager.IsDownloadIntegrity)
		{
			isDownloadEnd = true;
			bool hasPreDownloadRed = Singleton<PreDownloadManager>.Instance.GetHasPreDownloadRed();
			bool hasPreDownload = Singleton<PreDownloadManager>.Instance.GetHasPreDownload();
			bool flag = Singleton<PreDownloadManager>.Instance.IsPreDownloadCompleted();
			isShowPreDownloadRed = hasPreDownloadRed & hasPreDownload;
			isPreDownload = hasPreDownload && !flag;
			m_activeDownloadRed.Value = isShowPreDownloadRed;
			if (hasPreDownload)
			{
				if (flag)
				{
					OnSetDownload(isShowFinish: true, TDWordsTable.Get("predownload_ui_1002"));
				}
				else
				{
					OnSetDownload(isShowFinish: false, TDWordsTable.Get("predownload_ui_1001"));
				}
			}
			else
			{
				gameObject.ActiveTrans(isActive: false);
			}
		}
		else
		{
			OnSetDownload(isShowFinish: false, TDWordsTable.Get("allresdownload_ui_1001"));
		}
	}

	private void PreDownloadEnd()
	{
		bool hasPreDownload = Singleton<PreDownloadManager>.Instance.GetHasPreDownload();
		bool flag = Singleton<PreDownloadManager>.Instance.IsPreDownloadCompleted();
		isPreDownload = hasPreDownload && !flag;
		if (flag)
		{
			OnSetDownload(isShowFinish: true, TDWordsTable.Get("predownload_ui_1002"));
		}
		else
		{
			OnSetDownload(isShowFinish: false, TDWordsTable.Get("predownload_ui_1001"));
		}
	}

	private void OnSetDownload(bool isShowFinish, string txtDownload)
	{
		m_activeFinishDownload.Value = isShowFinish;
		m_activeDownload.Value = !isShowFinish;
		m_txtDownload.Value = txtDownload;
	}

	private void OnBtnClick()
	{
		if (!isDownloadEnd)
		{
			Singleton<ResCheckManager>.Instance.SetOpenUiName("ModuleDownload");
			GameUpdatePatchManager.Instance.OnOpenPackageDownload();
		}
		else if (isPreDownload)
		{
			Singleton<ResCheckManager>.Instance.SetOpenUiName("ModuleDownload");
			Singleton<PreDownloadManager>.Instance.SetPreDownloadEndAction(PreDownloadEnd);
			Singleton<PreDownloadManager>.Instance.StartPreDownload();
			if (isShowPreDownloadRed)
			{
				Singleton<PreDownloadManager>.Instance.OnClearPreDownloadRed();
				m_activeDownloadRed.Value = false;
				isShowPreDownloadRed = false;
			}
		}
	}

	private void OnSharedCommonAlertOpen()
	{
		if (bShow)
		{
			string parentPageName = GetParentPageName();
			if (!string.IsNullOrEmpty(parentPageName) && UIPageAreaStateMachine.instance.IsCurrentArea(parentPageName, "Default"))
			{
				UIPageAreaStateMachine.instance.Pop();
			}
		}
	}

	private void OnSharedCommonAlertClose()
	{
		if (bShow)
		{
			string parentPageName = GetParentPageName();
			if (!string.IsNullOrEmpty(parentPageName) && UIPageAreaStateMachine.instance.CurrentState == null)
			{
				UIPageAreaStateMachine.instance.PushArea(parentPageName, "Default");
			}
		}
	}
}

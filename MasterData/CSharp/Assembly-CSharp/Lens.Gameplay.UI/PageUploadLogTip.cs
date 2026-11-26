using System.Collections;
using Azur.Gameplay;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageUploadLogTip")]
public class PageUploadLogTip : Page, IEscSystem, IUISystem
{
	protected const string TXT_CONTENT = "txt_content";

	protected const string GO_SUB_CONTENT = "go_subContent";

	protected const string TXT_SUB_CONTENT = "txt_subContent";

	protected const string IMG_PROGRESS_FILL_AMOUNT = "imgProgress_fillAmount";

	protected const string TXT_CUSTOMER_SERVICE = "txt_customerService";

	protected const string TXT_UPLOAD = "txt_upload";

	protected const string BTN_UPLOAD = "btn_upload";

	protected const string BTN_CUSTOMER_SERVICE = "btn_customerService";

	protected const string INTERACTABLE_CONFIRM = "interactable_confirm";

	protected const string GO_CUSTOMER_SERVICE = "go_customerService";

	protected const string GO_CONFIRM = "go_confirm";

	protected const string BTN_CLOSE = "btn_close";

	protected const string BTN_CLOSE_ACTION = "btn_closeAction";

	protected const string UPLOAD_PERMISSION_INIT = "uploadPermissionInit";

	protected const string TXT_TITLE = "txt_title";

	protected const string GO_CONTENT = "go_content";

	protected const string GO_UPLOAD_PROMPT = "go_uploadPrompt";

	protected const string GO_UPLOADING = "go_uploading";

	protected const string GO_SUCCESS = "go_success";

	protected const string TXT_UPLOADING = "txt_uploading";

	protected const string TXT_UPLOAD_SUCCESS = "txt_uploadSuccess";

	protected const string UPLOAD_SLIDER = "uploadSlider";

	protected const string GO_UPLOAD_DISABLE = "go_uploadDisable";

	protected const string GO_UPLOAD = "go_upload";

	protected const string GO_ICON_CONFIRM1 = "go_iconConfirm1";

	protected const string GO_ICON_CONFIRM2 = "go_iconConfirm2";

	protected const string GO_ICON_GO1 = "go_iconGo1";

	protected const string GO_ICON_GO2 = "go_iconGo2";

	protected const string UPLOAD_PERMISSION_TOGGLE = "uploadPermissionToggle";

	protected const string GO_TEXT2 = "goText2";

	protected const string BG_CLICK = "bgClick";

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected GameObjectBinderWrapBool m_goSubContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubContent;

	protected LImageBinderWrapFloat m_imgProgressFillAmount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCustomerService;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUpload;

	protected LButtonBinderWrap<UnityAction> m_btnUpload;

	protected LButtonBinderWrap<UnityAction> m_btnCustomerService;

	protected LButtonBinderWrapBool m_interactableConfirm;

	protected GameObjectBinderWrapBool m_goCustomerService;

	protected GameObjectBinderWrapBool m_goConfirm;

	protected GameObjectBinderWrapBool m_btnClose;

	protected LButtonBinderWrap<UnityAction> m_btnCloseAction;

	protected LToggleBinderWrapBool m_uploadPermissionInit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_goContent;

	protected GameObjectBinderWrapBool m_goUploadPrompt;

	protected GameObjectBinderWrapBool m_goUploading;

	protected GameObjectBinderWrapBool m_goSuccess;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUploading;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUploadSuccess;

	protected LSliderBinderWrapFloat m_uploadSlider;

	protected GameObjectBinderWrapBool m_goUploadDisable;

	protected GameObjectBinderWrapBool m_goUpload;

	protected GameObjectBinderWrapBool m_goIconConfirm1;

	protected GameObjectBinderWrapBool m_goIconConfirm2;

	protected GameObjectBinderWrapBool m_goIconGo1;

	protected GameObjectBinderWrapBool m_goIconGo2;

	protected LToggleBinderWrap<UnityAction<bool>> m_uploadPermissionToggle;

	protected LTextMeshProUGUIBinderWrap<string> m_goText2;

	protected LButtonBinderWrap<UnityAction> m_bgClick;

	private const string LAST_UPLOAD_DATETIME = "LastUpload_Time";

	private bool m_uploadComplete;

	private bool m_uploadSucceed;

	private bool m_canUpload;

	private UploadLogState m_upLoadState;

	private const string uploadRooTPath = "project-3/playerdata/upload-errorLog/";

	private Animation m_animation;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goSubContent = new GameObjectBinderWrapBool("go_subContent", bind);
		m_txtSubContent = new LTextMeshProUGUIBinderWrap<string>("txt_subContent", bind);
		m_imgProgressFillAmount = new LImageBinderWrapFloat("imgProgress_fillAmount", bind);
		m_txtCustomerService = new LTextMeshProUGUIBinderWrap<string>("txt_customerService", bind);
		m_txtUpload = new LTextMeshProUGUIBinderWrap<string>("txt_upload", bind);
		m_btnUpload = new LButtonBinderWrap<UnityAction>("btn_upload", bind);
		m_btnCustomerService = new LButtonBinderWrap<UnityAction>("btn_customerService", bind);
		m_interactableConfirm = new LButtonBinderWrapBool("interactable_confirm", bind);
		m_goCustomerService = new GameObjectBinderWrapBool("go_customerService", bind);
		m_goConfirm = new GameObjectBinderWrapBool("go_confirm", bind);
		m_btnClose = new GameObjectBinderWrapBool("btn_close", bind);
		m_btnCloseAction = new LButtonBinderWrap<UnityAction>("btn_closeAction", bind);
		m_uploadPermissionInit = new LToggleBinderWrapBool("uploadPermissionInit", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goUploadPrompt = new GameObjectBinderWrapBool("go_uploadPrompt", bind);
		m_goUploading = new GameObjectBinderWrapBool("go_uploading", bind);
		m_goSuccess = new GameObjectBinderWrapBool("go_success", bind);
		m_txtUploading = new LTextMeshProUGUIBinderWrap<string>("txt_uploading", bind);
		m_txtUploadSuccess = new LTextMeshProUGUIBinderWrap<string>("txt_uploadSuccess", bind);
		m_uploadSlider = new LSliderBinderWrapFloat("uploadSlider", bind);
		m_goUploadDisable = new GameObjectBinderWrapBool("go_uploadDisable", bind);
		m_goUpload = new GameObjectBinderWrapBool("go_upload", bind);
		m_goIconConfirm1 = new GameObjectBinderWrapBool("go_iconConfirm1", bind);
		m_goIconConfirm2 = new GameObjectBinderWrapBool("go_iconConfirm2", bind);
		m_goIconGo1 = new GameObjectBinderWrapBool("go_iconGo1", bind);
		m_goIconGo2 = new GameObjectBinderWrapBool("go_iconGo2", bind);
		m_uploadPermissionToggle = new LToggleBinderWrap<UnityAction<bool>>("uploadPermissionToggle", bind);
		m_goText2 = new LTextMeshProUGUIBinderWrap<string>("goText2", bind);
		m_bgClick = new LButtonBinderWrap<UnityAction>("bgClick", bind);
	}

	public override void Created()
	{
		m_btnCustomerService.Add = OnClickCustomerService;
		m_btnUpload.Add = OnClickUpload;
		m_btnCloseAction.Add = CloseSelf;
		m_txtCustomerService.Value = TDWordsTable.Get("ui_pageLogUpload_CS");
		bool flag = PlayerPrefsUtility.GetBool("UPLOAD_LOG_PERMISSION");
		m_uploadPermissionInit.Value = flag;
		m_interactableConfirm.Value = flag;
		m_goUpload.Value = flag;
		m_goUploadDisable.Value = !flag;
		m_canUpload = flag;
		m_uploadPermissionToggle.Add = OnPermissionToggleValueChanged;
		m_txtSubContent.Value = TDWordsTable.Get("ui_pageLogUpload_confirmTips");
		m_txtTitle.Value = TDWordsTable.Get("ui_pageLogUpload_title");
		m_txtUploading.Value = TDWordsTable.Get("ui_pageLogUpload_waiting");
		m_txtUploadSuccess.Value = TDWordsTable.Get("ui_pageLogUpload_finish");
		m_txtContent.Value = TDWordsTable.Get("ui_pageLogUpload_uploadTips");
		m_animation = gameObject.GetComponent<Animation>();
		m_bgClick.Add = CloseSelf;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void OnEsc()
	{
		CloseSelf();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
		if (m_upLoadState == UploadLogState.None)
		{
			m_goContent.Value = true;
			m_goUploadPrompt.Value = true;
			m_goUploading.Value = false;
			m_goSuccess.Value = false;
			m_txtUpload.Value = TDWordsTable.Get("ui_pageLogUpload_upload");
			m_goText2.Value = TDWordsTable.Get("ui_pageLogUpload_upload");
			m_goIconGo1.Value = true;
			m_goIconGo2.Value = true;
			m_goIconConfirm1.Value = false;
			m_goIconConfirm2.Value = false;
		}
		else if (m_upLoadState == UploadLogState.Uploading)
		{
			m_goContent.Value = false;
			m_goUploadPrompt.Value = false;
			m_goUploading.Value = true;
			m_goSuccess.Value = false;
		}
		else
		{
			m_goContent.Value = true;
			m_goUploadPrompt.Value = false;
			m_goUploading.Value = false;
			m_goSuccess.Value = true;
			m_txtUpload.Value = TDWordsTable.Get("common_window_1");
			m_goIconGo1.Value = false;
			m_goIconGo2.Value = false;
			m_goIconConfirm1.Value = true;
			m_goIconConfirm2.Value = true;
		}
	}

	private void OnClickCustomerService()
	{
		MJSDKManager.ShowCustomer();
	}

	private void OnClickUpload()
	{
		if (m_canUpload)
		{
			if (m_upLoadState == UploadLogState.None)
			{
				m_uploadComplete = false;
				SwitchState(UploadLogState.Uploading);
				CoroutineManager.Start(ShowProcess());
				StartTranfrom();
			}
			else if (m_upLoadState == UploadLogState.Succeed)
			{
				CloseSelf();
			}
		}
	}

	private void CloseSelf()
	{
		UIManager.Close(name);
	}

	private void SwitchState(UploadLogState state)
	{
		m_upLoadState = state;
		RefreshPage();
	}

	private IEnumerator ShowProcess()
	{
		float rate = 0f;
		m_uploadSlider.Value = 0f;
		float loadingShowDelta = 0.1f;
		int loadingShowIndex = 0;
		while (!m_uploadComplete)
		{
			if ((double)rate < 0.95)
			{
				rate += Time.deltaTime * 0.5f;
				m_uploadSlider.Value = rate;
			}
			loadingShowDelta -= Time.deltaTime;
			if (loadingShowDelta <= 0f)
			{
				string text = "";
				loadingShowIndex++;
				text += ((loadingShowIndex % 8 >= 1) ? "." : "");
				text += ((loadingShowIndex % 8 >= 2) ? "." : "");
				text += ((loadingShowIndex % 8 >= 3) ? "." : "");
				text += ((loadingShowIndex % 8 >= 4) ? " " : "");
				text += ((loadingShowIndex % 8 >= 5) ? "." : "");
				text += ((loadingShowIndex % 8 >= 6) ? "." : "");
				text += ((loadingShowIndex % 8 >= 7) ? "." : "");
				m_txtUploading.Value = TDWordsTable.Get("ui_pageLogUpload_waiting") + text;
				loadingShowDelta = 0.2f;
			}
			yield return null;
		}
		m_uploadSlider.Value = 1f;
		yield return null;
		OnUploadLogCompleted(m_uploadSucceed);
	}

	private void OnUploadLogCompleted(bool succeed)
	{
		if (succeed)
		{
			SwitchState(UploadLogState.Succeed);
			m_animation.Play("anim_commonpop_success_in");
			PlayerPrefsUtility.SetString("LastUpload_Time", ((long)TimeUtility.NowServer).ToString());
			return;
		}
		SwitchState(UploadLogState.None);
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("ui_pageLogUpload_failureTips");
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.confirmCallback = () =>
		{
			CloseSelf();
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private IEnumerator UploadToOSS(byte[] bytes)
	{
		yield return OSSUploadUtility.UploadBytes("", bytes, "log", "", HandleUploadResult);
		m_uploadComplete = true;
	}

	private void HandleUploadResult(bool success, string responseText, string errorMessage)
	{
		m_uploadSucceed = success;
		if (!success)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = errorMessage;
			pageCommonTipParams.confirmCallback = () =>
			{
				CloseSelf();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnPermissionToggleValueChanged(bool value)
	{
		PlayerPrefsUtility.SetBool("UPLOAD_LOG_PERMISSION", value);
		m_canUpload = value;
		m_interactableConfirm.Value = value;
		m_goUpload.Value = value;
		m_goUploadDisable.Value = !value;
	}

	private void StartTranfrom()
	{
		byte[] array = LogFileZipper.ZipLatestLogsToBytes(9, out var result);
		if (!result.Success || array.Length == 0)
		{
			m_uploadSucceed = false;
			m_uploadComplete = true;
			return;
		}
		string filename = (ulong)(AzurWorld.playerMgr?.myPlayerId ?? 0) + "/" + TimeUtility.GetTimeStringWithFormat(TimeUtility.NowServer, "yyyyMMdd-HHmmss") + "_errorLog.zip";
		CDNManager.TransferUploadBytesCustom(array, "project-3/playerdata/upload-errorLog/", (string str) =>
		{
			m_uploadComplete = true;
			m_uploadSucceed = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoUploadClientLog, new CSUploadClientLog
			{
				url = str,
				buildPipe = InfoManager.BuildPipe,
				clientVersion = InfoManager.AppVersion
			});
		}, (string str) =>
		{
			m_uploadComplete = true;
			m_uploadSucceed = false;
		}, filename, "", "application/gzip");
	}
}

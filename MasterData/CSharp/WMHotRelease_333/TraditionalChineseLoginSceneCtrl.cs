using UnityEngine;
using UnityEngine.UI;

public class TraditionalChineseLoginSceneCtrl : HotBehaviour
{
	public RawImage Mask;

	public GameObject Bg;

	public GameObject ContentLogin;

	public GameObject ContentChooseMail;

	public GameObject ContentCreateId;

	public GameObject ContentVerificationCode;

	public GameObject ContentLoadSucceed;

	public GameObject ContentChangePassword;

	public GameObject ContentLoginAccount;

	public GameObject ContentFindPassword;

	public GameObject ContenSwitchId;

	public GameObject ContentBindingId;

	public GameObject ContentDelectId;

	public GameObject ServiceAgreementDailog;

	public GameObject ContentUserCenter;

	public GameObject ContentPay;

	public GameObject ContentRealname;

	public GameObject ContentLoginPhone;

	public string lastLoginMail;

	private CallbackVoid _callbackVoid;

	private OnLogon3rdSuccess _successCallbackVoid;

	private CallBackString _failedCallbackVoid;

	private CallBackVoid _fCancelCallbackVoid;

	public const string verifyTypeRegister = "VERIFY_TYPE_REGISTER";

	public const string verifyTypeModify = "VERIFY_TYPE_MODIFY";

	public const string verifyTypeDelete = "VERIFY_TYPE_DELETE";

	public const string verifyTypeReset = "VERIFY_TYPE_RESET";

	public const string verifyTypeBind = "VERIFY_TYPE_BIND";

	private const string GetVerifyCodeRPCCN = "wmsdk.logic_verify_code.yanmieGetVerifyCode";

	private const string GetVerifyCodeRPCHMT = "wmsdk.logic_verify_code.email_getVerifycode";

	public static string deleteTime;

	public static bool isBind;

	private static TraditionalChineseLoginSceneCtrl _inst;

	public LoginType loginType { get; private set; }

	public static string GetVerifyCodeRPC => (!LoginHelper.IsCN()) ? "wmsdk.logic_verify_code.email_getVerifycode" : "wmsdk.logic_verify_code.yanmieGetVerifyCode";

	public static string UserAgreementText
	{
		get
		{
			ContentLoginCtrl hotComponent = inst.ContentLogin.GetHotComponent<ContentLoginCtrl>();
			return (!LoginHelper.IsCN()) ? hotComponent.UserAgreementText.text : hotComponent.UserAgreementText_cn.text;
		}
	}

	public static string PrivacyPolicyText
	{
		get
		{
			ContentLoginCtrl hotComponent = inst.ContentLogin.GetHotComponent<ContentLoginCtrl>();
			return (!LoginHelper.IsCN()) ? hotComponent.PrivacyPolicyText.text : hotComponent.PrivacyPolicyText_cn.text;
		}
	}

	public static TraditionalChineseLoginSceneCtrl inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = Init();
			}
			return _inst;
		}
	}

	private static TraditionalChineseLoginSceneCtrl Init()
	{
		TraditionalChineseLoginSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultCanvas.transform, "UIPrefabsScenes/LoginScene/TraditionalChineseLoginScene", -1, string.Empty).GetHotComponent<TraditionalChineseLoginSceneCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Show(GameObject goContent)
	{
		gameObject.SetActive(value: true);
		HideAll();
		goContent.SetActive(value: true);
	}

	public void LoginCallBack(CallbackVoid callbackVoid)
	{
		_callbackVoid = callbackVoid;
	}

	public void Login3rdCallBack(OnLogon3rdSuccess successCallbackVoid, CallBackString failedCallbackVoid, CallBackVoid fCancelCallbackVoid)
	{
		_successCallbackVoid = successCallbackVoid;
		_failedCallbackVoid = failedCallbackVoid;
		_fCancelCallbackVoid = fCancelCallbackVoid;
	}

	public void DoLoginSuccess(string uid3rd, string nickName3rd, string ext)
	{
		if (_successCallbackVoid != null)
		{
			_successCallbackVoid(uid3rd, nickName3rd, ext);
		}
	}

	public void DoLoginFailed(string err)
	{
		if (_failedCallbackVoid != null)
		{
			_failedCallbackVoid(err);
		}
	}

	public void DoLoginCancel()
	{
		if (_fCancelCallbackVoid != null)
		{
			_fCancelCallbackVoid();
		}
	}

	public void Login(LoginType loginType)
	{
		this.loginType = loginType;
		if (_callbackVoid != null)
		{
			_callbackVoid();
		}
	}

	public void HideAll()
	{
		ContentLogin.SetActive(value: false);
		ContentChooseMail.SetActive(value: false);
		ContentCreateId.SetActive(value: false);
		ContentVerificationCode.SetActive(value: false);
		ContentLoadSucceed.SetActive(value: false);
		ContentChangePassword.SetActive(value: false);
		ContentLoginAccount.SetActive(value: false);
		ContentFindPassword.SetActive(value: false);
		ContenSwitchId.SetActive(value: false);
		ContentBindingId.SetActive(value: false);
		ContentDelectId.SetActive(value: false);
		ServiceAgreementDailog.SetActive(value: false);
		ContentUserCenter.SetActive(value: false);
		ContentPay.SetActive(value: false);
		ContentRealname.SetActive(value: false);
		ContentLoginPhone.SetActive(value: false);
	}

	public void Close()
	{
		transform.gameObject.SetActive(value: false);
		CanvasGroup component = Mask.GetComponent<CanvasGroup>();
		component.alpha = 0f;
		if (WMSceneManager.inst.CurSceneData.cmd == Scenes.LoginScene)
		{
			DoLoginCancel();
		}
		isBind = false;
	}

	public void CloseNoLoginCancel()
	{
		transform.gameObject.SetActive(value: false);
		CanvasGroup component = Mask.GetComponent<CanvasGroup>();
		component.alpha = 0f;
		isBind = false;
	}

	public void ShowBlackBg()
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		CanvasGroup component = Mask.GetComponent<CanvasGroup>();
		component.alpha = 0.6f;
	}
}

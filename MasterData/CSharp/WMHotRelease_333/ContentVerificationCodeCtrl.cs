using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentVerificationCodeCtrl : HotBehaviour
{
	public GameObject Button;

	public Text Title;

	public Text Tip;

	public GameObject Wait;

	public Text[] InputFields;

	public InputField InputCode;

	private string _mail;

	private string _password;

	private VerificationCode _verificationCode;

	private CallbackVoid _OnClickReturn;

	private void Start()
	{
		if (LoginBase.inst.loginType == LoginType.Email)
		{
			Title.text = HotBehaviour.LANG("1971");
		}
		else if (LoginBase.inst.loginType == LoginType.Phone)
		{
			Title.text = HotBehaviour.LANG("2210");
		}
		else
		{
			Debug.LogError("暂无其他登录方式进入验证码界面");
		}
	}

	private void OnEnable()
	{
		InputCode.text = null;
		Tip.text = string.Empty;
	}

	public override void Update()
	{
		string text = InputCode.text;
		for (int i = 0; i < 6; i++)
		{
			if (text.Length - 1 < i)
			{
				InputFields[i].text = null;
			}
			else
			{
				InputFields[i].text = text.get_Chars(i).ToString();
			}
		}
	}

	public void SetUserInfo(string mail, string password, VerificationCode verificationCode, CallbackVoid OnClickReturn = null)
	{
		_mail = mail;
		_password = password;
		_verificationCode = verificationCode;
		_OnClickReturn = OnClickReturn;
	}

	private void CodeErr()
	{
		Button.SetActive(value: true);
		Wait.SetActive(value: false);
	}

	public void OnClickConfirm()
	{
		string text = InputCode.text;
		if (text.Length == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2211"));
			return;
		}
		Button.SetActive(value: false);
		Wait.SetActive(value: true);
		switch (_verificationCode)
		{
		case VerificationCode.Register:
			Register(text);
			break;
		case VerificationCode.Reset:
			Reset(text);
			break;
		case VerificationCode.Delete:
			Delete(text, CodeErr);
			break;
		case VerificationCode.Bind:
			BindUser(text);
			break;
		default:
			Debug.LogError("_verificationCode错误:" + _verificationCode);
			break;
		}
	}

	private void BindUser(string code)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("destAddress", (object)_mail);
		dictionary.set_Item("verifyCode", (object)code);
		dictionary.set_Item("lang", (object)WMSDK.language);
		dictionary.set_Item("newPassword", (object)_password);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_bindContact.ajaxConfirmBindYanmie", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Button.SetActive(value: true);
				Wait.SetActive(value: false);
				Tip.text = HotBehaviour.LANG("1972");
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("resultMsg").ToString();
				if (text != "success")
				{
					Tip.text = text;
					LoginBase.inst.loginType = LoginType.Guest;
					AlertManager.ShowMini("Login05:" + text);
				}
				else
				{
					Tip.text = text;
					TraditionalChineseLoginSceneCtrl.inst.DoLoginSuccess(_mail, _password, string.Empty);
					TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = _mail;
				}
			}
		});
	}

	private void Register(string code)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("username", (object)_mail);
		dictionary.set_Item("password", (object)_password);
		dictionary.set_Item("isVerifyRegister", (object)"true");
		dictionary.set_Item("verifyCode", (object)code);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_register.ajaxRegister", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Button.SetActive(value: true);
				Wait.SetActive(value: false);
				Tip.text = err;
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("username").ToString();
				string text2 = dictionary2.get_Item("msg").ToString();
				Tip.text = text2;
				AutoLogin();
			}
		});
	}

	private void AutoLogin()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("username", (object)_mail);
		dictionary.set_Item("password", (object)_password);
		dictionary.set_Item("isDebugQuickNew", (object)0);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.ajaxLogin", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				AlertManager.ShowMini("Login04:" + err);
				Tip.text = string.Empty;
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("username").ToString();
				string ext = (TraditionalChineseLoginSceneCtrl.deleteTime = dictionary2.get_Item("deleteTime").ToString());
				TraditionalChineseLoginSceneCtrl.inst.DoLoginSuccess(text, _password, ext);
				TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = text;
			}
		});
	}

	private void Reset(string code)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("username", (object)_mail);
		dictionary.set_Item("verifyType", (object)"VERIFY_TYPE_RESET");
		dictionary.set_Item("verifyCode", (object)code);
		dictionary.set_Item("password_new", (object)_password);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_forget.ajaxModify_yanmie", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Button.SetActive(value: true);
				Wait.SetActive(value: false);
				Tip.text = err;
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				AlertManager.ShowMini(HotBehaviour.LANG("2009"));
				TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
			}
		});
	}

	private void Delete(string code, CallBackVoid CodeErr)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)_mail);
		dictionary.set_Item("destAddress", (object)_mail);
		dictionary.set_Item("verifyCode", (object)code);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_deleteUser.ajaxConfirmDelete", dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				CodeErr?.Invoke();
				Button.SetActive(value: true);
				Wait.SetActive(value: false);
				AlertManager.ShowMini("Login05:" + errmsg);
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string s = dictionary2.get_Item("deleteTime").ToString();
				TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
				ContentTipCtrl.GetDialog(int.Parse(s));
				GameSettingCtrl.inst.RefreshTimeText();
			}
		});
	}

	public void OnClickReturn()
	{
		if (_OnClickReturn != null)
		{
			_OnClickReturn();
		}
	}

	private void OnDisable()
	{
		Button.SetActive(value: true);
		Wait.SetActive(value: false);
		for (int i = 0; i < InputFields.Length; i++)
		{
			int num = i;
			InputFields[i].text = null;
		}
	}
}

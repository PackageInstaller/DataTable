using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class ContentCreateIdCtrl : HotBehaviour
{
	public InputField inputMail;

	public InputField inputPassword;

	public InputField inputRepet;

	public Text Tip;

	public TextAsset UserAgreementText;

	public TextAsset PrivacyPolicyText;

	public Image Button;

	public GameObject LoginButton;

	private string _mail;

	private string _password;

	private string _passwordRepet;

	private void OnEnable()
	{
		if (TraditionalChineseLoginSceneCtrl.isBind)
		{
			LoginButton.SetActive(value: true);
		}
		else
		{
			LoginButton.SetActive(value: false);
		}
		Tip.text = string.Empty;
	}

	public void OnClickConfirm()
	{
		string pattern = "^[a-zA-Z0-9_+&*-]+(?:\\.[a-zA-Z0-9_+&*-]+)*@(?:[a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,7}$";
		Regex regex = new Regex(pattern);
		if (!regex.IsMatch(inputMail.text))
		{
			Tip.text = HotBehaviour.LANG("1969");
			return;
		}
		pattern = "^(?![0-9]+$)(?![a-zA-Z]+$)[0-9A-Za-z]{8,16}$";
		regex = new Regex(pattern);
		if (!regex.IsMatch(inputPassword.text))
		{
			Tip.text = HotBehaviour.LANG("1995");
			Debug.LogError(HotBehaviour.LANG("1995"));
			return;
		}
		if (inputPassword.text != inputRepet.text)
		{
			Tip.text = HotBehaviour.LANG("1996");
			Debug.LogError(HotBehaviour.LANG("1996"));
			return;
		}
		Button.raycastTarget = false;
		_mail = inputMail.text;
		_password = inputPassword.text;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)inputMail.text);
		dictionary.set_Item("destAddress", (object)inputMail.text);
		dictionary.set_Item("nationcode", (object)"86");
		dictionary.set_Item("verifyType", (object)((!TraditionalChineseLoginSceneCtrl.isBind) ? "VERIFY_TYPE_REGISTER" : "VERIFY_TYPE_BIND"));
		dictionary.set_Item("email", (object)inputMail.text);
		dictionary.set_Item("isInternational", (object)((!LoginHelper.IsCN()) ? 1 : 0));
		WMSDKHelper.Request(WMSDK.wmsdkUrl, TraditionalChineseLoginSceneCtrl.GetVerifyCodeRPC, dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				AlertManager.ShowMini("Login02:" + errmsg);
				Tip.text = string.Empty;
				Button.raycastTarget = true;
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("backError").ToString();
				string text2 = dictionary2.get_Item("backMsg").ToString();
				string text3 = dictionary2.get_Item("remainSeconds").ToString();
				if (text != string.Empty)
				{
					AlertManager.ShowMini("Login03:" + text);
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2022"));
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode);
					VerificationCode verificationCode = (TraditionalChineseLoginSceneCtrl.isBind ? VerificationCode.Bind : VerificationCode.Register);
					TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode.GetHotComponent<ContentVerificationCodeCtrl>().SetUserInfo(_mail, _password, verificationCode, () =>
					{
						TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentCreateId);
					});
				}
				Tip.text = string.Empty;
				Button.raycastTarget = true;
			}
		});
	}

	public void UserAgreement()
	{
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2013"), TraditionalChineseLoginSceneCtrl.UserAgreementText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentCreateId);
		});
	}

	public void PrivacyPolicy()
	{
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2015"), TraditionalChineseLoginSceneCtrl.PrivacyPolicyText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentCreateId);
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
		}, isShowForm: true);
	}

	public void OpenLogin()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount);
		ContentLoginAccountCtrl.Init();
	}

	public void OnClickReturn()
	{
		if (TraditionalChineseLoginSceneCtrl.isBind)
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
		}
		else
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount);
		}
	}
}

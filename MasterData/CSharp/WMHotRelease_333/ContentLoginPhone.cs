using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentLoginPhone : HotBehaviour
{
	public InputField inputPhone;

	public InputField inputCode;

	public GameObject VerificationBtn;

	public GameObject GrayBtn;

	private int retryTime = 80;

	private Text Text;

	public static void Init()
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentLoginPhone.GetHotComponent<ContentLoginPhone>().Show();
	}

	public void Show()
	{
		Text = VerificationBtn.GetComponentInChildren<Text>();
		VerificationBtn.SetActive(value: true);
		if (LoginScene.inst.isTick)
		{
			VerificationBtn.GetComponent<WmCommonButton>().onClick.RemoveListener(GetVerificationCode);
		}
		else
		{
			VerificationBtn.GetComponent<WmCommonButton>().onClick.AddListener(GetVerificationCode);
		}
		GrayBtn.SetActive(LoginScene.inst.isTick);
	}

	public void OnClickConfirm()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("phone", (object)inputPhone.text);
		dictionary.set_Item("countryCode", (object)"86");
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("verifyCode", (object)inputCode.text);
		if (string.IsNullOrEmpty(inputCode.text))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2211"));
			return;
		}
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_register.doLoginByPhone", dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				AlertManager.ShowMini(errmsg);
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("username").ToString();
				string ext = (TraditionalChineseLoginSceneCtrl.deleteTime = dictionary2.get_Item("deleteTime").ToString());
				TraditionalChineseLoginSceneCtrl.inst.DoLoginSuccess(text, string.Empty, ext);
				TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = text;
			}
		});
	}

	private IEnumerator Tick()
	{
		for (int countdownTime = retryTime; countdownTime >= 0; countdownTime--)
		{
			Text.text = countdownTime.ToString();
			yield return new WaitForSeconds(1f);
		}
		VerificationBtn.SetActive(value: true);
		VerificationBtn.GetComponent<WmCommonButton>().onClick.AddListener(GetVerificationCode);
		GrayBtn.SetActive(value: false);
		Text.text = HotBehaviour.LANG("5");
	}

	public void GetVerificationCode()
	{
		if (string.IsNullOrEmpty(inputPhone.text))
		{
			AlertManager.ShowMini("手机号不能为空");
			return;
		}
		Text.text = retryTime.ToString();
		VerificationBtn.GetComponent<WmCommonButton>().onClick.RemoveListener(GetVerificationCode);
		GrayBtn.SetActive(value: true);
		LoginScene.inst.StartTick(Text, () =>
		{
			VerificationBtn.SetActive(value: true);
			VerificationBtn.GetComponent<WmCommonButton>().onClick.AddListener(GetVerificationCode);
			GrayBtn.SetActive(value: false);
			Text.text = HotBehaviour.LANG("5");
		});
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)inputPhone.text);
		dictionary.set_Item("destAddress", (object)inputPhone.text);
		dictionary.set_Item("verifyType", (object)"VERIFY_TYPE_REGISTER");
		dictionary.set_Item("nationcode", (object)"86");
		dictionary.set_Item("isInternational", (object)((!LoginHelper.IsCN()) ? 1 : 0));
		WMSDKHelper.Request(WMSDK.wmsdkUrl, TraditionalChineseLoginSceneCtrl.GetVerifyCodeRPC, dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				AlertManager.ShowMini("Login02:" + errmsg);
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
					AlertManager.ShowMini("发送成功");
				}
			}
		});
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
	}
}

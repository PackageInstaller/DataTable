using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine.UI;

public class ContentChangePasswordCtrl : HotBehaviour
{
	public InputField NewPassword;

	public InputField NewPasswordRepet;

	public Text Tip;

	public Image Button;

	public void Init()
	{
	}

	public void OnClickConfirm()
	{
		string pattern = "^(?![0-9]+$)(?![a-zA-Z]+$)[0-9A-Za-z]{8,16}$";
		Regex regex = new Regex(pattern);
		if (!regex.IsMatch(NewPassword.text) || !regex.IsMatch(NewPasswordRepet.text))
		{
			Tip.text = HotBehaviour.LANG("1995");
			return;
		}
		if (NewPassword.text != NewPasswordRepet.text)
		{
			Tip.text = HotBehaviour.LANG("1996");
			return;
		}
		Button.raycastTarget = false;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("destAddress", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("nationcode", (object)"86");
		dictionary.set_Item("verifyType", (object)"VERIFY_TYPE_RESET");
		dictionary.set_Item("email", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("isInternational", (object)((!LoginHelper.IsCN()) ? 1 : 0));
		WMSDKHelper.Request(WMSDK.wmsdkUrl, TraditionalChineseLoginSceneCtrl.GetVerifyCodeRPC, dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				AlertManager.ShowMini("Login12:" + errmsg);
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
					AlertManager.ShowMini("Login13:" + text);
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2022"));
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode);
					TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode.GetHotComponent<ContentVerificationCodeCtrl>().SetUserInfo(TraditionalChineseLoginSceneCtrl.inst.lastLoginMail, NewPassword.text, VerificationCode.Reset, () =>
					{
						TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentFindPassword);
					});
				}
				Tip.text = string.Empty;
				Button.raycastTarget = true;
				NewPassword.text = null;
				NewPasswordRepet.text = null;
			}
		});
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter);
		ContentUserCenterCtrl.Init();
	}
}

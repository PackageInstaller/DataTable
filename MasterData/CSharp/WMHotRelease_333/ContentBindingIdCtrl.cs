using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentBindingIdCtrl : HotBehaviour
{
	public Text GText;

	public TextAsset UserAgreementText;

	public TextAsset PrivacyPolicyText;

	private LoginType loginType;

	public static void Init()
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentBindingId.GetHotComponent<ContentBindingIdCtrl>().Show();
	}

	public void Show()
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			GText.text = "GOOGLE";
		}
		else if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS)
		{
			GText.text = "GAME CENTER";
		}
		string userID = LocalPlayer.inst.model.userID;
	}

	public void LoginFaceBook()
	{
		LoginBase.inst.Login3rd(isReEnter: false, isSwitch: false, Login3rdSuccessCallBack, Login3rdFailCallBack, Login3rdCancelCallBack, LoginType.Facebook);
		loginType = LoginType.Facebook;
	}

	public void LoginGoogle()
	{
		LoginBase.inst.Login3rd(isReEnter: false, isSwitch: false, Login3rdSuccessCallBack, Login3rdFailCallBack, Login3rdCancelCallBack, LoginType.Google);
		loginType = LoginType.Google;
	}

	public void LoginMail()
	{
		LoginBase.inst.Login3rd(isReEnter: false, isSwitch: false, Login3rdSuccessCallBack, Login3rdFailCallBack, Login3rdCancelCallBack, LoginType.Email);
		loginType = LoginType.Email;
	}

	private void Login3rdSuccessCallBack(string uid3rd, string backNickName3rd, string ext)
	{
		Debug.Log("Logon3rd ok");
		Cookie.SetPublic("Username", uid3rd);
		Cookie.SetPublic("Nickname3rd", backNickName3rd);
		Cookie.SetPublic("ext", ext);
		LoginBase.inst.loginType = loginType;
		Cookie.SetPublic("LoginType", loginType.ToString());
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.set_Item("Username", uid3rd);
		dictionary.set_Item("Nickname3rd", backNickName3rd);
		dictionary.set_Item("ext", ext);
		Cookie.SetPublic(LoginBase.inst.loginType.ToString(), WMJson.Serialize(dictionary));
		if (LoginBase.inst.LoginBaseWaitUUID != null)
		{
			AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
		}
		BindUser(uid3rd, backNickName3rd);
	}

	private void Login3rdFailCallBack(string err)
	{
		AlertManager.Show(err);
	}

	private void Login3rdCancelCallBack()
	{
		Cookie.SetPublic("LoginType", "Guest");
		LoginBase.inst.loginType = LoginType.Guest;
	}

	private void BindUser(string uid3rd, string backNickName3rd)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)int.Parse(LocalPlayer.inst.model.userID));
		dictionary.set_Item("accountId", (object)uid3rd);
		dictionary.set_Item("accountType", (object)LoginBase.inst.loginType.ToString());
		dictionary.set_Item("accountName", (object)backNickName3rd);
		dictionary.set_Item("bindPlat", (object)LoginBase.inst.Platform);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_3rd_account.on_bindUser", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2021"));
		}, (string errmsg) =>
		{
			AlertManager.ShowMini(errmsg);
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				BindUser(uid3rd, backNickName3rd);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	public void UserAgreement()
	{
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2013"), TraditionalChineseLoginSceneCtrl.UserAgreementText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentBindingId);
			Init();
		});
	}

	public void PrivacyPolicy()
	{
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2014"), TraditionalChineseLoginSceneCtrl.PrivacyPolicyText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentBindingId);
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			Init();
		}, isShowForm: true);
	}
}

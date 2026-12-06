using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContentDelectIdCtrl : HotBehaviour
{
	public GameObject Tip;

	public TextAsset UserAgreementText;

	public TextAsset UserAgreementText_cn;

	public Image Button;

	public TextMeshProUGUI DeleteText;

	private bool _isReadOver;

	private void Start()
	{
		string str = LogicCache.DicCommonConfig.get_Item("delete_text").get_Item("value").ToString();
		DeleteText.text = Regex.Unescape(str);
	}

	public void OnClickDelete()
	{
		if (!_isReadOver)
		{
			Tip.SetActive(value: true);
			return;
		}
		AlertManager.ShowModal(HotBehaviour.LANG("2008"), () =>
		{
			if (LoginBase.inst.loginType == LoginType.Email || LoginBase.inst.loginType == LoginType.Phone)
			{
				DeleteEmailUser();
			}
			else
			{
				Delete3rdUser((object rst) =>
				{
					Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
					string s = dictionary.get_Item("deleteTime").ToString();
					TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
					ContentTipCtrl.GetDialog(int.Parse(s));
				});
			}
		}, null, string.Empty, string.Empty);
	}

	public static void Delete3rdUser(CallBackobject onSuccessCb)
	{
		string userID = LocalPlayer.inst.model.userID;
		string value = Cookie.GetPublic("Username", string.Empty);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)int.Parse(userID));
		dictionary.set_Item("accountId", (object)value);
		dictionary.set_Item("accountType", (object)LoginBase.inst.loginType.ToString());
		RpcHttpClient.inst.RpcHttpWait("logon.logic_3rd_account.on_deleUser", dictionary, (object rst) =>
		{
			onSuccessCb?.Invoke(rst);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				Delete3rdUser(onSuccessCb);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	private void DeleteEmailUser()
	{
		Button.raycastTarget = false;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("destAddress", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("nationcode", (object)"86");
		dictionary.set_Item("verifyType", (object)"VERIFY_TYPE_DELETE");
		dictionary.set_Item("email", (object)TraditionalChineseLoginSceneCtrl.inst.lastLoginMail);
		dictionary.set_Item("isInternational", (object)((!LoginHelper.IsCN()) ? 1 : 0));
		WMSDKHelper.Request(WMSDK.wmsdkUrl, TraditionalChineseLoginSceneCtrl.GetVerifyCodeRPC, dictionary, (string errmsg, object objRst) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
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
					AlertManager.ShowMini("Login09:" + text);
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2022"));
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode);
					TraditionalChineseLoginSceneCtrl.inst.ContentVerificationCode.GetHotComponent<ContentVerificationCodeCtrl>().SetUserInfo(TraditionalChineseLoginSceneCtrl.inst.lastLoginMail, string.Empty, VerificationCode.Delete, () =>
					{
						TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentDelectId);
					});
				}
				Button.raycastTarget = true;
			}
		});
	}

	public void OnClickOpenDeleteAgreement()
	{
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2015"), TraditionalChineseLoginSceneCtrl.UserAgreementText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentDelectId);
			_isReadOver = isReadOver;
			Tip.SetActive(!isReadOver);
		});
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter);
	}
}

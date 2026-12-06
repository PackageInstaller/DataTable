using System.Collections.Generic;
using UnityEngine.UI;

public class ContentRealname : HotBehaviour
{
	public InputField inputName;

	public InputField inputID;

	private WMCallBackVoid _realnameCallback;

	public static void Init(WMCallBackVoid realnameCallback)
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentRealname.GetHotComponent<ContentRealname>().Show(realnameCallback);
	}

	public void Show(WMCallBackVoid realnameCallback)
	{
		_realnameCallback = realnameCallback;
	}

	public void Confirm()
	{
		string text = inputName.text;
		string text2 = inputID.text;
		string lastLoginMail = TraditionalChineseLoginSceneCtrl.inst.lastLoginMail;
		SubmitRealname(text, text2, lastLoginMail);
	}

	public void SubmitRealname(string realName, string realID, string username)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("username", (object)username);
		dictionary.set_Item("realname", (object)realName);
		dictionary.set_Item("idnumber", (object)realID);
		dictionary.set_Item("isCheckServer", (object)((!WMUtilPlatform.IsEditor) ? 1 : 0));
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_realname.submitRealname", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				AlertManager.ShowAntiAddiction(err);
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				int age = int.Parse(dictionary2.get_Item("realNameAge").ToString());
				string birthDay = dictionary2.get_Item("birthDay").ToString();
				LoginBase.inst.age = age;
				LoginBase.inst.birthDay = birthDay;
				AlertManager.ShowAntiAddiction("恭喜你，实名认证成功", () =>
				{
					if (_realnameCallback != null)
					{
						_realnameCallback();
					}
				});
			}
		});
	}
}

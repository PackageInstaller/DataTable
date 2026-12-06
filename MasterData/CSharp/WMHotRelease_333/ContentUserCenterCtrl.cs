using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentUserCenterCtrl : HotBehaviour
{
	public Text Time;

	public GameObject SwitchIdButton;

	public GameObject ChangePassageButton;

	public GameObject DeleteButton;

	public GameObject CancelDeleteBotton;

	public GameObject BindButton;

	public GameObject ReturnButton;

	public static void Init()
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter.GetHotComponent<ContentUserCenterCtrl>().Show();
	}

	private void Show()
	{
		TraditionalChineseLoginSceneCtrl.inst.ShowBlackBg();
		if (LoginBase.inst.loginType == LoginType.Email)
		{
			ChangePassageButton.SetActive(value: true);
		}
		else
		{
			ChangePassageButton.SetActive(value: false);
		}
		bool flag = ((!string.IsNullOrEmpty(TraditionalChineseLoginSceneCtrl.deleteTime) && !(TraditionalChineseLoginSceneCtrl.deleteTime == "0")) ? true : false);
		if (LoginBase.inst.loginType == LoginType.Guest)
		{
			BindButton.SetActive(value: true);
			CancelDeleteBotton.SetActive(value: false);
			DeleteButton.SetActive(value: false);
			if (LoginHelper.IsQoo())
			{
				SwitchIdButton.SetActive(value: false);
			}
		}
		else if (flag)
		{
			BindButton.SetActive(value: false);
			CancelDeleteBotton.SetActive(value: true);
			DeleteButton.SetActive(value: false);
			if (LoginHelper.IsQoo())
			{
				SwitchIdButton.SetActive(value: true);
			}
			else if (LoginBase.inst.loginType == LoginType.Bilibili)
			{
				SwitchIdButton.SetActive(value: false);
			}
		}
		else
		{
			if (LoginHelper.IsQoo())
			{
				SwitchIdButton.SetActive(value: true);
			}
			else if (LoginBase.inst.loginType == LoginType.Bilibili)
			{
				SwitchIdButton.SetActive(value: false);
			}
			BindButton.SetActive(value: false);
			CancelDeleteBotton.SetActive(value: false);
			DeleteButton.SetActive(value: true);
		}
		Time.text = HotHelper.TimeMan(WMUtilTime.GetTimeZone(), LocalPlayer.inst.model.last_logon_time, HotBehaviour.LANG("2033"));
	}

	public void SwitchId()
	{
		LoginBase.inst.LogOut3rd();
	}

	public void ChangePassage()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentChangePassword);
	}

	public void Delete()
	{
		if (LoginBase.inst.loginType == LoginType.None)
		{
			Debug.LogError("其他登录方式不应该有删除按钮");
		}
		else if (LoginBase.inst.loginType == LoginType.Bilibili)
		{
			LoginBilibili_CN.UnregisterAccount();
		}
		else
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentDelectId);
		}
	}

	public void OnClickCancelDelete()
	{
		if (LoginBase.inst.loginType == LoginType.None)
		{
			Debug.LogError("其他登录方式不应该有取消删除按钮");
			return;
		}
		string value = Cookie.GetPublic("Username", string.Empty);
		if (LoginBase.inst.loginType == LoginType.Email || LoginBase.inst.loginType == LoginType.Guest || LoginBase.inst.loginType == LoginType.Phone)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("appId", (object)WMSDK.appId);
			dictionary.set_Item("username", (object)value);
			WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_deleteUser.restoreDeletingUser", dictionary, (string err, object objRst) =>
			{
				if (!string.IsNullOrEmpty(err))
				{
					AlertManager.ShowMini("Login10:" + err);
				}
				else
				{
					TraditionalChineseLoginSceneCtrl.deleteTime = "0";
					AlertManager.ShowMini(HotBehaviour.LANG("2011"));
					RefreshButton();
				}
			});
			return;
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.set_Item("uid", (object)LocalPlayer.inst.model.userID);
		dictionary2.set_Item("accountId", (object)value);
		dictionary2.set_Item("accountType", (object)LoginBase.inst.loginType.ToString());
		RpcClient.inst.RpcWait("logon.logic_3rd_account.restoreDeleteUser", dictionary2, (object rst) =>
		{
			TraditionalChineseLoginSceneCtrl.deleteTime = "0";
			AlertManager.ShowMini(HotBehaviour.LANG("2011"));
		}, (string ex) =>
		{
			AlertManager.ShowMini("Login11:" + ex.ToString());
			RefreshButton();
		});
	}

	public void BindId()
	{
		TraditionalChineseLoginSceneCtrl.isBind = true;
		if (LoginHelper.IsQoo())
		{
			LoginBase.inst.loginType = LoginType.Qoo;
			(LoginBase.inst as LoginQooApp).QooLogin();
		}
		else
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			ContentLoginCtrl.Init();
			TraditionalChineseLoginSceneCtrl.inst.ShowBlackBg();
		}
	}

	public void ReturnId()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("2028"), () =>
		{
			LoginBase.inst.LogOut3rd();
		}, null, string.Empty, string.Empty);
	}

	private void RefreshButton()
	{
		Show();
		GameSettingCtrl.inst.RefreshTimeText();
	}

	public void UserAgreement()
	{
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2013"), TraditionalChineseLoginSceneCtrl.UserAgreementText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter);
		}, isShowForm: false, isContentUser: true);
	}

	public void PrivacyPolicy()
	{
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2014"), TraditionalChineseLoginSceneCtrl.PrivacyPolicyText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter);
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
		}, isShowForm: true, isContentUser: true);
	}
}

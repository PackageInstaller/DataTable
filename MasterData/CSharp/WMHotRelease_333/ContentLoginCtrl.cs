using System;
using UnityEngine;
using UnityEngine.UI;

public class ContentLoginCtrl : HotBehaviour
{
	public Text TitleText;

	public GameObject FaceBook;

	public GameObject Google;

	public GameObject Apple;

	public GameObject GameCenter;

	public GameObject Mail;

	public GameObject Phone;

	public GameObject Guest;

	public GameObject TapTap;

	public TextAsset UserAgreementText;

	public TextAsset PrivacyPolicyText;

	public TextAsset UserAgreementText_cn;

	public TextAsset PrivacyPolicyText_cn;

	public GameObject GameCenterBtn;

	public GameObject TipText;

	public static void Init()
	{
		try
		{
			TraditionalChineseLoginSceneCtrl.inst.ContentLogin.GetHotComponent<ContentLoginCtrl>().ShowFirst();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public void ShowFirst()
	{
		if (Startup.buildConfig.productId.Equals("wmsdk_cn_juliang"))
		{
			JuLiangShow();
		}
		else
		{
			Show();
		}
	}

	public void JuLiangShow()
	{
		HideAllButtons();
		Phone.SetActive(value: true);
	}

	public void Show()
	{
		WMLanguageTextController componentInChildren = TapTap.GetComponentInChildren<WMLanguageTextController>();
		HotBehaviour.Destroy(componentInChildren);
		TapTap.GetComponentInChildren<Text>().text = "TapTap账号";
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			if (LoginHelper.IsGoogle())
			{
				HideAllButtons();
				Google.SetActive(value: true);
				FaceBook.SetActive(value: true);
				Mail.SetActive(value: true);
			}
			if (LoginHelper.IsCN())
			{
				HideAllButtons();
				Mail.SetActive(value: true);
				bool active = false;
				if (Startup.buildConfig.productId.Equals("wmsdk_cn_taptap"))
				{
					active = true;
				}
				TapTap.SetActive(active);
				Phone.SetActive(value: true);
			}
		}
		else if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS)
		{
			HideAllButtons();
			bool active2 = LoginHelper.CanLoginWithApple();
			Apple.SetActive(active2);
			if (LoginHelper.IsCN())
			{
				Mail.SetActive(value: true);
				Phone.SetActive(value: true);
			}
			else
			{
				FaceBook.SetActive(value: true);
				Mail.SetActive(value: true);
				Guest.SetActive(value: true);
			}
		}
		else if (WMUtilPlatform.OSPlatform == WMOSPlatform.WIN)
		{
			HideAllButtons();
			Mail.SetActive(value: true);
			Phone.SetActive(value: true);
		}
		if (!LoginHelper.IsCN())
		{
			if (TraditionalChineseLoginSceneCtrl.isBind)
			{
				Guest.SetActive(value: false);
				TitleText.text = HotBehaviour.LANG("1987");
				TipText.SetActive(value: false);
			}
			else
			{
				Guest.SetActive(value: true);
				TitleText.text = HotBehaviour.LANG("1957");
				TipText.SetActive(value: true);
			}
		}
		GameCenterBtn.SetActive(WMUtilPlatform.OSPlatform == WMOSPlatform.IOS);
	}

	private void HideAllButtons()
	{
		Transform parent = Google.transform.parent;
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).gameObject.SetActive(value: false);
		}
		Guest.SetActive(value: false);
	}

	public void LoginFaceBookBtn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Facebook);
	}

	public void LoginGoogleBtn()
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Google);
		}
	}

	public void LoginAppleBtn()
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS)
		{
			TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Apple);
		}
	}

	public void LoginMailBtn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Email);
	}

	public void LoginGameCenterBtn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.GameCenter);
	}

	public void LoginPhone()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Phone);
	}

	public void LoginTapTap()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.TapTap);
	}

	public void LoginVisitor()
	{
		TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Guest);
	}

	public void UserAgreement()
	{
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2013"), TraditionalChineseLoginSceneCtrl.UserAgreementText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
		});
	}

	public void PrivacyPolicy()
	{
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2014"), TraditionalChineseLoginSceneCtrl.PrivacyPolicyText, (bool isReadOver) =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
		}, !LoginHelper.IsCN());
	}
}

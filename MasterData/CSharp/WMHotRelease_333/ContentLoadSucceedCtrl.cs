using UnityEngine;
using UnityEngine.UI;

public class ContentLoadSucceedCtrl : HotBehaviour
{
	public Text UId;

	public Text UserName;

	public Text LastLoadingTime;

	public GameObject DeleteBotton;

	public GameObject CancelDeleteBotton;

	public Text DeleteText;

	public GameObject SwitchButton;

	public GameObject BindButton;

	public GameObject GLogo;

	public GameObject FLogo;

	public GameObject ALogo;

	public static void Init(LoginType LoadingType, string UserNameStr, string time)
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentLoadSucceed.GetHotComponent<ContentLoadSucceedCtrl>().Show(LoadingType, UserNameStr, time);
	}

	public void Show(LoginType LoadingType, string UserNameStr, string time)
	{
		TraditionalChineseLoginSceneCtrl.deleteTime = time;
		PlayerModel model = LocalPlayer.inst.model;
		switch (LoadingType)
		{
		case LoginType.Facebook:
			FLogo.SetActive(value: true);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("2041"));
			break;
		case LoginType.Google:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: true);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("2040"));
			break;
		case LoginType.GameCenter:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: true);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("2042"));
			break;
		case LoginType.Apple:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: true);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("2039"));
			break;
		case LoginType.Email:
		case LoginType.Phone:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), UserNameStr);
			break;
		case LoginType.Qoo:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("2082"));
			break;
		case LoginType.Guest:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), HotBehaviour.LANG("1960"));
			break;
		case LoginType.TapTap:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			UserName.text = string.Format(HotBehaviour.LANG("2043"), "TapTap用户");
			break;
		}
	}

	public void OnClickChangePassword()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentChangePassword);
	}

	public void ChangeUser()
	{
		if (LoginHelper.IsQoo())
		{
			TraditionalChineseLoginSceneCtrl.inst.Login(LoginType.Qoo);
			return;
		}
		LoginBase.inst.LogOut3rd();
		LoginScene.inst.CheckShowPrivacyPolicy(() =>
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			ContentLoginCtrl.Init();
		});
	}

	public void BindId()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentBindingId);
		ContentBindingIdCtrl.Init();
	}

	public void OnClickDelete()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentDelectId);
	}

	public void OnClickCancelDelete()
	{
	}
}

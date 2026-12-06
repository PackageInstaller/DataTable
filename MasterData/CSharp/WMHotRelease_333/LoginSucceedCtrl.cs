using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoginSucceedCtrl : WMBaseDialog
{
	public Text Name;

	public GameObject GLogo;

	public GameObject FLogo;

	public GameObject ALogo;

	public RectTransform Group;

	private void Start()
	{
		StartCoroutine(DelayedAction());
	}

	private IEnumerator DelayedAction()
	{
		yield return new WaitForSeconds(2f);
		HideDialog();
	}

	public static LoginSucceedCtrl GetDialog()
	{
		LoginSucceedCtrl loginSucceedCtrl = LogicUtils.AddChild<LoginSucceedCtrl>(UIRootCtrl.inst.defaultPanel.transform, "Assets/ResourcesHot/UIPrefabsScenes/LoginScene/LoginSucceed.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(loginSucceedCtrl.transform);
		return loginSucceedCtrl;
	}

	public void Show(LoginType LoadingType, string UserNameStr, string time)
	{
		switch (LoadingType)
		{
		case LoginType.Facebook:
			FLogo.SetActive(value: true);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			Name.text = HotBehaviour.LANG("2041");
			break;
		case LoginType.Google:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: true);
			ALogo.SetActive(value: false);
			Name.text = HotBehaviour.LANG("2040");
			break;
		case LoginType.GameCenter:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: true);
			ALogo.SetActive(value: false);
			Name.text = HotBehaviour.LANG("2042");
			break;
		case LoginType.Apple:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: true);
			Name.text = HotBehaviour.LANG("2039");
			break;
		case LoginType.Qoo:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			Name.text = HotBehaviour.LANG("2082");
			break;
		case LoginType.Email:
		case LoginType.Phone:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			Name.text = UserNameStr;
			break;
		case LoginType.Guest:
			FLogo.SetActive(value: false);
			GLogo.SetActive(value: false);
			ALogo.SetActive(value: false);
			Name.text = string.Format(HotBehaviour.LANG("1960"));
			break;
		default:
			gameObject.SetActive(value: false);
			HideDialog();
			break;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(Group);
	}
}

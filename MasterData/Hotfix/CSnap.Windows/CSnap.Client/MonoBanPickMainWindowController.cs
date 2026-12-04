using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBanPickMainWindowController : UIMonoBase
{
	public GameObject goBg;

	public RawImage rawimgBg;

	public Transform transBanPickPlayerListItem;

	public Transform transBanPickChangeRoleItem;

	public Transform transBanPickChangeSkinItem;

	public GameObject goChatBtn;

	public UIButton btnMicrophone;

	public Image imgMicrophoneIcon;

	public UIButton btnEarPhone;

	public Image imgEarPhonIcon;

	public UIButton btnChannel;

	public UIButton btnAction;

	public UITextMeshPro txtEnter;

	public Transform transBanPickMainTitleItem;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtModeName;

	public UITextMeshPro txtCountdown;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimgBg = GetUIObjectByIndex<RawImage>(2);
		transBanPickPlayerListItem = GetUIObjectByIndex<Transform>(1);
		transBanPickChangeRoleItem = GetUIObjectByIndex<Transform>(18);
		transBanPickChangeSkinItem = GetUIObjectByIndex<Transform>(28);
		goChatBtn = GetUIObjectByIndex<Transform>(34).gameObject;
		btnMicrophone = GetUIObjectByIndex<UIButton>(35);
		imgMicrophoneIcon = GetUIObjectByIndex<Image>(36);
		btnEarPhone = GetUIObjectByIndex<UIButton>(37);
		imgEarPhonIcon = GetUIObjectByIndex<Image>(38);
		btnChannel = GetUIObjectByIndex<UIButton>(39);
		btnAction = GetUIObjectByIndex<UIButton>(41);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Bottom/#btn_Action/Root/#txt_Enter");
		transBanPickMainTitleItem = GetUIObjectByIndex<Transform>(42);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(43);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(44);
		txtModeName = GetUIObjectByIndex<UITextMeshPro>(45);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(46);
	}
}

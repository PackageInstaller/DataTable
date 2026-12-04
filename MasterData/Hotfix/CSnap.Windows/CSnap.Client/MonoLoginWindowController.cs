using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLoginWindowController : UIMonoBase
{
	public UIVideoItem uiVideoItem;

	public UIButton btnLogOut;

	public UIButton btnUserZone;

	public UIButton btnAnnouncement;

	public Transform imgReddot;

	public UIButton btnShow;

	public Image imgIconOpen;

	public Image imgIconClose;

	public Transform grpBtnMenu;

	public UIButton btnAccount;

	public UIButton btnCustomerService;

	public Transform imgCSReddot;

	public UIButton btnDeleteCache;

	public UIButton btnTest;

	public UIButton btnEnter;

	public Transform grpCheck1;

	public UIToggle toggleService;

	public UITextMeshPro txtService;

	public UIButton btnService;

	public UITextMeshPro txtThird;

	public UIButton btnThird;

	public Transform grpCheck3;

	public UIToggle togglePolicy;

	public UITextMeshPro txtPolicy;

	public UIButton btnPolicy;

	public UITextMeshPro txtChildren;

	public UIButton btnChildren;

	public Transform grpCheck2;

	public UIToggle togglePolicyOld;

	public UITextMeshPro txtVerson;

	public UITextMeshPro txtDes;

	public GameObject goContent;

	public UIDropDown dropdownHttpServer;

	public UIButton btnSelectServer;

	public Image imgState;

	public UITextMeshPro txtServer;

	public UITextMeshPro txtServerName;

	public UITMP_Input inputUserId;

	public Transform transMask;

	public UIButton btnCloseMask;

	public UITextMeshPro txtTittle;

	public UIButton btnSDK;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public UIButton btnGuest;

	public UIBlurStatic uiblur;

	public override void RegisterUI()
	{
		base.RegisterUI();
		uiVideoItem = GetUIObjectByIndex<UIVideoItem>(0);
		btnLogOut = GetUIObjectByIndex<UIButton>(1);
		btnUserZone = GetUIObjectByIndex<UIButton>(2);
		btnAnnouncement = GetUIObjectByIndex<UIButton>(3);
		imgReddot = GetUIObjectByIndex<Transform>(4);
		btnShow = GetUIObjectByIndex<UIButton>(5);
		imgIconOpen = GetUIObjectByIndex<Image>(6);
		imgIconClose = GetUIObjectByIndex<Image>(7);
		grpBtnMenu = GetUIObjectByIndex<Transform>(8);
		btnAccount = GetUIObjectByIndex<UIButton>(9);
		btnCustomerService = GetUIObjectByIndex<UIButton>(10);
		imgCSReddot = GetUIObjectByIndex<Transform>(11);
		btnDeleteCache = GetUIObjectByIndex<UIButton>(12);
		btnTest = GetUIObjectByIndex<UIButton>(13);
		btnEnter = GetUIObjectByIndex<UIButton>(14);
		grpCheck1 = GetUIObjectByIndex<Transform>(15);
		toggleService = GetUIObjectByIndex<UIToggle>(16);
		txtService = GetUIObjectByIndex<UITextMeshPro>(17);
		btnService = GetUIObjectByIndex<UIButton>(18);
		txtThird = GetUIObjectByIndex<UITextMeshPro>(19);
		btnThird = GetUIObjectByIndex<UIButton>(20);
		grpCheck3 = GetUIObjectByIndex<Transform>(21);
		togglePolicy = GetUIObjectByIndex<UIToggle>(22);
		txtPolicy = GetUIObjectByIndex<UITextMeshPro>(23);
		btnPolicy = GetUIObjectByIndex<UIButton>(24);
		txtChildren = GetUIObjectByIndex<UITextMeshPro>(25);
		btnChildren = GetUIObjectByIndex<UIButton>(26);
		grpCheck2 = GetUIObjectByIndex<Transform>(27);
		togglePolicyOld = GetUIObjectByIndex<UIToggle>(28);
		txtVerson = GetUIObjectByIndex<UITextMeshPro>(29);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(30);
		goContent = GetUIObjectByIndex<Transform>(31).gameObject;
		dropdownHttpServer = GetUIObjectByIndex<UIDropDown>(32);
		btnSelectServer = GetUIObjectByIndex<UIButton>(33);
		imgState = GetUIObjectByIndex<Image>(34);
		txtServer = GetUIObjectByIndex<UITextMeshPro>(35);
		txtServerName = GetUIObjectByIndex<UITextMeshPro>(36);
		inputUserId = GetUIObjectByIndex<UITMP_Input>(37);
		transMask = GetUIObjectByIndex<Transform>(38);
		btnCloseMask = GetUIObjectByIndex<UIButton>(39);
		txtTittle = GetUIObjectByIndex<UITextMeshPro>(40);
		btnSDK = GetUIObjectByIndex<UIButton>(41);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(42);
		imgIcon = GetUIObjectByIndex<Image>(43);
		btnGuest = GetUIObjectByIndex<UIButton>(44);
		uiblur = GetUIObjectByIndex<UIBlurStatic>(45);
	}
}

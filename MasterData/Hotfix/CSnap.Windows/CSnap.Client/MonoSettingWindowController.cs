using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSettingWindowController : UIMonoBase
{
	public GameObject goComLeftBtnGrpItem;

	public UISelectScrollView scrollLeftTab;

	public GameObject goRoleShow;

	public UITextMeshPro txtDes;

	public Transform imgRoleAll;

	public GameObject goRoleSel;

	public Transform imgRole;

	public Image imgIcon;

	public UIButton btnSwitch;

	public UITextMeshPro txtName;

	public UIToggleEx toggleRole;

	public UIToggleEx toggleCom;

	public Transform contentLayout;

	public Transform transZoneId;

	public UITextMeshPro txtZoneName;

	public UIButton btnJamming;

	public UITextMeshPro txtJamming;

	public UIButton btnJammingDisable;

	public UITextMeshPro txtJammingDisable;

	public UIButton btnSurrenderDisable;

	public UITextMeshPro txtSurrenderDisable;

	public UIButton btnSurrender;

	public UITextMeshPro txtEnter;

	public UIButton btnUse;

	public UIButton btnExit;

	public UITextMeshPro txtExit;

	public UIButton btnDefault;

	public UITextMeshPro txtDefault;

	public ComTitleBar ComTitleBar;

	public Transform transTipsBg;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goComLeftBtnGrpItem = GetUIObjectByIndex<Transform>(0).gameObject;
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(1);
		goRoleShow = GetUIObjectByIndex<Transform>(2).gameObject;
		txtDes = GetUIObjectByIndex<UITextMeshPro>(3);
		imgRoleAll = GetUIObjectByIndex<Transform>(4);
		goRoleSel = GetUIObjectByIndex<Transform>(5).gameObject;
		imgRole = GetUIObjectByIndex<Transform>(6);
		imgIcon = GetUIObjectByIndex<Image>(7);
		btnSwitch = GetUIObjectByIndex<UIButton>(8);
		txtName = GetUIObjectByIndex<UITextMeshPro>(9);
		toggleRole = GetUIObjectByIndex<UIToggleEx>(10);
		toggleCom = GetUIObjectByIndex<UIToggleEx>(11);
		contentLayout = GetUIObjectByIndex<Transform>(12);
		transZoneId = GetUIObjectByIndex<Transform>(13);
		txtZoneName = GetUIObjectByIndex<UITextMeshPro>(14);
		btnJamming = GetUIObjectByIndex<UIButton>(15);
		txtJamming = GetUIObjectByIndex<UITextMeshPro>(16);
		btnJammingDisable = GetUIObjectByIndex<UIButton>(17);
		txtJammingDisable = GetUIObjectByIndex<UITextMeshPro>(18);
		btnSurrenderDisable = GetUIObjectByIndex<UIButton>(19);
		txtSurrenderDisable = GetUIObjectByIndex<UITextMeshPro>(20);
		btnSurrender = GetUIObjectByIndex<UIButton>(21);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(22);
		btnUse = GetUIObjectByIndex<UIButton>(23);
		btnExit = GetUIObjectByIndex<UIButton>(24);
		txtExit = GetUIObjectByIndex<UITextMeshPro>(25);
		btnDefault = GetUIObjectByIndex<UIButton>(26);
		txtDefault = GetUIObjectByIndex<UITextMeshPro>(27);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(28);
		transTipsBg = GetUIObjectByIndex<Transform>(39);
	}
}

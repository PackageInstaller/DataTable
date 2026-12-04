using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRecruitTeamPanelController : UIMonoBase
{
	public UIButton btnMask;

	public UITextMeshPro txtTitleBar;

	public UIDropDown dropdownFilter;

	public UIScrollView scrollList;

	public GameObject goEmpty;

	public UIButton btnUpdate;

	public Image imgUpdateBg;

	public GameObject goUpdateBtnDown;

	public UITextMeshPro txtUpdateNum;

	public UIButton btnPublish;

	public UITextMeshPro txtPublish;

	public UIButton btnStopPublish;

	public UITextMeshPro txtStopPublish;

	public UIButton btnCanNoPublish;

	public UITextMeshPro txtCanNoPublish;

	public UIButton btnQuick;

	public UITextMeshPro txtQuickNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnMask = GetUIObjectByIndex<UIButton>(0);
		txtTitleBar = GetUIObjectByIndex<UITextMeshPro>(1);
		dropdownFilter = GetUIObjectByIndex<UIDropDown>(2);
		scrollList = GetUIObjectByIndex<UIScrollView>(3);
		goEmpty = GetUIObjectByIndex<Transform>(4).gameObject;
		btnUpdate = GetUIObjectByIndex<UIButton>(5);
		imgUpdateBg = GetUIObjectByIndex<Image>(6);
		goUpdateBtnDown = GetUIObjectByIndex<Transform>(7).gameObject;
		txtUpdateNum = GetUIObjectByIndex<UITextMeshPro>(8);
		btnPublish = GetUIObjectByIndex<UIButton>(9);
		txtPublish = GetUIObjectByIndex<UITextMeshPro>(10);
		btnStopPublish = GetUIObjectByIndex<UIButton>(11);
		txtStopPublish = GetUIObjectByIndex<UITextMeshPro>(12);
		btnCanNoPublish = GetUIObjectByIndex<UIButton>(13);
		txtCanNoPublish = GetUIObjectByIndex<UITextMeshPro>(14);
		btnQuick = GetUIObjectByIndex<UIButton>(15);
		txtQuickNum = GetUIObjectByIndex<UITextMeshPro>(16);
	}
}

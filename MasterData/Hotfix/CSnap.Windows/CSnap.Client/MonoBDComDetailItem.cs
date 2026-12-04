using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDComDetailItem : UIMonoBase
{
	public GameObject goModeSkil;

	public Image imgModeIconBg;

	public Image imgModeIcon;

	public GameObject goRoleSkil;

	public Image imgRoleQuality;

	public Image imgRoleIconBg;

	public Image imgRoleIcon;

	public UITextMeshPro txtName;

	public GameObject goType;

	public Image imgTypeBg;

	public UITextMeshPro txtType;

	public GameObject goState;

	public UITextMeshPro txtState;

	public UIList_New listBDTags;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtTips;

	public Image imgRoleHead;

	public UIButton btnDetail;

	public UITextMeshPro txtLevelDes;

	public UITextMeshPro txtLevel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goModeSkil = GetUIObjectByIndex<Transform>(0).gameObject;
		imgModeIconBg = GetUIObjectByIndex<Image>(1);
		imgModeIcon = GetUIObjectByIndex<Image>(2);
		goRoleSkil = GetUIObjectByIndex<Transform>(3).gameObject;
		imgRoleQuality = GetUIObjectByIndex<Image>(4);
		imgRoleIconBg = GetUIObjectByIndex<Image>(5);
		imgRoleIcon = GetUIObjectByIndex<Image>(6);
		txtName = GetUIObjectByIndex<UITextMeshPro>(7);
		goType = GetUIObjectByIndex<Transform>(8).gameObject;
		imgTypeBg = GetUIObjectByIndex<Image>(9);
		txtType = GetUIObjectByIndex<UITextMeshPro>(10);
		goState = GetUIObjectByIndex<Transform>(11).gameObject;
		txtState = GetUIObjectByIndex<UITextMeshPro>(12);
		listBDTags = GetUIObjectByIndex<UIList_New>(13);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(16);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(17);
		imgRoleHead = GetUIObjectByIndex<Image>(18);
		btnDetail = GetUIObjectByIndex<UIButton>(19);
		txtLevelDes = GetUIObjectByIndex<UITextMeshPro>(20);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(21);
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDCompCellItem : UIMonoBase
{
	public Image imgBg;

	public GameObject goSelect;

	public GameObject goModeSkil;

	public Image imgModeIcon;

	public GameObject goRoleSkil;

	public Image imgRoleQuality;

	public Image imgRoleIconBg;

	public Image imgRoleIcon;

	public UIList_New listQualityLevel;

	public UIList_New listBDTag;

	public UITextMeshPro txtName;

	public GameObject goLock;

	public UITextMeshPro txtLevel;

	public GameObject goRoleEquip;

	public Image imgRoleHead;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		goSelect = GetUIObjectByIndex<Transform>(1).gameObject;
		goModeSkil = GetUIObjectByIndex<Transform>(2).gameObject;
		imgModeIcon = GetUIObjectByIndex<Image>(3);
		goRoleSkil = GetUIObjectByIndex<Transform>(4).gameObject;
		imgRoleQuality = GetUIObjectByIndex<Image>(5);
		imgRoleIconBg = GetUIObjectByIndex<Image>(6);
		imgRoleIcon = GetUIObjectByIndex<Image>(7);
		listQualityLevel = GetUIObjectByIndex<UIList_New>(8);
		listBDTag = GetUIObjectByIndex<UIList_New>(11);
		txtName = GetUIObjectByIndex<UITextMeshPro>(14);
		goLock = GetUIObjectByIndex<Transform>(15).gameObject;
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(16);
		goRoleEquip = GetUIObjectByIndex<Transform>(17).gameObject;
		imgRoleHead = GetUIObjectByIndex<Image>(18);
	}
}

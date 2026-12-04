using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultBDDetailCell : UIMonoBase
{
	public UITextMeshPro txtBdName;

	public Transform grpTop;

	public GameObject goRoleBD;

	public Image imgQuality;

	public Image imgQuality2;

	public Image imgRoleBdIcon;

	public GameObject goNormalBD;

	public Transform ComResultBDItem;

	public UIList_New listTag;

	public UITextMeshPro txtDetail;

	public Transform grpNone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtBdName = GetUIObjectByIndex<UITextMeshPro>(0);
		grpTop = GetUIObjectByIndex<Transform>(1);
		goRoleBD = GetUIObjectByIndex<Transform>(2).gameObject;
		imgQuality = GetUIObjectByIndex<Image>(3);
		imgQuality2 = GetUIObjectByIndex<Image>(4);
		imgRoleBdIcon = GetUIObjectByIndex<Image>(5);
		goNormalBD = GetUIObjectByIndex<Transform>(6).gameObject;
		ComResultBDItem = GetUIObjectByIndex<Transform>(7);
		listTag = GetUIObjectByIndex<UIList_New>(12);
		txtDetail = GetUIObjectByIndex<UITextMeshPro>(13);
		grpNone = GetUIObjectByIndex<Transform>(14);
	}
}

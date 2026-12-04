using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDCardDetailPopup : UIMonoBase
{
	public Image imgBgQuality;

	public GameObject goBDCardIconItem;

	public GameObject goRoleBDCardIconItem;

	public UITextMeshPro txtSkilName;

	public Transform contentCd;

	public UITextMeshPro txtCd;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgQuality = GetUIObjectByIndex<Image>(0);
		goBDCardIconItem = GetUIObjectByIndex<Transform>(1).gameObject;
		goRoleBDCardIconItem = GetUIObjectByIndex<Transform>(7).gameObject;
		txtSkilName = GetUIObjectByIndex<UITextMeshPro>(11);
		contentCd = GetUIObjectByIndex<Transform>(12);
		txtCd = GetUIObjectByIndex<UITextMeshPro>(13);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(14);
	}
}

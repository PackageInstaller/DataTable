using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDCardDetailItem : UIMonoBase
{
	public Image imgQuality;

	public GameObject goBDCardIconItem;

	public UITextMeshPro txtSkilName;

	public UIList_New listTag;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgQuality = GetUIObjectByIndex<Image>(0);
		goBDCardIconItem = GetUIObjectByIndex<Transform>(1).gameObject;
		txtSkilName = GetUIObjectByIndex<UITextMeshPro>(7);
		listTag = GetUIObjectByIndex<UIList_New>(8);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}

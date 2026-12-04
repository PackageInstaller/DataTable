using UnityEngine;

namespace CSnap.Client;

public class MonoRoleBDCardDetailItem : UIMonoBase
{
	public GameObject goBDCardIconItem;

	public UITextMeshPro txtType;

	public UITextMeshPro txtSkilName;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBDCardIconItem = GetUIObjectByIndex<Transform>(0).gameObject;
		txtType = GetUIObjectByIndex<UITextMeshPro>(4);
		txtSkilName = GetUIObjectByIndex<UITextMeshPro>(5);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityStoreItem : UIMonoBase
{
	public UITextMeshPro txtName;

	public UITextMeshPro txtStock;

	public Transform transIcon;

	public Transform transPrice;

	public GameObject goSoldOut;

	public UITextMeshPro txtSoldOut;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtStock = GetUIObjectByIndex<UITextMeshPro>(1);
		transIcon = GetUIObjectByIndex<Transform>(2);
		transPrice = GetUIObjectByIndex<Transform>(14);
		goSoldOut = GetUIObjectByIndex<Transform>(20).gameObject;
		txtSoldOut = GetUIObjectByIndex<UITextMeshPro>(21);
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAtrFunctionItem : UIMonoBase
{
	public Transform normalRoot;

	public Image imgAtrIcon1;

	public Transform isOnRoot;

	public Image imgAtrIcon2;

	public UITextMeshPro txtAtrName2;

	public UIButton btnAtr;

	public override void RegisterUI()
	{
		base.RegisterUI();
		normalRoot = GetUIObjectByIndex<Transform>(0);
		imgAtrIcon1 = GetUIObjectByIndex<Image>(1);
		isOnRoot = GetUIObjectByIndex<Transform>(2);
		imgAtrIcon2 = GetUIObjectByIndex<Image>(3);
		txtAtrName2 = GetUIObjectByIndex<UITextMeshPro>(4);
		btnAtr = GetUIObjectByIndex<UIButton>(5);
	}
}

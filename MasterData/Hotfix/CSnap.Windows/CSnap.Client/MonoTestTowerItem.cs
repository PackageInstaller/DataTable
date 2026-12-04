using UnityEngine;

namespace CSnap.Client;

public class MonoTestTowerItem : UIMonoBase
{
	public Transform normalRoot;

	public UITextMeshPro txtIndex1;

	public UITextMeshPro txtTitle1;

	public Transform isOnRoot;

	public UITextMeshPro txtIndex2;

	public UITextMeshPro txtTitle2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		normalRoot = GetUIObjectByIndex<Transform>(0);
		txtIndex1 = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTitle1 = GetUIObjectByIndex<UITextMeshPro>(2);
		txtIndex2 = GetUIObjectByIndex<UITextMeshPro>(3);
		txtTitle2 = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}

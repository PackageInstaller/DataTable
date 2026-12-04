using UnityEngine;

namespace CSnap.Client;

public class MonoTogSelTab : UIMonoBase
{
	public Transform normalRoot;

	public UITextMeshPro txtTitle1;

	public UITextMeshPro txtDateMonth1;

	public UITextMeshPro txtDateDay1;

	public Transform isOnRoot;

	public UITextMeshPro txtTitle2;

	public UITextMeshPro txtDateMonth2;

	public UITextMeshPro txtDateDay2;

	public Transform contentRedPot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		normalRoot = GetUIObjectByIndex<Transform>(0);
		txtTitle1 = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDateMonth1 = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDateDay1 = GetUIObjectByIndex<UITextMeshPro>(3);
		isOnRoot = GetUIObjectByIndex<Transform>(4);
		txtTitle2 = GetUIObjectByIndex<UITextMeshPro>(5);
		txtDateMonth2 = GetUIObjectByIndex<UITextMeshPro>(6);
		txtDateDay2 = GetUIObjectByIndex<UITextMeshPro>(7);
		contentRedPot = GetUIObjectByIndex<Transform>(8);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoHUDBuildDeckCardItem : UIMonoBase
{
	public GameObject goRoot;

	public GameObject goNormal;

	public UITextMeshPro txtCardName;

	public UITextMeshPro txtDes;

	public GameObject goDetail;

	public UITextMeshPro txtCardNameDetail;

	public UITextMeshPro txtDesDetail;

	public GameObject goLossFunc;

	public GameObject goEmpty;

	public GameObject goLock;

	public GameObject goActive;

	public Transform transTag;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goRoot = GetUIObjectByIndex<Transform>(0).gameObject;
		goNormal = GetUIObjectByIndex<Transform>(1).gameObject;
		txtCardName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(4);
		goDetail = GetUIObjectByIndex<Transform>(5).gameObject;
		txtCardNameDetail = GetUIObjectByIndex<UITextMeshPro>(6);
		txtDesDetail = GetUIObjectByIndex<UITextMeshPro>(7);
		goLossFunc = GetUIObjectByIndex<Transform>(8).gameObject;
		goEmpty = GetUIObjectByIndex<Transform>(9).gameObject;
		goLock = GetUIObjectByIndex<Transform>(10).gameObject;
		goActive = GetUIObjectByIndex<Transform>(11).gameObject;
		transTag = GetUIObjectByIndex<Transform>(12);
	}
}

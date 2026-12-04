using UnityEngine;

namespace CSnap.Client;

public class MonoLongTaskItem : UIMonoBase
{
	public UITextMeshPro txtDes;

	public UITextMeshPro txtProgress;

	public GameObject goComItem;

	public Transform ComItem;

	public GameObject goReceived;

	public GameObject goRecive;

	public UIButton btnReceive;

	public UITextMeshPro txtEnter;

	public GameObject goGoto;

	public UIButton btnGoto;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDes = GetUIObjectByIndex<UITextMeshPro>(0);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(1);
		goComItem = GetUIObjectByIndex<Transform>(2).gameObject;
		ComItem = GetUIObjectByIndex<Transform>(3);
		goReceived = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_Received").gameObject;
		goRecive = GetUIObjectByIndex<Transform>(18).gameObject;
		btnReceive = GetUIObjectByIndex<UIButton>(19);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(20);
		goGoto = GetUIObjectByIndex<Transform>(21).gameObject;
		btnGoto = GetUIObjectByIndex<UIButton>(22);
	}
}

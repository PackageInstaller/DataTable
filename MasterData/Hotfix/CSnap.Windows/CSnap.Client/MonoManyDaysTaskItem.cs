using UnityEngine;

namespace CSnap.Client;

public class MonoManyDaysTaskItem : UIMonoBase
{
	public UITextMeshPro txtScore;

	public Transform grpTextLayout;

	public UITextMeshPro txtDes;

	public UITextMeshPro txtProgress;

	public UIButton btnTaskHint;

	public Transform transComItem;

	public UIButton btnGoto;

	public UITextMeshPro txtEnter;

	public UIButton btnReceive;

	public GameObject goReceived;

	public GameObject goLock;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtScore = GetUIObjectByIndex<UITextMeshPro>(0);
		grpTextLayout = GetUIObjectByIndex<Transform>(1);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(2);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(3);
		btnTaskHint = GetUIObjectByIndex<UIButton>(4);
		transComItem = GetUIObjectByIndex<Transform>(5);
		btnGoto = GetUIObjectByIndex<UIButton>(23);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(24);
		btnReceive = GetUIObjectByIndex<UIButton>(25);
		goReceived = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_Received").gameObject;
		goLock = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_Lock").gameObject;
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityOpTaskCellItem : UIMonoBase
{
	public GameObject goNormal;

	public UITextMeshPro txtNormalProgress;

	public UIButton btnGo;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtTask;

	public GameObject goDone;

	public UITextMeshPro txtDoneProgress;

	public UITextMeshPro txtTaskDone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtNormalProgress = GetUIObjectByIndex<UITextMeshPro>(1);
		btnGo = GetUIObjectByIndex<UIButton>(2);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(3);
		txtTask = GetUIObjectByIndex<UITextMeshPro>(4);
		goDone = GetUIObjectByIndex<Transform>(5).gameObject;
		txtDoneProgress = GetUIObjectByIndex<UITextMeshPro>(6);
		txtTaskDone = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}

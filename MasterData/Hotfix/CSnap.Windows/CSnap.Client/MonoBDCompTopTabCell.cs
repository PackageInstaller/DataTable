using UnityEngine;

namespace CSnap.Client;

public class MonoBDCompTopTabCell : UIMonoBase
{
	public GameObject goRootNormal;

	public UITextMeshPro txtName;

	public GameObject goRootOn;

	public UITextMeshPro txtNameOn;

	public GameObject goLine;

	public Transform transReddot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goRootNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
		goRootOn = GetUIObjectByIndex<Transform>(2).gameObject;
		txtNameOn = GetUIObjectByIndex<UITextMeshPro>(3);
		goLine = GetUIObjectByIndex<Transform>(4).gameObject;
		transReddot = GetUIObjectByIndex<Transform>(5);
	}
}

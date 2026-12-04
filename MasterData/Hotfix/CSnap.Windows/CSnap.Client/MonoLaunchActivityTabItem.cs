using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityTabItem : UIMonoBase
{
	public UITextMeshPro txtEnter;

	public UITextMeshPro txtStage;

	public GameObject goCompleted;

	public GameObject goRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(0);
		txtStage = GetUIObjectByIndex<UITextMeshPro>(1);
		goCompleted = GetUIObjectByIndex<Transform>(2).gameObject;
		goRedDot = GetUIObjectByIndex<Transform>(3).gameObject;
	}
}

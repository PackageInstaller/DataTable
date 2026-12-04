using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectButtonItem : UIMonoBase
{
	public GameObject goNormal;

	public UITextMeshPro txtProgress;

	public GameObject goSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(1);
		goSelect = GetUIObjectByIndex<Transform>(2).gameObject;
	}
}

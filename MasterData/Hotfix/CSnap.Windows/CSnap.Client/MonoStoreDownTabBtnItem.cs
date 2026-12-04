using UnityEngine;

namespace CSnap.Client;

public class MonoStoreDownTabBtnItem : UIMonoBase
{
	public GameObject goLine;

	public UITextMeshPro txtTabName;

	public Transform transRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		transRedDot = GetUIObjectByIndex<Transform>(2);
	}
}

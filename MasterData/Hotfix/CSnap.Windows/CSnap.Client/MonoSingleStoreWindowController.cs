using UnityEngine;

namespace CSnap.Client;

public class MonoSingleStoreWindowController : UIMonoBase
{
	public Transform transStore2View;

	public UITextMeshPro txtTitle;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transStore2View = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(9);
		transResource = GetUIObjectByIndex<Transform>(10);
	}
}

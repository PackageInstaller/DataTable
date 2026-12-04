using UnityEngine;

namespace CSnap.Client;

public class MonoSimpleTabItem : UIMonoBase
{
	public GameObject goSelected;

	public UITextMeshPro txtTabName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelected = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoTotalRechargeCellItem : UIMonoBase
{
	public Transform ComItem;

	public UITextMeshPro txtValueReach;

	public UITextMeshPro txtValueUnReach;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComItem = GetUIObjectByIndex<Transform>(0);
		txtValueReach = GetUIObjectByIndex<UITextMeshPro>(16);
		txtValueUnReach = GetUIObjectByIndex<UITextMeshPro>(17);
	}
}

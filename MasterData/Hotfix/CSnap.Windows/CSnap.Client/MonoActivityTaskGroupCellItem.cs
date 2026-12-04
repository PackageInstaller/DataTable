using UnityEngine;

namespace CSnap.Client;

public class MonoActivityTaskGroupCellItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTabNameNoSel;

	public GameObject goRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(1);
		goRedDot = GetUIObjectByIndex<Transform>(2).gameObject;
	}
}

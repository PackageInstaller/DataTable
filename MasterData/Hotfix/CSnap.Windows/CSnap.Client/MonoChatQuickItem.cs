using UnityEngine;

namespace CSnap.Client;

public class MonoChatQuickItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public GameObject goLine;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		goLine = GetUIObjectByIndex<Transform>(1).gameObject;
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoManyDaysTaskAwardItem : UIMonoBase
{
	public Transform ComItem;

	public GameObject goReceive;

	public Transform transRedDot;

	public GameObject goIncomplete;

	public UITextMeshPro txtValueUnReach;

	public GameObject goCompleted;

	public UITextMeshPro txtValueReach;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComItem = GetUIObjectByIndex<Transform>(0);
		goReceive = GetUIObjectByIndex<Transform>(16).gameObject;
		transRedDot = GetUIObjectByIndex<Transform>(17);
		goIncomplete = GetUIObjectByIndex<Transform>(18).gameObject;
		txtValueUnReach = GetUIObjectByIndex<UITextMeshPro>(19);
		goCompleted = GetUIObjectByIndex<Transform>(20).gameObject;
		txtValueReach = GetUIObjectByIndex<UITextMeshPro>(21);
	}
}

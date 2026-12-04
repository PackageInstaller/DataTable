using UnityEngine;

namespace CSnap.Client;

public class MonoResultInfoBDCardItem : UIMonoBase
{
	public GameObject goNone;

	public Transform BuildDeckCardIconItem;

	public GameObject goSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNone = GetUIObjectByIndex<Transform>(0).gameObject;
		BuildDeckCardIconItem = GetUIObjectByIndex<Transform>(1);
		goSelect = GetUIObjectByIndex<Transform>(3).gameObject;
	}
}

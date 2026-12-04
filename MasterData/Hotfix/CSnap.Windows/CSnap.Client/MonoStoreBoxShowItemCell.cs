using UnityEngine;

namespace CSnap.Client;

public class MonoStoreBoxShowItemCell : UIMonoBase
{
	public Transform ComItem;

	public GameObject goOwned;

	public GameObject goFree;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComItem = GetUIObjectByIndex<Transform>(0);
		goOwned = GetUIObjectByIndex<Transform>(15).gameObject;
		goFree = GetUIObjectByIndex<Transform>(16).gameObject;
	}
}

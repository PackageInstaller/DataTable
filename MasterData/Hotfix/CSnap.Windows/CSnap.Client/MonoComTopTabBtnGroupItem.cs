using UnityEngine;

namespace CSnap.Client;

public class MonoComTopTabBtnGroupItem : UIMonoBase
{
	public GameObject goLine;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
	}
}

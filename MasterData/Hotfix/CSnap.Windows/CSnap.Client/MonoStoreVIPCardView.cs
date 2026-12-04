using UnityEngine;

namespace CSnap.Client;

public class MonoStoreVIPCardView : UIMonoBase
{
	public Transform transWeek;

	public Transform transMoon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transWeek = GetUIObjectByIndex<Transform>(0);
		transMoon = GetUIObjectByIndex<Transform>(13);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoAssetShowItem : UIMonoBase
{
	public Transform SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SubpackageProgress = GetUIObjectByIndex<Transform>(0);
	}
}

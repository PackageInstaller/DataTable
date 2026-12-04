using UnityEngine;

namespace CSnap.Client;

public class MonoLotteryCapsuleToysItem_Gacha : UIMonoBase
{
	public GameObject goFxW;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goFxW = GetUIObjectByIndex<Transform>(0).gameObject;
	}
}

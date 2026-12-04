using UnityEngine;

namespace CSnap.Client;

public class MonoSkinColorLargeItem : UIMonoBase
{
	public GameObject goSkinColorBaseItem;

	public GameObject goGrpSel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSkinColorBaseItem = GetUIObjectByIndex<Transform>(0).gameObject;
		goGrpSel = GetUIObjectByIndex<Transform>(8).gameObject;
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBackpackWarehouseItem : UIMonoBase
{
	public Image imgBg;

	public Transform transItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		transItem = GetUIObjectByIndex<Transform>(1);
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsCircleItem : UIMonoBase
{
	public Image imgIcon;

	public GameObject goLocked;

	public Image imgSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		goLocked = GetUIObjectByIndex<Transform>(1).gameObject;
		imgSelect = GetUIObjectByIndex<Image>(2);
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectGiveListItem : UIMonoBase
{
	public UIButton btnRaycast;

	public GameObject goSelect;

	public Image imgBg;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnRaycast = GetUIObjectByIndex<UIButton>(0);
		goSelect = GetUIObjectByIndex<Transform>(1).gameObject;
		imgBg = GetUIObjectByIndex<Image>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
	}
}

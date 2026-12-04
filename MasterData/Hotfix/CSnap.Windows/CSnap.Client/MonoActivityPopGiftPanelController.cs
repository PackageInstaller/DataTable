using UnityEngine;

namespace CSnap.Client;

public class MonoActivityPopGiftPanelController : UIMonoBase
{
	public Transform transGiftCont;

	public UIButton btnClose;

	public GameObject goGiftTab;

	public UISelectScrollView scrollList;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transGiftCont = GetUIObjectByIndex<Transform>(0);
		btnClose = GetUIObjectByIndex<UIButton>(1);
		goGiftTab = GetUIObjectByIndex<Transform>(2).gameObject;
		scrollList = GetUIObjectByIndex<UISelectScrollView>(3);
		transResource = GetUIObjectByIndex<Transform>(4);
	}
}

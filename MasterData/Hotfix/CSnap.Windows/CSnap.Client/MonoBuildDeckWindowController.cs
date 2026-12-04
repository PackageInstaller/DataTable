using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBuildDeckWindowController : UIMonoBase
{
	public Button btnClose;

	public Transform ListBDSoltList;

	public UIScrollView scrollBDList;

	public Transform btnSwitchOn;

	public UIButton btnLeft;

	public UIButton btnRight;

	public UIScrollView scrollBDBagList;

	public Transform grpShowUninstall;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<Button>(0);
		ListBDSoltList = GetUIObjectByIndex<Transform>(1);
		scrollBDList = GetUIObjectByIndex<UIScrollView>(14);
		btnSwitchOn = GetUIObjectByIndex<Transform>(15);
		btnLeft = GetUIObjectByIndex<UIButton>(16);
		btnRight = GetUIObjectByIndex<UIButton>(17);
		scrollBDBagList = GetUIObjectByIndex<UIScrollView>(18);
		grpShowUninstall = GetUIObjectByIndex<Transform>(19);
	}
}

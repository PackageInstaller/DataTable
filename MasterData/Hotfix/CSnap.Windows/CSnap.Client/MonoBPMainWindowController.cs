using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPMainWindowController : UIMonoBase
{
	public GameObject goBg;

	public RawImage rawimgBg;

	public Transform transBPTopTabItem;

	public UISelectScrollView scrollTopTab;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimgBg = GetUIObjectByIndex<RawImage>(1);
		transBPTopTabItem = GetUIObjectByIndex<Transform>(2);
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(3);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(4);
	}
}

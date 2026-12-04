using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreWindowController : UIMonoBase
{
	public RawImage rawimgBg;

	public Transform transBgPrefab;

	public GameObject goTopTab;

	public UISelectScrollView scrollTopTab;

	public GameObject goContentMain;

	public UISelectScrollView scrollLeftTab;

	public GameObject goScrollExpand;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgBg = GetUIObjectByIndex<RawImage>(0);
		transBgPrefab = GetUIObjectByIndex<Transform>(1);
		goTopTab = GetUIObjectByIndex<Transform>(2).gameObject;
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(3);
		goContentMain = GetUIObjectByIndex<Transform>(4).gameObject;
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(5);
		goScrollExpand = GetUIObjectByIndex<Transform>(6).gameObject;
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(7);
	}
}

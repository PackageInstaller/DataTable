using UnityEngine;

namespace CSnap.Client;

public class MonoUserInfoWindowController : UIMonoBase
{
	public GameObject goBg;

	public GameObject goBg2;

	public UIButton btnBg;

	public ComTitleBar ComTitleBar;

	public GameObject goIndividuation;

	public UISelectScrollView scrollLeftTab;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goBg2 = GetUIObjectByIndex<Transform>(1).gameObject;
		btnBg = GetUIObjectByIndex<UIButton>(2);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(3);
		goIndividuation = GetUIObjectByIndex<Transform>(14).gameObject;
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(15);
	}
}

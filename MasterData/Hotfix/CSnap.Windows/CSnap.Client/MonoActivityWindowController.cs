using UnityEngine;

namespace CSnap.Client;

public class MonoActivityWindowController : UIMonoBase
{
	public Transform transRoot;

	public UISelectScrollView scrollTab;

	public ComTitleBar ComTitleBar;

	public GameObject goGM;

	public UITextMeshPro txtGMInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoot = GetUIObjectByIndex<Transform>(0);
		scrollTab = GetUIObjectByIndex<UISelectScrollView>(1);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(2);
		goGM = GetUIObjectByIndex<Transform>(13).gameObject;
		txtGMInfo = GetUIObjectByIndex<UITextMeshPro>(14);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoBlueBGWindowController : UIMonoBase
{
	public GameObject goBg;

	public UIButton btnBack;

	public UITextMeshPro txtEnter;

	public UIButton btnShare;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		btnBack = GetUIObjectByIndex<UIButton>(1);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(2);
		btnShare = GetUIObjectByIndex<UIButton>(3);
	}
}

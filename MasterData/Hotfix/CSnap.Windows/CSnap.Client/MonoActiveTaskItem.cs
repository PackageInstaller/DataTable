using UnityEngine;

namespace CSnap.Client;

public class MonoActiveTaskItem : UIMonoBase
{
	public GameObject goBg;

	public GameObject goReceive;

	public UIScrollView scrollItem;

	public UITextMeshPro txtTitle;

	public UIButton btnGoto;

	public UITextMeshPro txtProgress;

	public UIButton btnReceive;

	public GameObject goReceived;

	public UITextMeshPro txtReceived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goReceive = GetUIObjectByIndex<Transform>(1).gameObject;
		scrollItem = GetUIObjectByIndex<UIScrollView>(2);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
		btnGoto = GetUIObjectByIndex<UIButton>(4);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(5);
		btnReceive = GetUIObjectByIndex<UIButton>(6);
		goReceived = GetUIObjectByIndex<Transform>(7).gameObject;
		txtReceived = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoActivityLimitedDropPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnHint;

	public UIScrollView scrollReward;

	public UITextMeshPro txtTaskDesc;

	public UITextMeshPro txtProgress;

	public GameObject goComplete;

	public UIButton btnGoto;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		scrollReward = GetUIObjectByIndex<UIScrollView>(3);
		txtTaskDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(5);
		goComplete = GetUIObjectByIndex<Transform>(6).gameObject;
		btnGoto = GetUIObjectByIndex<UIButton>(7);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}

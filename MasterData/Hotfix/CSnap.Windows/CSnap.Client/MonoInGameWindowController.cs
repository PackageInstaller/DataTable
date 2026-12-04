using UnityEngine;

namespace CSnap.Client;

public class MonoInGameWindowController : UIMonoBase
{
	public Transform transNoInGameBg;

	public UIButton btnSetting;

	public UITextMeshPro txtPing;

	public UITextMeshPro txtSpanframe;

	public UITextMeshPro txtFpsframe;

	public UITextMeshPro txtFrame;

	public UITextMeshPro txtPhase;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transNoInGameBg = GetUIObjectByIndex<Transform>(0);
		btnSetting = GetUIObjectByIndex<UIButton>(1);
		txtPing = GetUIObjectByIndex<UITextMeshPro>(2);
		txtSpanframe = GetUIObjectByIndex<UITextMeshPro>(3);
		txtFpsframe = GetUIObjectByIndex<UITextMeshPro>(4);
		txtFrame = GetUIObjectByIndex<UITextMeshPro>(5);
		txtPhase = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}

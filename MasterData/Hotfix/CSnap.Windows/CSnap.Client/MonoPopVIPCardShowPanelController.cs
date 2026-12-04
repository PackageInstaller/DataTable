using UnityEngine;

namespace CSnap.Client;

public class MonoPopVIPCardShowPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnReceive;

	public UITextMeshPro txtWeekDesc;

	public UITextMeshPro txtMoonDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnReceive = GetUIObjectByIndex<UIButton>(1);
		txtWeekDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		txtMoonDesc = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoInteractTipPanelController : UIMonoBase
{
	public Transform content;

	public UITextMeshPro txtTips;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoPoiBossTimePanelController : UIMonoBase
{
	public Transform animContent;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtCountdown;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animContent = GetUIObjectByIndex<Transform>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}

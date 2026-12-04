using UnityEngine;

namespace CSnap.Client;

public class MonoNetReconnectPanelController : UIMonoBase
{
	public Transform transReconnect;

	public UITextMeshPro txtReconnect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transReconnect = GetUIObjectByIndex<Transform>(0);
		txtReconnect = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}

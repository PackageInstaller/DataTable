using UnityEngine;

namespace CSnap.Client;

public class MonoBtnHUDChatPanelController : UIMonoBase
{
	public GameObject goNormal;

	public GameObject goClose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		goClose = GetUIObjectByIndex<Transform>(1).gameObject;
	}
}

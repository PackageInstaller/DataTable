using UnityEngine;

namespace CSnap.Client;

public class MonoPVPKillFeedbackPanelController : UIMonoBase
{
	public Transform Root;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
	}
}

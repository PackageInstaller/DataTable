using UnityEngine;

namespace CSnap.Client;

public class MonoBattleKillFeedbackPanelController : UIMonoBase
{
	public Transform transRoot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoot = GetUIObjectByIndex<Transform>(0);
	}
}

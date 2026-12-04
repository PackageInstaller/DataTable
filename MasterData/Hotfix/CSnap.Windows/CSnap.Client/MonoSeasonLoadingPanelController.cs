using UnityEngine;

namespace CSnap.Client;

public class MonoSeasonLoadingPanelController : UIMonoBase
{
	public Transform grpContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpContent = GetUIObjectByIndex<Transform>(0);
	}
}

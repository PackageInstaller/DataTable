using UnityEngine;

namespace CSnap.Client;

public class MonoMotionBlurPanelController : UIMonoBase
{
	public Transform rawImgBk;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgBk = GetUIObjectByIndex<Transform>(0);
	}
}

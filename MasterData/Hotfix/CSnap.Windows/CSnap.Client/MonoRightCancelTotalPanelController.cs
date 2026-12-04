using UnityEngine;

namespace CSnap.Client;

public class MonoRightCancelTotalPanelController : UIMonoBase
{
	public Transform Root;

	public RectTransform rectCancelSkill;

	public RectTransform rectCharge;

	public RectTransform rectMixAimFire;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		rectCancelSkill = GetUIObjectByIndex<RectTransform>(1);
		rectCharge = GetUIObjectByIndex<RectTransform>(2);
		rectMixAimFire = GetUIObjectByIndex<RectTransform>(3);
	}
}

using UnityEngine;

namespace CSnap.Client;

public class MonoMessageTipsPanelController : UIMonoBase
{
	public GameObject goContent;

	public Transform marqueeTip;

	public Transform tipsLayout;

	public Transform poolRoot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goContent = GetUIObjectByIndex<Transform>(0).gameObject;
		marqueeTip = GetUIObjectByIndex<Transform>(1);
		tipsLayout = GetUIObjectByIndex<Transform>(2);
		poolRoot = GetUIObjectByIndex<Transform>(3);
	}
}

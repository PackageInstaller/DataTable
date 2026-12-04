using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBlockInputAreaTipPanelController : UIMonoBase
{
	public Transform transRoot;

	public Image imgLeftMask;

	public Image imgRightMask;

	public Image imgLeftUpMask;

	public Image imgLeftDownMask;

	public Image imgRightUpMask;

	public Image imgRightDownMask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoot = GetUIObjectByIndex<Transform>(0);
		imgLeftMask = GetUIObjectByIndex<Image>(1);
		imgRightMask = GetUIObjectByIndex<Image>(2);
		imgLeftUpMask = GetUIObjectByIndex<Image>(3);
		imgLeftDownMask = GetUIObjectByIndex<Image>(4);
		imgRightUpMask = GetUIObjectByIndex<Image>(5);
		imgRightDownMask = GetUIObjectByIndex<Image>(6);
	}
}

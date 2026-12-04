using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoJoyStickPanelController : UIMonoBase
{
	public Transform Panel;

	public Transform Range;

	public Image imgRoller;

	public Transform Arrow;

	public UIToggleEx toggleAutoRunArea;

	public Transform transArrow;

	public Transform transStopAutoRun;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Panel = GetUIObjectByIndex<Transform>(0);
		Range = GetUIObjectByIndex<Transform>(1);
		imgRoller = GetUIObjectByIndex<Image>(2);
		Arrow = GetUIObjectByIndex<Transform>(3);
		toggleAutoRunArea = GetUIObjectByIndex<UIToggleEx>(4);
		transArrow = GetUIObjectByIndex<Transform>(5);
		transStopAutoRun = GetUIObjectByIndex<Transform>(6);
	}
}

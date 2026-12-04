using UnityEngine;

namespace CSnap.Client;

public class MonoDynamicPosWindowController : UIMonoBase
{
	public Transform contentLeftUp;

	public Transform contentLeftMid;

	public Transform contentLeftDown;

	public Transform contentMidUp;

	public Transform contentScreenMid;

	public Transform contentMidDown;

	public Transform contentRightUp;

	public Transform contentRightMid;

	public Transform contentRightDown;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentLeftUp = GetUIObjectByIndex<Transform>(0);
		contentLeftMid = GetUIObjectByIndex<Transform>(1);
		contentLeftDown = GetUIObjectByIndex<Transform>(2);
		contentMidUp = GetUIObjectByIndex<Transform>(3);
		contentScreenMid = GetUIObjectByIndex<Transform>(4);
		contentMidDown = GetUIObjectByIndex<Transform>(5);
		contentRightUp = GetUIObjectByIndex<Transform>(6);
		contentRightMid = GetUIObjectByIndex<Transform>(7);
		contentRightDown = GetUIObjectByIndex<Transform>(8);
	}
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoShowBuffInfoPanelController : UIMonoBase
{
	public Transform transMirrorCenter;

	public Transform transOffsetCenter;

	public Transform transType0;

	public Image imgType0Fill;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transMirrorCenter = GetUIObjectByIndex<Transform>(0);
		transOffsetCenter = GetUIObjectByIndex<Transform>(1);
		transType0 = GetUIObjectByIndex<Transform>(2);
		imgType0Fill = GetUIObjectByIndex<Image>(3);
	}
}

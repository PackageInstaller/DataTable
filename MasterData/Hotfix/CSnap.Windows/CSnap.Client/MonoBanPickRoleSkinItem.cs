using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBanPickRoleSkinItem : UIMonoBase
{
	public GameObject goSelect;

	public RawImage rawImgIcon;

	public Image imgQuality;

	public GameObject goLock;

	public GameObject goTrial;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelect = GetUIObjectByIndex<Transform>(0).gameObject;
		rawImgIcon = GetUIObjectByIndex<RawImage>(1);
		imgQuality = GetUIObjectByIndex<Image>(2);
		goLock = GetUIObjectByIndex<Transform>(3).gameObject;
		goTrial = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}

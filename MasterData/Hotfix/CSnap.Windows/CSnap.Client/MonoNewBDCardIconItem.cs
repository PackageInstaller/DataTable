using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewBDCardIconItem : UIMonoBase
{
	public Transform Root;

	public Image imgBgQuality;

	public Image imgIcon;

	public Image imgDisable;

	public GameObject goHighlight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		imgBgQuality = GetUIObjectByIndex<Image>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		imgDisable = GetUIObjectByIndex<Image>(3);
		goHighlight = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}

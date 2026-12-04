using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLeftFirePanelController : UIMonoBase
{
	public Image imgBgPress;

	public Image imgIcon;

	public Transform Cast;

	public Image imgForbiden;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgPress = GetUIObjectByIndex<Image>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		Cast = GetUIObjectByIndex<Transform>(2);
		imgForbiden = GetUIObjectByIndex<Image>(3);
	}
}

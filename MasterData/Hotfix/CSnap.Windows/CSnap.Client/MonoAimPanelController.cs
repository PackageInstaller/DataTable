using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAimPanelController : UIMonoBase
{
	public Animation animation;

	public Image imgOpenIcon;

	public Image imgForbiden;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animation = GetUIObjectByIndex<Animation>(0);
		imgOpenIcon = GetUIObjectByIndex<Image>(1);
		imgForbiden = GetUIObjectByIndex<Image>(2);
	}
}

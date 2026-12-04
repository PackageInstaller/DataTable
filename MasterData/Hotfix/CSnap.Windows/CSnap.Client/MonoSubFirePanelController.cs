using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSubFirePanelController : UIMonoBase
{
	public Image imgBgPress;

	public Image imgIcon;

	public Image imgForbiden;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgPress = GetUIObjectByIndex<Image>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		imgForbiden = GetUIObjectByIndex<Image>(2);
	}
}

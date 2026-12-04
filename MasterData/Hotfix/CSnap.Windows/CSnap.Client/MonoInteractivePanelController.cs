using UnityEngine.UI;

namespace CSnap.Client;

public class MonoInteractivePanelController : UIMonoBase
{
	public Image imgInteractiveIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgInteractiveIcon = GetUIObjectByIndex<Image>(0);
	}
}

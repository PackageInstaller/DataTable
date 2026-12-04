using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel : UIMonoBase
{
	public Image imgcrosshairup;

	public Image imgcrosshairdown;

	public Image imgcrosshairleft;

	public Image imgcrosshairright;

	public Image imgpoint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgcrosshairup = GetUIObjectByIndex<Image>(0);
		imgcrosshairdown = GetUIObjectByIndex<Image>(1);
		imgcrosshairleft = GetUIObjectByIndex<Image>(2);
		imgcrosshairright = GetUIObjectByIndex<Image>(3);
		imgpoint = GetUIObjectByIndex<Image>(4);
	}
}

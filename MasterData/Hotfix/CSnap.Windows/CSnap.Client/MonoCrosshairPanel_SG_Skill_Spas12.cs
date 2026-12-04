using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SG_Skill_Spas12 : UIMonoBase
{
	public Image imgRingBg;

	public Image imgRing;

	public UITextMeshPro txtCountDown;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRingBg = GetUIObjectByIndex<Image>(0);
		imgRing = GetUIObjectByIndex<Image>(1);
		txtCountDown = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}

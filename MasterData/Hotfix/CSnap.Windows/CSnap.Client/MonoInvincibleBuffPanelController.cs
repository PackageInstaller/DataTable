using UnityEngine.UI;

namespace CSnap.Client;

public class MonoInvincibleBuffPanelController : UIMonoBase
{
	public UITextMeshPro txtLeftTime;

	public Image imgSliderProcess;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtLeftTime = GetUIObjectByIndex<UITextMeshPro>(0);
		imgSliderProcess = GetUIObjectByIndex<Image>(1);
	}
}

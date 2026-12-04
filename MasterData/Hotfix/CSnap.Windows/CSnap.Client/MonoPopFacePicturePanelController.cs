using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPopFacePicturePanelController : UIMonoBase
{
	public RawImage rawimgFaceImage;

	public UIButton btnGoto;

	public UIToggle toggleSkip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgFaceImage = GetUIObjectByIndex<RawImage>(0);
		btnGoto = GetUIObjectByIndex<UIButton>(1);
		toggleSkip = GetUIObjectByIndex<UIToggle>(2);
	}
}

using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPlayerHudItem2D : UIMonoBase
{
	public Image imgSlider;

	public Image imgHPSlider;

	public Image imgHPShadow;

	public Image imgARSlider;

	public Image imgARShadow;

	public UITextMeshPro txtNum;

	public UITextMeshPro txtPercent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgSlider = GetUIObjectByIndex<Image>(0);
		imgHPSlider = GetUIObjectByIndex<Image>(1);
		imgHPShadow = GetUIObjectByIndex<Image>(2);
		imgARSlider = GetUIObjectByIndex<Image>(3);
		imgARShadow = GetUIObjectByIndex<Image>(4);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(5);
		txtPercent = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}

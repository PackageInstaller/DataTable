using UnityEngine.UI;

namespace CSnap.Client;

public class MonoObstacleItemInfoPanelController : UIMonoBase
{
	public Image imgIcon;

	public Image imgHPARShadow;

	public Image imgARSlider;

	public Image imgHpSlider;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		imgHPARShadow = GetUIObjectByIndex<Image>(1);
		imgARSlider = GetUIObjectByIndex<Image>(2);
		imgHpSlider = GetUIObjectByIndex<Image>(3);
	}
}

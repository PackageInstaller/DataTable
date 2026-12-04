using UnityEngine.UI;

namespace CSnap.Client;

public class MonoOverheatBarPanel : UIMonoBase
{
	public Slider sliderOverheatBarLeft;

	public Slider sliderOverheatBarRight;

	public Image imgFillLeft;

	public Image imgFillRight;

	public override void RegisterUI()
	{
		sliderOverheatBarLeft = GetUIObjectByIndex<Slider>(0);
	}
}

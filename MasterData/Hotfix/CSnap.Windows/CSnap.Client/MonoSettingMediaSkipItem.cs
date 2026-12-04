namespace CSnap.Client;

public class MonoSettingMediaSkipItem : UIMonoBase
{
	public UIButton btnButtonDC;

	public UIButton btnButtonFB;

	public UIButton btnButtonX;

	public UIButton btnButtonYT;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnButtonDC = GetUIObjectByIndex<UIButton>(0);
		btnButtonFB = GetUIObjectByIndex<UIButton>(1);
		btnButtonX = GetUIObjectByIndex<UIButton>(2);
		btnButtonYT = GetUIObjectByIndex<UIButton>(3);
	}
}

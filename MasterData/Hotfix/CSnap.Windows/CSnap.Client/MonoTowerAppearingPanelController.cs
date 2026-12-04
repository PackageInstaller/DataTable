namespace CSnap.Client;

public class MonoTowerAppearingPanelController : UIMonoBase
{
	public UITextMeshPro txtMapName;

	public UITextMeshPro txtDes;

	public UITextMeshPro txtWeather;

	public UITextMeshPro txtWeatherDes;

	public UITextMeshPro txtEffect;

	public UITextMeshPro txtEffectDes;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
		txtWeather = GetUIObjectByIndex<UITextMeshPro>(2);
		txtWeatherDes = GetUIObjectByIndex<UITextMeshPro>(3);
		txtEffect = GetUIObjectByIndex<UITextMeshPro>(4);
		txtEffectDes = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}

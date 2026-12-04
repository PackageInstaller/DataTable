namespace CSnap.Client;

public class MonoWaterMarkTextPanel : UIMonoBase
{
	public UITextMeshPro txtPointerOver;

	public UITextMeshPro txtFPS;

	public UITextMeshPro txtDevice;

	public UITextMeshPro txtGraphicQuality;

	public UITextMeshPro txtUID;

	public UIButton btnDebug;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtPointerOver = GetUIObjectByIndex<UITextMeshPro>(0);
		txtFPS = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDevice = GetUIObjectByIndex<UITextMeshPro>(2);
		txtGraphicQuality = GetUIObjectByIndex<UITextMeshPro>(3);
		txtUID = GetUIObjectByIndex<UITextMeshPro>(4);
		btnDebug = GetUIObjectByIndex<UIButton>(5);
	}
}

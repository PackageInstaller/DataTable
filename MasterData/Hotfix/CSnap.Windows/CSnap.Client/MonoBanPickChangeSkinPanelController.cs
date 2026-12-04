namespace CSnap.Client;

public class MonoBanPickChangeSkinPanelController : UIMonoBase
{
	public UIButton btnAction;

	public UITextMeshPro txtEnter;

	public UIScrollView scrollSkinList;

	public UIScrollView scrollColorList;

	public UITextMeshPro txtSkinName;

	public UIToggleEx toggleSwitchSkinList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnAction = GetUIObjectByIndex<UIButton>(0);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(1);
		scrollSkinList = GetUIObjectByIndex<UIScrollView>(2);
		scrollColorList = GetUIObjectByIndex<UIScrollView>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(4);
		toggleSwitchSkinList = GetUIObjectByIndex<UIToggleEx>(5);
	}
}

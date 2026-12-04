namespace CSnap.Client;

public class MonoBDEntryWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UIButton btnRoleCore;

	public UITextMeshPro txtRoleCore;

	public UIButton btnNmlCore;

	public UITextMeshPro txtNmlCore;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		btnRoleCore = GetUIObjectByIndex<UIButton>(11);
		txtRoleCore = GetUIObjectByIndex<UITextMeshPro>(12);
		btnNmlCore = GetUIObjectByIndex<UIButton>(13);
		txtNmlCore = GetUIObjectByIndex<UITextMeshPro>(14);
	}
}

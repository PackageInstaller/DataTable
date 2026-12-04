using TMPro;

namespace CSnap.Client;

public class MonoLoginNameWindowController : UIMonoBase
{
	public UITMP_Input inputSignature;

	public TextMeshProUGUI txtName;

	public UIButton btnRandom;

	public UIButton btnEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		inputSignature = GetUIObjectByIndex<UITMP_Input>(0);
		txtName = GetUIObjectByIndex<TextMeshProUGUI>(1);
		btnRandom = GetUIObjectByIndex<UIButton>(2);
		btnEnter = GetUIObjectByIndex<UIButton>(3);
	}
}

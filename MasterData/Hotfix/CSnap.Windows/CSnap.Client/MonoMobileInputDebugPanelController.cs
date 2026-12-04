using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMobileInputDebugPanelController : UIMonoBase
{
	public UITextMeshPro txtPlayerState;

	public Image imgMoveButton;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtPlayerState = GetUIObjectByIndex<UITextMeshPro>(0);
		imgMoveButton = GetUIObjectByIndex<Image>(1);
	}
}

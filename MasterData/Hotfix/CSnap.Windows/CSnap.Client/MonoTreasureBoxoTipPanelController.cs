using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTreasureBoxoTipPanelController : UIMonoBase
{
	public Image imgIcon;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}

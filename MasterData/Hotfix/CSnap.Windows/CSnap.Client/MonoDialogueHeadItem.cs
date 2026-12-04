using UnityEngine.UI;

namespace CSnap.Client;

public class MonoDialogueHeadItem : UIMonoBase
{
	public Image imgTx;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgTx = GetUIObjectByIndex<Image>(0);
	}
}

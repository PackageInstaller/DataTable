using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBuildDeckCardIconItem : UIMonoBase
{
	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
	}
}

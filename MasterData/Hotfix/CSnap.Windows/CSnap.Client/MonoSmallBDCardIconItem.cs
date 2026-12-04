using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSmallBDCardIconItem : UIMonoBase
{
	public Image imgIcon;

	public Image imgCd;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		imgCd = GetUIObjectByIndex<Image>(1);
	}
}

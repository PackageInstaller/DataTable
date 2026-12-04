using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldLeftImageItem : UIMonoBase
{
	public RawImage rawImgMascot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgMascot = GetUIObjectByIndex<RawImage>(0);
	}
}

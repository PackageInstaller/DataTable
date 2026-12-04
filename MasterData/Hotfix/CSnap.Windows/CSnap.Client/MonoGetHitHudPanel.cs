using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGetHitHudPanel : UIMonoBase
{
	public RawImage imgvignette;

	public override void RegisterUI()
	{
		imgvignette = GetUIObjectByIndex<RawImage>(0);
	}
}

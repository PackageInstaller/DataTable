using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRTRawImageItem : UIMonoBase
{
	public RawImage rawimgRT;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgRT = GetUIObjectByIndex<RawImage>(0);
	}
}

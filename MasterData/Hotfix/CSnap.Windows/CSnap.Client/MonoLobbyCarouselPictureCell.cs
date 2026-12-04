using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyCarouselPictureCell : UIMonoBase
{
	public RawImage rawimgPic;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgPic = GetUIObjectByIndex<RawImage>(0);
	}
}

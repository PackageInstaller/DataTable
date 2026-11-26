using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageCustomClothesParams : UIOptions
{
	public int clothingId;

	public Action onClose;

	public bool isPreviewMode;

	public override void OnReset()
	{
		base.OnReset();
		isPreviewMode = false;
		clothingId = 0;
	}
}

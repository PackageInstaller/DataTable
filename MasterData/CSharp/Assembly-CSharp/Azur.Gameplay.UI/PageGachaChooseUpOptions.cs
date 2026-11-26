using System;

namespace Azur.Gameplay.UI;

public class PageGachaChooseUpOptions : UIOptions
{
	public GachaPoolItem gachaPoolItem;

	public Action onCloseCallback;

	public override void OnReset()
	{
		base.OnReset();
		gachaPoolItem = null;
		onCloseCallback = null;
	}
}

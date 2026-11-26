using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageFailureEntrustParams : UIOptions
{
	public Action restartCallback;

	public bool showJumpParent = true;

	public override void OnReset()
	{
		restartCallback = null;
		showJumpParent = true;
	}
}

using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePopperPartyPreStartInfo : UIOptions
{
	public Action CloseCall;

	public override void OnReset()
	{
		base.OnReset();
		CloseCall = null;
	}
}

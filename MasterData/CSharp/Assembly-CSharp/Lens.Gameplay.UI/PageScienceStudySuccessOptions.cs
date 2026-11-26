using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageScienceStudySuccessOptions : UIOptions
{
	public int techTreeId;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		techTreeId = 0;
		callback = null;
	}
}

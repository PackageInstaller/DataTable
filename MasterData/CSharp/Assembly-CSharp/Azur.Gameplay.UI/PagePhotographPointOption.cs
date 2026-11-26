using System;
using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PagePhotographPointOption : PagePhotographOption
{
	public int playableId;

	public List<int> indexIds = new List<int>();

	public Action<bool> photoCallback;

	public override void OnReset()
	{
		base.OnReset();
		playableId = 0;
		indexIds.Clear();
		photoCallback = null;
	}
}

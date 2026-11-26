using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PageTaskOptions : UIOptions
{
	public int taskId = -1;

	public int tabId = -1;

	public List<int> jumpParams = new List<int>();

	public override void OnReset()
	{
		base.OnReset();
		taskId = -1;
		tabId = -1;
		jumpParams.Clear();
	}
}

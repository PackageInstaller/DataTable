using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class StoryEventArgs : BaseEventArgs
{
	public List<int> entityList = new List<int>();

	public override void OnReset()
	{
		entityList.Clear();
		base.OnReset();
	}
}

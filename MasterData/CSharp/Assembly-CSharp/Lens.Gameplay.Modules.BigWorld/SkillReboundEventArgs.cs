using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillReboundEventArgs : BaseEventArgs
{
	public List<int> skillTag;

	public override void OnReset()
	{
		base.OnReset();
		skillTag = null;
	}
}

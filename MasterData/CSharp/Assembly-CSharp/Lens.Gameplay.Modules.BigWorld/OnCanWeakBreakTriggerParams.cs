using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class OnCanWeakBreakTriggerParams : BaseTriggerParams
{
	public List<ClassHandler<AliveEntity>> entities = new List<ClassHandler<AliveEntity>>();

	public override void OnReset()
	{
		base.OnReset();
		entities.Clear();
	}
}

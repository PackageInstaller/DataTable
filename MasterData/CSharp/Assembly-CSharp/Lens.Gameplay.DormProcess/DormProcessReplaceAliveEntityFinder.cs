using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public abstract class DormProcessReplaceAliveEntityFinder
{
	public abstract EntityHandle GetReplaceTargetEntity();
}

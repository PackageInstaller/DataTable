using System;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

[Obsolete("This is no longer used nor required")]
public interface ISubTasksContainer
{
	Task[] GetSubTasks();
}

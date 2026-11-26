using System;
using System.Collections.Generic;

namespace Lens.Gameplay.BehaviorTree;

public interface IBehaviorTree
{
	bool Enabled { get; set; }

	object Owner { get; }

	int LastUpdateFrame { get; }

	List<ITask> Tasks { get; }

	void SetOwner(object owner);

	void Update();

	void AddOnTaskExecuteHandler(Action<ITask> action);

	void ClearOnTaskExecuteHandler();
}

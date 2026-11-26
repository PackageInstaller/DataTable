using System;

namespace Azur.Gameplay.Task;

internal interface ITaskWaitPageRecoveryStrategy
{
	bool TryStart(TaskWaitPageRecoveryContext context, out IDisposable session);
}

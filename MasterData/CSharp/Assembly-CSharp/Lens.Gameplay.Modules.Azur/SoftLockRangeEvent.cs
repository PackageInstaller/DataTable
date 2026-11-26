using System;

namespace Lens.Gameplay.Modules.Azur;

public static class SoftLockRangeEvent
{
	public static event Action<ESoftLockRangeAction, int, int, int> OnSoftLockRangeAction;

	public static void Dispatch(ESoftLockRangeAction action, int taskId, int nodeId, int index)
	{
		OnSoftLockRangeAction?.Invoke(action, taskId, nodeId, index);
	}
}

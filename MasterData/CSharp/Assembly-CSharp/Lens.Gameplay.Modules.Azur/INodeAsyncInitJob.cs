using System;

namespace Lens.Gameplay.Modules.Azur;

public interface INodeAsyncInitJob
{
	Action<INodeAsyncInitJob> initFinishCallback { get; set; }

	bool isAsyncInitFinished { get; set; }

	void SetInitFinishCallback(Action<INodeAsyncInitJob> callback)
	{
		initFinishCallback = callback;
		isAsyncInitFinished = callback == null;
	}

	void FinishPlayableNodeAsyncInit()
	{
		if (!isAsyncInitFinished)
		{
			isAsyncInitFinished = true;
			initFinishCallback?.Invoke(this);
		}
	}
}

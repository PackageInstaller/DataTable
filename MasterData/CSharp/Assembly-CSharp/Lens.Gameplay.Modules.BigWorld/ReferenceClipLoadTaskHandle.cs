using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct ReferenceClipLoadTaskHandle
{
	public ReferenceClipLoadTask loadTask;

	public int version;

	public bool isValid
	{
		get
		{
			if (loadTask != null)
			{
				return version == loadTask.version;
			}
			return false;
		}
	}

	public int refCount => loadTask?.refCount ?? 0;

	public ReferenceClipLoadStatus status
	{
		get
		{
			if (!isValid)
			{
				return ReferenceClipLoadStatus.Free;
			}
			return loadTask.status;
		}
	}

	public event Action OnCompleted
	{
		add
		{
			if (isValid)
			{
				if (loadTask.status == ReferenceClipLoadStatus.Completed)
				{
					value();
					return;
				}
				if (loadTask.onComplete == null)
				{
					loadTask.onComplete = value;
					return;
				}
				ReferenceClipLoadTask referenceClipLoadTask = loadTask;
				referenceClipLoadTask.onComplete = (Action)Delegate.Combine(referenceClipLoadTask.onComplete, value);
			}
		}
		remove
		{
			if (isValid && loadTask.onComplete != null)
			{
				ReferenceClipLoadTask referenceClipLoadTask = loadTask;
				referenceClipLoadTask.onComplete = (Action)Delegate.Remove(referenceClipLoadTask.onComplete, value);
			}
		}
	}

	public ReferenceClipLoadTaskHandle(ReferenceClipLoadTask loadTask)
	{
		this.loadTask = loadTask;
		version = this.loadTask.version;
		this.loadTask.AddRef();
	}

	public void Release()
	{
		if (isValid)
		{
			loadTask.RemoveRef();
		}
		loadTask = null;
	}
}

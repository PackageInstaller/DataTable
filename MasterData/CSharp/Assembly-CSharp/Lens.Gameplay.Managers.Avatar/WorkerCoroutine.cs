using System;
using System.Collections;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class WorkerCoroutine
{
	private IEnumerator workerInstance;

	private WorkerCoroutine subWorker;

	public int TimeHint;

	public WorkerCoroutine lastWorker;

	public int lastWorkerCount;

	protected abstract void Start();

	protected abstract IEnumerator workerMethod();

	protected abstract void Stop();

	public void Cancel()
	{
		Stop();
		workerInstance = null;
		subWorker = null;
	}

	public bool Work()
	{
		TimeHint = 0;
		do
		{
			if (subWorker != null)
			{
				if (!subWorker.Work())
				{
					TimeHint = subWorker.TimeHint;
					if (lastWorker == subWorker)
					{
						lastWorkerCount++;
					}
					else
					{
						lastWorkerCount = 1;
					}
					lastWorker = subWorker;
					return false;
				}
				subWorker = null;
			}
			if (workerInstance == null)
			{
				workerInstance = workerMethod();
				Start();
			}
			bool flag;
			try
			{
				flag = !workerInstance.MoveNext();
			}
			catch (Exception innerException)
			{
				throw new Exception("Exception in WorkerCoroutine: " + this, innerException);
			}
			if (flag)
			{
				Stop();
				workerInstance = null;
				return true;
			}
			subWorker = workerInstance.Current as WorkerCoroutine;
		}
		while (subWorker != null);
		if (lastWorker == this)
		{
			lastWorkerCount++;
		}
		else
		{
			lastWorkerCount = 1;
		}
		lastWorker = this;
		if (workerInstance.Current is int)
		{
			TimeHint = (int)workerInstance.Current;
		}
		return false;
	}
}

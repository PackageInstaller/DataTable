public class LockFreeWorkStealingWorkerPool<T> : IDisposable
{
	public class Task
	{
		public T parameters;

		public Action<T, int> function;
	}

	private readonly int _threadCount;

	private readonly Thread[] _threads;

	private readonly LockFreeWorkStealingDeque<Task>[] _taskQueues;

	private readonly AutoResetEvent[] _taskAvailable;

	private volatile bool _running = true;

	public LockFreeWorkStealingWorkerPool(int threadCount, int queueCapacity = 8)
	{
		_threadCount = threadCount;
		_threads = new Thread[_threadCount];
		_taskQueues = new LockFreeWorkStealingDeque<Task>[_threadCount];
		_taskAvailable = new AutoResetEvent[_threadCount];
		for (int i = 0; i < _threadCount; i++)
		{
			_taskQueues[i] = new LockFreeWorkStealingDeque<Task>(queueCapacity);
			_taskAvailable[i] = new AutoResetEvent(initialState: false);
			int index = i;
			_threads[i] = new Thread(() =>
			{
				WorkerLoop(index);
			});
		}
		for (int num = 0; num < _threadCount; num++)
		{
			_threads[num].Start();
		}
	}

	public bool EnqueueTask(int threadIndex, Task task)
	{
		if (threadIndex < 0 || threadIndex >= _threadCount)
		{
			throw new ArgumentOutOfRangeException("threadIndex");
		}
		_taskQueues[threadIndex].PushTop(task);
		return true;
	}

	public void AllowTaskProcessing(int numAsyncThreads)
	{
		for (int i = 0; i < numAsyncThreads; i++)
		{
			_taskAvailable[i].Set();
		}
	}

	private void WorkerLoop(int threadIndex)
	{
		while (_running)
		{
			_taskAvailable[threadIndex].WaitOne();
			Task item = null;
			bool flag;
			do
			{
				flag = _taskQueues[threadIndex].Pop(out item);
				if (flag)
				{
					item.function(item.parameters, threadIndex);
					continue;
				}
				for (int num = (threadIndex + 1) % _threadCount; num != threadIndex; num = (num + 1) % _threadCount)
				{
					while (true)
					{
						item = null;
						if (!_taskQueues[num].Steal(out item))
						{
							break;
						}
						item.function(item.parameters, threadIndex);
					}
				}
			}
			while (flag);
		}
	}

	public void Dispose()
	{
		_running = false;
		for (int i = 0; i < _threadCount; i++)
		{
			_taskAvailable[i].Set();
		}
		Thread[] threads = _threads;
		for (int j = 0; j < threads.Length; j++)
		{
			threads[j].Join();
		}
		for (int k = 0; k < _threadCount; k++)
		{
			_taskAvailable[k].Close();
		}
	}
}

public class LockFreeWorkerPool<T> : IDisposable
{
	public class Task
	{
		public T parameters;

		public Action<T, int> function;
	}

	private readonly int _threadCount;

	private readonly Thread[] _threads;

	private readonly LockFreeSPSCQueue<Task>[] _taskQueues;

	private readonly AutoResetEvent[] _taskAvailable;

	private volatile bool _running = true;

	public LockFreeWorkerPool(int threadCount, int queueCapacity = 2)
	{
		_threadCount = threadCount;
		_threads = new Thread[_threadCount];
		_taskQueues = new LockFreeSPSCQueue<Task>[_threadCount];
		_taskAvailable = new AutoResetEvent[_threadCount];
		for (int i = 0; i < _threadCount; i++)
		{
			_taskQueues[i] = new LockFreeSPSCQueue<Task>(queueCapacity);
			_taskAvailable[i] = new AutoResetEvent(initialState: false);
			int index = i;
			_threads[i] = new Thread(() =>
			{
				WorkerLoop(index);
			});
			_threads[i].Start();
		}
	}

	public bool EnqueueTask(int threadIndex, Task task)
	{
		if (threadIndex < 0 || threadIndex >= _threadCount)
		{
			throw new ArgumentOutOfRangeException("threadIndex");
		}
		if (!_taskQueues[threadIndex].Enqueue(task))
		{
			return false;
		}
		_taskAvailable[threadIndex].Set();
		return true;
	}

	private void WorkerLoop(int threadIndex)
	{
		while (_running)
		{
			Task item = null;
			if (_taskQueues[threadIndex].Dequeue(out item))
			{
				item.function(item.parameters, threadIndex);
			}
			else
			{
				_taskAvailable[threadIndex].WaitOne();
			}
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

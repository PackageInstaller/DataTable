namespace FrameSync.Threading
{
	public class ThreadPool
	{
		private class ThreadTaskState
		{
			public object[] args;

			public Delegate func;
		}

		public static int maxThreads = 8;

		private static int numThreads = 0;

		private static List<ThreadTaskState> ms_listFuncOnMainThread = new List<ThreadTaskState>();

		private static List<ThreadTaskState> ms_currentInvokingFuncs = new List<ThreadTaskState>();

		private static Delegate ms_funcThreadWorker;

		public static void QueueOnMainThread(Delegate func, params object[] args)
		{
			lock (ms_listFuncOnMainThread)
			{
				ThreadTaskState item = new ThreadTaskState
				{
					args = args,
					func = func
				};
				ms_listFuncOnMainThread.Add(item);
			}
		}

		public static Thread QueueUserWorkItem(Delegate func, params object[] args)
		{
			if ((object)ms_funcThreadWorker == null)
			{
				ms_funcThreadWorker = new WaitCallback(ThreadWorker);
			}
			while (numThreads >= maxThreads)
			{
				Thread.Sleep(1);
			}
			Interlocked.Increment(ref numThreads);
			try
			{
				ThreadTaskState state = new ThreadTaskState
				{
					args = args,
					func = func
				};
				System.Threading.ThreadPool.QueueUserWorkItem((WaitCallback)ms_funcThreadWorker, state);
			}
			catch (Exception)
			{
				((Action<object[]>)func)(args);
				Interlocked.Decrement(ref numThreads);
			}
			finally
			{
			}
			return null;
		}

		private static void ThreadWorker(object obj)
		{
			try
			{
				ThreadTaskState threadTaskState = obj as ThreadTaskState;
				((Action<object[]>)threadTaskState.func)(threadTaskState.args);
			}
			catch
			{
			}
			finally
			{
				Interlocked.Decrement(ref numThreads);
			}
		}

		public static void TickOnMainThread()
		{
			lock (ms_listFuncOnMainThread)
			{
				ms_currentInvokingFuncs.Clear();
				ms_currentInvokingFuncs.AddRange(ms_listFuncOnMainThread);
				ms_listFuncOnMainThread.Clear();
			}
			foreach (ThreadTaskState ms_currentInvokingFunc in ms_currentInvokingFuncs)
			{
				try
				{
					((Action<object[]>)ms_currentInvokingFunc.func)(ms_currentInvokingFunc.args);
				}
				catch (Exception ex)
				{
					Debuger.LogWarning(ex.Message);
				}
			}
		}
	}
}

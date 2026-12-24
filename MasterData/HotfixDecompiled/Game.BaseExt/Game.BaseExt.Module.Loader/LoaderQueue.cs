namespace Game.BaseExt.Module.Loader
{
	public class LoaderQueue
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadNext>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public LoaderQueue <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoaderQueue loaderQueue = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							loaderQueue._bRunning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_005c;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 5:
							((ETTask)(awaiter)).GetResult();
							goto IL_005c;
						case 1:
						{
							ResLoader resLoader = ((LinkedListNode<ResLoader>)(((LinkedList<ResLoader>)(loaderQueue._loadqueue)).First)).Value;
							((LinkedList<ResLoader>)(loaderQueue._loadqueue)).RemoveFirst();
							awaiter = ((ETTask)(((ResLoader)(resLoader)).WaitForFinish())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0162;
						}
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						case 2:
							num2 = ((((LinkedList<ResLoader>)(loaderQueue._loadqueue)).Count <= 0) ? 3 : 1);
							continue;
						case 3:
							{
								loaderQueue._bRunning = (byte)(0) != 0;
								break;
							}
							IL_005c:
							num2 = 2;
							continue;
							IL_0162:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static LoaderQueue _instance;

		private LinkedList<ResLoader> _loadqueue;

		private bool _bRunning;

		private List<AssetLoadItem> _loadingList = new List<AssetLoadItem>(128);

		private Queue<AssetLoadItem> _pendingQueue = new Queue<AssetLoadItem>(128);

		private Thread _loadTaskDispatchThread;

		private AutoResetEvent _wakeEvent;

		private const int MAX_LOAD_COUNT = 100;

		public static LoaderQueue Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new LoaderQueue();
				}
				return _instance;
			}
		}

		private LoaderQueue()
		{
			_loadqueue = new LinkedList<ResLoader>();
			_wakeEvent = new AutoResetEvent((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			_loadTaskDispatchThread = new Thread(LoadingDispatch);
			_loadTaskDispatchThread.Name = "LoadingDispatchThread";
			_loadTaskDispatchThread.Start();
		}

		private void LoadingDispatch()
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_loadingList.RemoveAt(num5);
					goto IL_0049;
				case 1:
					num = ((num5 <= -1) ? 4 : 0);
					break;
				case 0:
					if (_loadingList[num5].state == (ELoadState)3)
					{
						num = 3;
						break;
					}
					goto IL_0049;
				default:
					num5 = _loadingList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0075;
				case 2:
					num5 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0075;
				case 4:
					{
						Queue<AssetLoadItem> pendingQueue = _pendingQueue;
						bool lockTaken = (byte)(0) != 0;
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									num4 = ExprUtility.Subtract((100), (_loadingList.Count));
									if (num4 > 0)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
								{
									AssetLoadItem assetLoadItem = _pendingQueue.Dequeue();
									_loadingList.Add(assetLoadItem);
									assetLoadItem.state = (ELoadState)ExprUtility.Xor((-2097817526), (-2097817525));
									num2 += 1;
									goto IL_01c2;
								}
								case 1:
									num3 = Math.Min(num4, count);
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01c2;
								case 4:
									if (num2 >= num3)
									{
										break;
									}
									num = 3;
									continue;
								default:
									{
										Monitor.Enter(pendingQueue, ref lockTaken);
										count = _pendingQueue.Count;
										if (count != 0)
										{
											num = 0;
											continue;
										}
										break;
									}
									IL_01c2:
									num = 4;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (lockTaken)
							{
								Monitor.Exit(pendingQueue);
							}
						}
						switch (0)
						{
						default:
							_wakeEvent.WaitOne();
							num = 5;
							break;
						}
						break;
					}
					IL_0075:
					num = 1;
					break;
					IL_0049:
					num = 2;
					break;
				}
			}
		}

		public void AddToQueue(ResLoader loader)
		{
			int num;
			if (loader != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!_bRunning)
					{
						goto IL_0054;
					}
					return;
				case 0:
					((LoaderQueue)(this)).LoadNext();
					return;
				}
				break;
				IL_0054:
				num = 0;
			}
			((LinkedList<ResLoader>)(_loadqueue)).AddLast((ResLoader)(loader));
			goto IL_005c;
		}

		public void AddTaskToQueue(List<AssetLoadItem> items)
		{
			switch (0)
			{
			}
			Queue<AssetLoadItem> pendingQueue = _pendingQueue;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						_pendingQueue.Enqueue(items[num2]);
						num2 += 1;
						goto IL_008f;
					default:
						Monitor.Enter(pendingQueue, ref lockTaken);
						num2 = 0;
						goto IL_008f;
					case 0:
						{
							if (num2 < items.Count)
							{
								num = 2;
								continue;
							}
							break;
						}
						IL_008f:
						num = 0;
						continue;
					}
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(pendingQueue);
				}
			}
			switch (0)
			{
			}
			((LoaderQueue)(this)).UpdateLoadState();
		}

		public void UpdateLoadState()
		{
			_wakeEvent.Set();
		}

		[AsyncStateMachine(typeof(<LoadNext>d__15))]
		private void LoadNext()
		{
			<LoadNext>d__15 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public void BreakLoadTask(ResLoader loader)
		{
			if (loader != null)
			{
				switch (0)
				{
				}
				((LinkedList<ResLoader>)(_loadqueue)).Remove((ResLoader)(loader));
			}
		}
	}
}

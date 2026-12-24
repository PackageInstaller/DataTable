namespace Game.Base.Resource
{
	public abstract class ALoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartLoadTaskAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public string Name;

		public bool IsPinned;

		public bool IsScopeOwned;

		public long LeaseId;

		private readonly LinkedList<string> m_evictionOrder = new LinkedList<string>();

		private readonly Dictionary<string, LinkedListNode<string>> m_evictionNodes = new Dictionary<string, LinkedListNode<string>>();

		public LoaderLifecycleState LifecycleState { get; private set; }

		public bool IsActive => ((ALoader)(this)).LifecycleState == (LoaderLifecycleState)ExprUtility.Multiply((-1691519837), (0));

		public bool IsReleasing => ((ALoader)(this)).LifecycleState == (LoaderLifecycleState)(1);

		public abstract HashSet<string> ResCache { get; }

		public virtual bool IsLoading => (byte)(0) != 0;

		public void BeginLease(long leaseId, bool pinned)
		{
			LeaseId = leaseId;
			IsPinned = pinned;
			IsScopeOwned = (byte)(0) != 0;
			((ALoader)(this)).LifecycleState = (LoaderLifecycleState)(0);
		}

		public bool TryBeginRelease()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((ALoader)(this)).IsActive) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					((ALoader)(this)).LifecycleState = (LoaderLifecycleState)(1);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public bool TryCompleteRelease()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((ALoader)(this)).IsReleasing) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					((ALoader)(this)).LifecycleState = (LoaderLifecycleState)(2);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public void MarkFaulted()
		{
			((ALoader)(this)).LifecycleState = (LoaderLifecycleState)(3);
		}

		public static bool IsConfigPath(string path)
		{
			return GameCfgPath.IsKey((string)(path));
		}

		public virtual T Load<T>(string path) where T : class
		{
			return null;
		}

		public virtual void AddLoadTask(List<string> pathList)
		{
		}

		public abstract void AddLoadTask(string path);

		public abstract void AddLoadTask<T>(string path);

		public abstract void AddLoadTask(string path, Action<string> onLoaded);

		[AsyncStateMachine(typeof(<StartLoadTaskAsync>d__28))]
		public unsafe virtual ETTask StartLoadTaskAsync(Action<float> onProgress)
		{
			<StartLoadTaskAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ALoader.<StartLoadTaskAsync>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected void OnAssetLoaded(string path)
		{
			int num = 1;
			LinkedListNode<string> value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((HashSet<string>)(((ALoader)(this)).ResCache)).Add((string)(path));
					goto IL_00df;
				case 4:
					((LinkedList<string>)(m_evictionOrder)).Remove((LinkedListNode<string>)(value));
					((LinkedList<string>)(m_evictionOrder)).AddLast((LinkedListNode<string>)(value));
					return;
				default:
					num = ((!m_evictionNodes.TryGetValue(path, out value)) ? 0 : 5);
					break;
				case 5:
					if (value != ((LinkedList<string>)(m_evictionOrder)).Last)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					m_evictionNodes[path] = ((LinkedList<string>)(m_evictionOrder)).AddLast((string)(path));
					return;
				case 0:
					{
						if (!((HashSet<string>)(((ALoader)(this)).ResCache)).Contains((string)(path)))
						{
							num = 3;
							break;
						}
						goto IL_00df;
					}
					IL_00df:
					num = 2;
					break;
				}
			}
		}

		protected void RemoveFromEviction(string path)
		{
			int num = 1;
			LinkedListNode<string> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_evictionNodes.TryGetValue(path, out value))
					{
						break;
					}
					return;
				case 0:
					((LinkedList<string>)(m_evictionOrder)).Remove((LinkedListNode<string>)(value));
					m_evictionNodes.Remove(path);
					return;
				}
				num = 0;
			}
		}

		protected void ClearEviction()
		{
			((LinkedList<string>)(m_evictionOrder)).Clear();
			m_evictionNodes.Clear();
		}

		public virtual bool EvictOneAsset()
		{
			return ((ALoader)(this)).EvictOneAsset((string)("[LRU] 卸载资源: loader={0}, asset={1}"));
		}

		private bool EvictOneAsset(string logFormat)
		{
			int num = 2;
			LinkedListNode<string> linkedListNode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					linkedListNode = ((LinkedList<string>)(m_evictionOrder)).First;
					num = ((linkedListNode == null) ? 1 : 0);
					break;
				case 0:
				{
					string text = ((LinkedListNode<string>)(linkedListNode)).Value;
					((LinkedList<string>)(m_evictionOrder)).RemoveFirst();
					m_evictionNodes.Remove(text);
					((ALoader)(this)).UnloadAsset((string)(text));
					Log.LogInfo((string)(logFormat), (string)(Name), (string)(text));
					return (byte)(1) != 0;
				}
				}
			}
		}

		public virtual int EvictAssets(int count)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ALoader)(this)).EvictOneAsset((string)("[Loader] 主动归还资源引用: loader={0}, asset={1}")))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (num3 >= count)
					{
						break;
					}
					num = 3;
					continue;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					num3 += 1;
					goto IL_001e;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num3 = 0;
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		protected abstract void UnloadAsset(string path);

		public abstract void RequestRecycle();

		public virtual bool TryClear(out Exception exception)
		{
			try
			{
				switch (0)
				{
				default:
					((ALoader)(this)).Clear();
					exception = null;
					return (byte)(1) != 0;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					exception = ex2;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				}
			}
		}

		public abstract void Clear();
	}
}

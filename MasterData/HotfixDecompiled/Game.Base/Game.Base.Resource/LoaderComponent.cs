namespace Game.Base.Resource
{
	public class LoaderComponent : Singleton<LoaderComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitForAllRecyclesAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoaderComponent <>4__this;

			public int timeoutMilliseconds;

			private Stopwatch <stopwatch>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoaderComponent loaderComponent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 11);
					ETTask eTTask = default;
					long num3 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((((HashSet<ALoader>)(loaderComponent.m_recyclingLoaders)).Count != 0) ? 13 : 14);
							continue;
						case 7:
							((LoaderComponent)(loaderComponent)).LogPendingRecycles((string)("invalid timeout"), (0));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							num2 = ((Singleton<TimerComponent>.Instance != null) ? 5 : 12);
							continue;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01f5;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(LoaderComponent.<WaitForAllRecyclesAsync>d__13*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0252;
						case 13:
							num2 = ((timeoutMilliseconds > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 7);
							continue;
						case 2:
							num2 = ((((HashSet<ALoader>)(loaderComponent.m_recyclingLoaders)).Count > 0) ? 6 : 9);
							continue;
						case 6:
							num3 = ((Stopwatch)(<stopwatch>5__2)).ElapsedMilliseconds;
							num2 = ((num3 < timeoutMilliseconds) ? 1 : 0);
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 14:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 0:
							((LoaderComponent)(loaderComponent)).LogPendingRecycles((string)("timeout"), (num3));
							flag = (byte)(0) != 0;
							break;
						case 12:
							((LoaderComponent)(loaderComponent)).LogPendingRecycles((string)("TimerComponent is unavailable"), (num3));
							flag = (byte)(0) != 0;
							break;
						case 3:
							<stopwatch>5__2 = Stopwatch.StartNew();
							goto IL_0252;
						case 9:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_01f5:
							num2 = 4;
							continue;
							IL_0252:
							num2 = 2;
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
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<stopwatch>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<stopwatch>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public Dictionary<string, ALoader> PinnedLoaders = new Dictionary<string, ALoader>();

		public LRUCache<string, ALoader> DynamicLoaders = new LRUCache<string, ALoader>();

		public List<ALoader> StaticLoaders = new List<ALoader>();

		public Dictionary<Type, ALoader> EvtLoaders = new Dictionary<Type, ALoader>();

		public Func<ALoader> CreateFunc;

		public Action OnBeforeGet;

		private Stack<ALoader> m_pool = new Stack<ALoader>();

		private HashSet<ALoader> m_poolSet = new HashSet<ALoader>();

		private HashSet<ALoader> m_recyclingLoaders = new HashSet<ALoader>();

		private long m_nextLeaseId;

		public const int DefaultRecycleWaitTimeoutMilliseconds = 10000;

		public int PoolCount => m_pool.Count;

		[AsyncStateMachine(typeof(<WaitForAllRecyclesAsync>d__13))]
		public unsafe ETTask<bool> WaitForAllRecyclesAsync(int timeoutMilliseconds = 10000)
		{
			<WaitForAllRecyclesAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.timeoutMilliseconds = timeoutMilliseconds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoaderComponent.<WaitForAllRecyclesAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void LogPendingRecycles(string reason, long elapsedMs)
		{
			int num = 5;
			int num2 = default;
			List<ALoader> list = default;
			ALoader aLoader = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_008e;
				default:
					list = new List<ALoader>(m_recyclingLoaders);
					Log.Error((string)($"[LoaderComponent] Recycle wait failed: reason={reason}, pendingCount={list.Count}, elapsedMs={elapsedMs}"));
					num2 = 0;
					goto IL_008e;
				case 0:
					Log.Error((string)("[LoaderComponent] Pending recycle loader is null."));
					goto IL_003e;
				case 1:
					aLoader = list[num2];
					num = ((aLoader == null) ? 0 : 3);
					break;
				case 4:
					if (num2 < list.Count)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					{
						object[] array = new object[5];
						array[0] = aLoader.Name;
						array[1] = aLoader.LeaseId;
						array[2] = ((ALoader)(aLoader)).LifecycleState;
						array[3] = ((ALoader)(aLoader)).IsLoading;
						array[4] = ((HashSet<string>)(((ALoader)(aLoader)).ResCache)).Count;
						Log.Error((string)(string.Format("[LoaderComponent] Pending recycle loader: name={0}, lease={1}, state={2}, isLoading={3}, resourceCount={4}", array)));
						goto IL_003e;
					}
					IL_008e:
					num = 4;
					break;
					IL_003e:
					num = 2;
					break;
				}
			}
		}

		private ALoader TakePooledLoader()
		{
			ALoader aLoader = default;
			while (true)
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						aLoader = m_pool.Pop();
						if (aLoader != null)
						{
							num = 0;
							continue;
						}
						goto IL_0075;
					case 5:
						if (m_pool.Count > 0)
						{
							num = 1;
							continue;
						}
						return null;
					case 3:
						Log.Error((string)($"[LoaderComponent] Discard loader with invalid pool state: {((ALoader)(aLoader)).LifecycleState}"));
						((ALoader)(aLoader)).MarkFaulted();
						break;
					case 4:
						if (((ALoader)(aLoader)).LifecycleState != (LoaderLifecycleState)2)
						{
							num = 3;
							continue;
						}
						return aLoader;
					case 0:
						if (!((HashSet<ALoader>)(m_poolSet)).Remove((ALoader)(aLoader)))
						{
							goto IL_0075;
						}
						num = 4;
						continue;
					case 2:
						{
							Log.Error((string)("[LoaderComponent] Discard invalid loader pool entry."));
							break;
						}
						IL_0075:
						num = 2;
						continue;
					}
					break;
				}
			}
		}

		public ALoader Get(string name, bool isDynamic = true, bool pinned = false)
		{
			int num = 5;
			ALoader aLoader = default;
			object obj2 = default;
			Action action = default;
			Func<ALoader> func = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					((LRUCache<string, ALoader>)(DynamicLoaders)).Add((string)(name), (ALoader)(aLoader));
					Log.Info((string)("[LRU] 释放资源 [LoaderComponent] GetLoader: " + name));
					break;
				case 17:
					obj = ((LoaderComponent)(this)).TakePooledLoader();
					if (obj == null)
					{
						obj2 = obj;
						num = 16;
						continue;
					}
					goto IL_02ae;
				default:
					if (ThreadBoundary.IsHostWorkerThread())
					{
						num = 10;
						continue;
					}
					goto IL_00a9;
				case 15:
					action();
					goto case 7;
				case 2:
					((LRUCache<string, ALoader>)(DynamicLoaders)).Touch((string)(name));
					goto IL_018e;
				case 9:
					aLoader = ((LoaderComponent)(this)).GetLoader((string)(name));
					if (aLoader == null)
					{
						num = 17;
						continue;
					}
					if (isDynamic)
					{
						num = 14;
						continue;
					}
					goto IL_018e;
				case 16:
				{
					Func<ALoader> createFunc = CreateFunc;
					if (createFunc == null)
					{
						func = createFunc;
						num = 3;
					}
					else
					{
						func = createFunc;
						num = 1;
					}
					continue;
				}
				case 12:
				{
					Action onBeforeGet = OnBeforeGet;
					if (onBeforeGet == null)
					{
						action = onBeforeGet;
						num = 7;
					}
					else
					{
						action = onBeforeGet;
						num = 15;
					}
					continue;
				}
				case 14:
					if (!aLoader.IsPinned)
					{
						num = 2;
						continue;
					}
					goto IL_018e;
				case 0:
					Log.Error((string)("[LoaderComponent] Get failed, CreateFunc returned null: " + name));
					return null;
				case 10:
					Log.Error((string)("[LoaderComponent] Get called from battle worker thread: " + name + "\n" + Environment.StackTrace));
					goto IL_00a9;
				case 6:
					StaticLoaders.Add(aLoader);
					break;
				case 4:
					PinnedLoaders.Add(name, aLoader);
					break;
				case 7:
					num = 9;
					continue;
				case 11:
					((ALoader)(aLoader)).BeginLease((m_nextLeaseId += ExprUtility.Xor((-2097817526), (-2097817525))), ((pinned ? ((byte)1) : ((byte)0))) != 0);
					aLoader.Name = name;
					if (isDynamic)
					{
						num = ((!pinned) ? 8 : 4);
					}
					else
					{
						num = 6;
					}
					continue;
				case 13:
					aLoader = (ALoader)obj2;
					num = ((aLoader != null) ? 11 : 0);
					continue;
				case 3:
					obj = null;
					goto IL_02ae;
				case 1:
					{
						obj = func();
						goto IL_02ae;
					}
					IL_02ae:
					obj2 = obj;
					num = 13;
					continue;
					IL_00a9:
					num = 12;
					continue;
					IL_018e:
					return aLoader;
				}
				break;
			}
			return aLoader;
		}

		private ALoader GetActiveIndexedLoader(string name, ALoader loader, bool touchDynamic)
		{
			if (loader == null)
			{
				return null;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((LoaderComponent)(this)).DetachLoader((ALoader)(loader));
					goto IL_00a4;
				case 3:
					Log.Warning((string)($"[LoaderComponent] Remove inactive loader entry before reacquiring: {name}, state={((ALoader)(loader)).LifecycleState}"));
					if (!((LoaderComponent)(this)).IsStaticLoader((ALoader)(loader)))
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				default:
					if (!((ALoader)(loader)).IsActive)
					{
						num = 3;
						continue;
					}
					if (touchDynamic)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						((LRUCache<string, ALoader>)(DynamicLoaders)).Touch((string)(name));
						break;
					}
					IL_00a4:
					return null;
				}
				break;
			}
			return loader;
		}

		public unsafe ALoader GetLoader(string name)
		{
			int num = 4;
			ALoader value2 = default;
			ALoader aLoader = default;
			ALoader current = default;
			ALoader value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!PinnedLoaders.TryGetValue(name, out value2)) ? 2 : 0);
					break;
				default:
					num = (((LRUCache<string, ALoader>)(DynamicLoaders)).TryGet((string)(name), out *(ALoader*)((UIntPtr)(&aLoader))) ? 3 : 1);
					break;
				case 3:
					return ((LoaderComponent)(this)).GetActiveIndexedLoader((string)(name), (ALoader)(aLoader), (((byte)(1))) != 0);
				case 0:
					return ((LoaderComponent)(this)).GetActiveIndexedLoader((string)(name), (ALoader)(value2), (((byte)(0))) != 0);
				case 2:
				{
					List<ALoader>.Enumerator enumerator = StaticLoaders.GetEnumerator();
					try
					{
						while (true)
						{
							IL_011b:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									return ((LoaderComponent)(this)).GetActiveIndexedLoader((string)(name), (ALoader)(current), (((byte)(0))) != 0);
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00c4;
								}
								current = enumerator.Current;
								if (current.Name == name)
								{
									num = 1;
									continue;
								}
								goto IL_011b;
								continue;
								end_IL_00c4:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						Dictionary<Type, ALoader>.Enumerator enumerator2 = EvtLoaders.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ad:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0198;
										}
										num = 0;
										continue;
									case 2:
										return ((LoaderComponent)(this)).GetActiveIndexedLoader((string)(name), (ALoader)(value), ((((value.IsPinned ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
									}
									value = enumerator2.Current.Value;
									if (value.Name == name)
									{
										num = 2;
										continue;
									}
									goto IL_01ad;
									continue;
									end_IL_0198:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return null;
					}
					}
				}
				}
			}
		}

		public ALoader GetEvtLoader(Type evtType, bool pinned = false)
		{
			int num = 3;
			ALoader aLoader = default;
			ALoader value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LRUCache<string, ALoader>)(DynamicLoaders)).Touch((string)(evtType.Name));
					break;
				case 2:
					aLoader = ((LoaderComponent)(this)).Get((string)(evtType.Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((pinned ? ((byte)1) : ((byte)0))) != 0);
					if (aLoader != null)
					{
						num = 4;
						continue;
					}
					return null;
				case 5:
					if (!aLoader.IsPinned)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					aLoader = ((LoaderComponent)(this)).GetActiveIndexedLoader((string)(evtType.Name), (ALoader)(value), (((byte)(0))) != 0);
					goto IL_00a0;
				default:
					aLoader = null;
					if (EvtLoaders.TryGetValue(evtType, out value))
					{
						num = 1;
						continue;
					}
					goto IL_00a0;
				case 4:
					{
						EvtLoaders[evtType] = aLoader;
						break;
					}
					IL_00a0:
					num = ((aLoader != null) ? 5 : 2);
					continue;
				}
				break;
			}
			return aLoader;
		}

		public bool IsLeaseActive(ALoader loader, long leaseId)
		{
			int num;
			if (loader != null && leaseId != 0L)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((ALoader)(loader)).IsActive;
				case 1:
					return (byte)(0) != 0;
				}
				if (loader.LeaseId != leaseId)
				{
					break;
				}
				num = 0;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
		}

		public void Release(ALoader loader)
		{
			if (loader == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((ALoader)(loader)).TryBeginRelease() ? 0 : 3);
					break;
				case 4:
					Log.Warning((string)("[LoaderComponent] Release ignored, static loader should not be recycled: " + loader.Name));
					return;
				case 3:
					Log.Warning((string)($"[LoaderComponent] Release ignored, loader is not active: {loader.Name}, state={((ALoader)(loader)).LifecycleState}"));
					return;
				default:
					num = (((LoaderComponent)(this)).IsStaticLoader((ALoader)(loader)) ? 4 : 2);
					break;
				case 0:
					((HashSet<ALoader>)(m_recyclingLoaders)).Add((ALoader)(loader));
					try
					{
						switch (0)
						{
						}
						((LoaderComponent)(this)).DetachLoader((ALoader)(loader));
						((ALoader)(loader)).RequestRecycle();
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						((LoaderComponent)(this)).DiscardFaultedLoader((ALoader)(loader), (string)("RequestRecycle"), (Exception)(ex2));
						return;
					}
				}
			}
		}

		public void Release(ALoader loader, long leaseId)
		{
			if (loader == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Warning((string)("[LoaderComponent] Release ignored, stale loader lease: " + loader.Name));
					return;
				default:
					num = ((loader.LeaseId == leaseId) ? 1 : 2);
					break;
				case 1:
					((LoaderComponent)(this)).Release((ALoader)(loader));
					return;
				}
			}
		}

		public void ReleaseAll()
		{
			switch (0)
			{
			default:
			{
				List<ALoader> list = new List<ALoader>();
				using (IEnumerator<ALoader> enumerator = ((LRUCache<string, ALoader>)(DynamicLoaders)).EnumerateFromTail().GetEnumerator())
				{
					ALoader current = default;
					while (true)
					{
						IL_0057:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0042;
								}
								num = 1;
								continue;
							case 2:
								Log.Info((string)("[LoaderManage] 全部清理(L2): " + current.Name));
								list.Add(current);
								break;
							default:
								current = enumerator.Current;
								if (!current.IsScopeOwned)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_0057;
							continue;
							end_IL_0042:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					Dictionary<string, ALoader>.ValueCollection.Enumerator enumerator2 = PinnedLoaders.Values.GetEnumerator();
					int num;
					try
					{
						ALoader current2 = default;
						while (true)
						{
							IL_0147:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									Log.Info((string)("[LoaderManage] 全部清理(L1 Pinned): " + current2.Name));
									list.Add(current2);
									break;
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00f9;
								default:
									current2 = enumerator2.Current;
									if (!current2.IsScopeOwned)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_0147;
								continue;
								end_IL_00f9:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 0;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						default:
							num2 = 0;
							break;
						case 1:
							if (num2 >= list.Count)
							{
								return;
							}
							num = 2;
							continue;
						case 2:
							((LoaderComponent)(this)).Release((ALoader)(list[num2]));
							num2 += 1;
							break;
						}
						num = 1;
					}
				}
				}
			}
			}
		}

		private bool IsStaticLoader(ALoader loader)
		{
			return ((loader != null) ? 0 : 1) switch
			{
				1 => (byte)(0) != 0, 
				_ => StaticLoaders.Contains(loader), 
			};
		}

		private unsafe void DetachLoader(ALoader loader)
		{
			int num = 3;
			string name = default;
			ALoader value = default;
			ALoader aLoader = default;
			List<Type> list = default;
			KeyValuePair<Type, ALoader> current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((LRUCache<string, ALoader>)(DynamicLoaders)).Remove((string)(name));
					goto IL_006f;
				case 2:
					if (value == loader)
					{
						num = 6;
						break;
					}
					goto IL_00b2;
				case 7:
					if (((LRUCache<string, ALoader>)(DynamicLoaders)).TryGet((string)(name), out *(ALoader*)((UIntPtr)(&aLoader))))
					{
						num = 0;
						break;
					}
					goto IL_006f;
				default:
					name = loader.Name;
					if (!string.IsNullOrEmpty(name))
					{
						num = 7;
						break;
					}
					goto IL_00b2;
				case 1:
					if (PinnedLoaders.TryGetValue(name, out value))
					{
						num = 2;
						break;
					}
					goto IL_00b2;
				case 6:
					PinnedLoaders.Remove(name);
					goto IL_00b2;
				case 0:
					if (aLoader == loader)
					{
						num = 5;
						break;
					}
					goto IL_006f;
				case 4:
					{
						PooledObject<List<Type>> pooledObject = ListPool<Type>.Get(out *(List<Type>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								Dictionary<Type, ALoader>.Enumerator enumerator = EvtLoaders.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0163:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_012e;
												}
												num = 0;
												continue;
											default:
												current = enumerator.Current;
												if (current.Value == loader)
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												list.Add(current.Key);
												break;
											}
											goto IL_0163;
											continue;
											end_IL_012e:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
								{
									List<Type>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													return;
												}
												break;
											}
											Type current2 = enumerator2.Current;
											EvtLoaders.Remove(current2);
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_006f:
					num = 1;
					break;
					IL_00b2:
					num = 4;
					break;
				}
			}
		}

		private void DiscardFaultedLoader(ALoader loader, string phase, Exception exception)
		{
			switch (0)
			{
			}
			string name = loader.Name;
			try
			{
				switch (0)
				{
				default:
					((LoaderComponent)(this)).DetachLoader((ALoader)(loader));
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception arg = ex;
					Log.Error((string)($"[LoaderComponent] Failed to detach faulted loader: {name}, error={arg}"));
					break;
				}
				}
			}
			switch (0)
			{
			}
			((HashSet<ALoader>)(m_poolSet)).Remove((ALoader)(loader));
			((HashSet<ALoader>)(m_recyclingLoaders)).Remove((ALoader)(loader));
			loader.Name = string.Empty;
			loader.IsPinned = (byte)(0) != 0;
			loader.IsScopeOwned = (byte)(0) != 0;
			((ALoader)(loader)).MarkFaulted();
			object[] array = new object[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = name;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = loader.LeaseId;
			array[2] = phase;
			array[3] = exception;
			Log.Error((string)(string.Format("[LoaderComponent] Discard faulted loader: name={0}, lease={1}, phase={2}, error={3}", array)));
		}

		public unsafe bool TryRecycleToPool(ALoader loader)
		{
			int num = ((loader == null) ? 2 : 8);
			Exception ex = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((ALoader)(loader)).IsLoading ? 4 : 3);
					break;
				case 3:
					if (!((ALoader)(loader)).TryClear(out *(Exception*)((UIntPtr)(&ex))))
					{
						num = 6;
						break;
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((LoaderComponent)(this)).DiscardFaultedLoader((ALoader)(loader), (string)("CompleteRelease"), (Exception)(new InvalidOperationException("Loader left the releasing state before entering the pool.")));
								return (byte)(0) != 0;
							case 1:
								((LoaderComponent)(this)).DiscardFaultedLoader((ALoader)(loader), (string)("AddToPool"), (Exception)(new InvalidOperationException("Duplicate loader pool entry.")));
								return (byte)(0) != 0;
							case 4:
								num = (((ALoader)(loader)).TryCompleteRelease() ? 3 : 2);
								continue;
							case 3:
								m_pool.Push(loader);
								((HashSet<ALoader>)(m_recyclingLoaders)).Remove((ALoader)(loader));
								return (byte)(1) != 0;
							}
							((LoaderComponent)(this)).DetachLoader((ALoader)(loader));
							loader.Name = string.Empty;
							loader.IsPinned = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							loader.IsScopeOwned = (byte)(0) != 0;
							num = ((!((HashSet<ALoader>)(m_poolSet)).Add((ALoader)(loader))) ? 1 : 4);
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						default:
						{
							Exception ex3 = ex2;
							((LoaderComponent)(this)).DiscardFaultedLoader((ALoader)(loader), (string)("AddToPool"), (Exception)(ex3));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						}
					}
				case 4:
					Log.Warning((string)("[LoaderComponent] Recycle deferred because loading is still in progress: " + loader.Name));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					Log.Error((string)("[LoaderComponent] Recycle blocked, static loader cannot enter pool: " + loader.Name));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					((LoaderComponent)(this)).DiscardFaultedLoader((ALoader)(loader), (string)("Clear"), (Exception)(ex));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!((LoaderComponent)(this)).IsStaticLoader((ALoader)(loader))) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					Log.Warning((string)($"[LoaderComponent] Recycle ignored, invalid state: {loader.Name}, state={((ALoader)(loader)).LifecycleState}"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((ALoader)(loader)).IsReleasing) ? 7 : 0);
					break;
				}
			}
		}
	}
}

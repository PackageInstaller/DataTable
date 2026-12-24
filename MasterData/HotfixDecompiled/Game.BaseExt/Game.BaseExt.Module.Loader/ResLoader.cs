namespace Game.BaseExt.Module.Loader
{
		public class ResLoader : ALoader
		{
			private sealed class LoadBatch
			{
				public readonly List<AssetLoadItem> assetItems = new List<AssetLoadItem>();

				public readonly List<AssetLoadItem> configItems = new List<AssetLoadItem>();

				public readonly HashSet<string> paths = new HashSet<string>(StringComparer.Ordinal);

				public Action<float> progress;

				public ETTask completionTcs;

				public int totalTaskCount;

				public int completedCount;

				public bool cancelled;

				public bool IsEmpty
				{
					get
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return configItems.Count == ExprUtility.Multiply((-1691519837), (0));
							case 1:
								return (byte)(0) != 0;
							}
							num = ((assetItems.Count == 0) ? 2 : 1);
						}
					}
				}

				public void Reset()
				{
					assetItems.Clear();
					configItems.Clear();
					((HashSet<string>)(paths)).Clear();
					progress = null;
					completionTcs = null;
					totalTaskCount = 0;
					completedCount = 0;
					cancelled = (byte)(0) != 0;
				}
			}

			[Serializable]
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9 = new <>c();

				public static Action <>9__21_0;

				internal void <HandleLoadFailed>b__21_0()
				{
					Application.Quit();
				}

				internal AsyncOperationHandle <.cctor>b__61_2(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<Sprite>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_3(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<Texture2D>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_4(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<GameObject>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_5(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<TextAsset>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_6(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<AudioClip>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_7(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<ScriptableObject>((path)));
				}

				internal AsyncOperationHandle <.cctor>b__61_8(string path)
				{
					return (AsyncOperationHandle)(Addressables.LoadAssetAsync<object>((path)));
				}

				internal void <.cctor>b__61_0(AssetLoadItem item)
				{
					item.path = string.Empty;
					item.cancel = (byte)(0) != 0;
					item.obj = null;
					item.state = (ELoadState)(0);
					item.OnFinish = null;
					item.OnFinishSuccess = null;
					item.LoadFunc = null;
					item.ReleaseFunc = null;
					item.borrowed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					item.loaderName = null;
				}

				internal void <.cctor>b__61_1(LoadBatch b)
				{
					((ResLoader.LoadBatch)(b)).Reset();
				}
			}

			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <LoadAssetAsync>d__57 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public AssetLoadItem item;

				private AssetLoadItem <>7__wrap1;

				private TaskAwaiter<object> <>u__1;

				private void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 2 : 5);
						TaskAwaiter<object> awaiter = default;
						Func<string, AsyncOperationHandle> value = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_00c0;
							case 4:
								value = loaders[typeof(object)];
								goto IL_00b4;
							case 1:
							{
								Task<object> task = value(item.path).Task;
								<>7__wrap1 = item;
								awaiter = task.GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00c0;
							}
							default:
								if (!loaders.TryGetValue(item.loadType, out value))
								{
									num2 = 4;
									continue;
								}
								goto IL_00b4;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 0:
								{
									object result = awaiter.GetResult();
									<>7__wrap1.obj = result;
									<>7__wrap1 = null;
									break;
								}
								IL_00c0:
								num2 = 0;
								continue;
								IL_00b4:
								num2 = 1;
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
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <RunBatch>d__53 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public LoadBatch batch;

				public ResLoader <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					ResLoader resLoader = <>4__this;
					try
					{
						switch (0)
						{
						default:
							try
							{
								int num2;
								if (num != 0)
								{
									switch (0)
									{
									}
									List<AssetLoadItem> list = default;
									PooledObject<List<AssetLoadItem>> pooledObject = ListPool<AssetLoadItem>.Get(out *(List<AssetLoadItem>*)((UIntPtr)(&list)));
									try
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 0:
												((LoaderQueue)(LoaderQueue.Instance)).AddToQueue((ResLoader)(resLoader));
												((LoaderQueue)(LoaderQueue.Instance)).AddTaskToQueue((List<AssetLoadItem>)(list));
												break;
											default:
												ResLoader.CollectUncached((List<AssetLoadItem>)(batch.configItems), (List<AssetLoadItem>)(list));
												ResLoader.CollectUncached((List<AssetLoadItem>)(batch.assetItems), (List<AssetLoadItem>)(list));
												if (list.Count > 0)
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 1:
												((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 1;
													continue;
												}
												break;
											}
											break;
										}
									}
									num2 = 7;
								}
								else
								{
									num2 = 0;
								}
								int num4 = default;
								int num3 = default;
								ETTask eTTask = default;
								while (true)
								{
									switch (num2)
									{
									case 1:
										num4 = 0;
										goto IL_0359;
									case 2:
										num2 = ((num3 < batch.configItems.Count) ? 5 : 1);
										continue;
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_023f;
									case 4:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 6:
										eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(resLoader._loadingTasks)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_023f;
									case 9:
										resLoader._loadingTasks.Add(((AssetLoadItem)(batch.assetItems[num4])).StartLoad());
										num4 += 1;
										goto IL_0359;
									case 8:
										num2 = ((num4 >= batch.assetItems.Count) ? 6 : 9);
										continue;
									case 5:
										resLoader._loadingTasks.Add(((AssetLoadItem)(batch.configItems[num3])).StartLoad());
										num3 = ExprUtility.Add((num3), (1));
										goto IL_01a9;
									default:
										num3 = 0;
										goto IL_01a9;
									case 3:
										{
											((ETTask)(eTTask)).GetResult();
											break;
										}
										IL_01a9:
										num2 = 2;
										continue;
										IL_0359:
										num2 = 8;
										continue;
										IL_023f:
										num2 = 3;
										continue;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex));
									break;
								}
							}
							finally
							{
								int num2 = 3;
								while (true)
								{
									switch (num2)
									{
									case 4:
										((ResLoader)(resLoader)).CommitLoadedRes((List<AssetLoadItem>)(batch.configItems));
										((ResLoader)(resLoader)).CommitLoadedRes((List<AssetLoadItem>)(batch.assetItems));
										goto IL_0455;
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									case 2:
										((ResLoader)(resLoader)).ReturnBorrowed((List<AssetLoadItem>)(batch.configItems));
										((ResLoader)(resLoader)).ReturnBorrowed((List<AssetLoadItem>)(batch.assetItems));
										goto IL_0455;
									case 1:
										resLoader._loadingTasks.Clear();
										num2 = ((!batch.cancelled) ? 4 : 2);
										continue;
									case 0:
										{
											((ResLoader)(resLoader)).ReleaseLoadItems((List<AssetLoadItem>)(batch.configItems));
											((ResLoader)(resLoader)).ReleaseLoadItems((List<AssetLoadItem>)(batch.assetItems));
											((ResLoader)(resLoader)).OnBatchDone((ResLoader.LoadBatch)(batch));
											break;
										}
										IL_0455:
										num2 = 0;
										continue;
									}
									break;
								}
							}
							break;
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						}
						Exception ex3 = ex2;
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <StartLoadTaskAsync>d__33 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ResLoader <>4__this;

				public Action<float> onProgress;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					ResLoader resLoader = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 14 : 12);
						LoadBatch loadBatch = default;
						Action<float> action4 = default;
						LoadBatch loadBatch2 = default;
						ETTask eTTask = default;
						Action<float> action = default;
						ETTask eTTask2 = default;
						while (true)
						{
							LoadBatch loadBatch3;
							switch (num2)
							{
							case 11:
								resLoader._queue.Enqueue(loadBatch);
								goto IL_00f6;
							case 16:
								((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Release((ResLoader.LoadBatch)(loadBatch));
								break;
							case 1:
								num2 = (((ResLoader)(resLoader)).CanAcceptLoadRequest((string)("StartLoadTaskAsync")) ? 8 : 17);
								continue;
							case 17:
							{
								Action<float> action3 = onProgress;
								if (action3 == null)
								{
									action4 = action3;
									num2 = 13;
								}
								else
								{
									action4 = action3;
									num2 = 5;
								}
								continue;
							}
							case 7:
								loadBatch = loadBatch2;
								resLoader._building = null;
								loadBatch.progress = onProgress;
								num2 = (((ResLoader.LoadBatch)(loadBatch)).IsEmpty ? 2 : 15);
								continue;
							case 18:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 8:
								loadBatch3 = resLoader._building;
								if (loadBatch3 == null)
								{
									loadBatch2 = loadBatch3;
									num2 = 19;
									continue;
								}
								goto IL_0361;
							case 5:
								action4(1908845755);
								break;
							case 9:
								((ResLoader)(resLoader)).Kick((ResLoader.LoadBatch)(loadBatch));
								goto IL_00f6;
							case 4:
								Log.Error((string)(ZString.Format((string)("[ResLoader][ThreadViolation] StartLoadTaskAsync called from non-main thread: loader={0}, key={1}, lease={2}, threadId={3}, mainThreadId={4}
	{5}"), (string)(resLoader.Name), (resLoader.GetHashCode()), (resLoader.LeaseId), (Thread.CurrentThread.ManagedThreadId), (ThreadBoundary.CapturedMainThreadId), (string)(Environment.StackTrace))));
								goto IL_00d9;
							case 19:
								loadBatch3 = ((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Get();
								goto IL_0361;
							case 13:
								break;
							case 2:
							{
								Action<float> action2 = onProgress;
								if (action2 == null)
								{
									action = action2;
									num2 = 0;
								}
								else
								{
									action = action2;
									num2 = 10;
								}
								continue;
							}
							case 0:
								num2 = 16;
								continue;
							case 15:
								eTTask2 = (loadBatch.completionTcs = ETTask.Create((((byte)(0))) != 0));
								num2 = ((resLoader._running == null) ? 9 : 11);
								continue;
							default:
								if (!ThreadBoundary.IsMainThread)
								{
									num2 = 4;
									continue;
								}
								goto IL_00d9;
							case 3:
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 18;
									continue;
								}
								goto IL_0136;
							case 10:
								action(1908845755);
								goto case 0;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0136;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0136:
								num2 = 6;
								continue;
								IL_00f6:
								num2 = 3;
								continue;
								IL_00d9:
								num2 = 1;
								continue;
								IL_0361:
								loadBatch2 = loadBatch3;
								num2 = 7;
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
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitForFinish>d__51 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ResLoader <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					ResLoader resLoader = <>4__this;
					try
					{
						int num2;
						if (num == 0)
						{
							num2 = 0;
							goto IL_0037;
						}
						goto IL_00b4;
						IL_0037:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00fb;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								((ETTask)(eTTask)).GetResult();
								break;
							case 1:
								if (!((ALoader)(resLoader)).IsLoading)
								{
									goto end_IL_0037;
								}
								num2 = 3;
								continue;
							default:
								{
									eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_00fb;
								}
								IL_00fb:
								num2 = 4;
								continue;
							}
							goto IL_00b4;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
						IL_00b4:
						num2 = 1;
						goto IL_0037;
						end_IL_002b:;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			private static readonly Dictionary<string, bool> assetExistCache = new Dictionary<string, bool>();

			private static readonly Dictionary<Type, Func<string, AsyncOperationHandle>> loaders = new Dictionary<Type, Func<string, AsyncOperationHandle>>
			{
				{
					typeof(Sprite),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<Sprite>((path)))
				},
				{
					typeof(Texture2D),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<Texture2D>((path)))
				},
				{
					typeof(GameObject),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<GameObject>((path)))
				},
				{
					typeof(TextAsset),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<TextAsset>((path)))
				},
				{
					typeof(AudioClip),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<AudioClip>((path)))
				},
				{
					typeof(ScriptableObject),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<ScriptableObject>((path)))
				},
				{
					typeof(object),
					(string path) => (AsyncOperationHandle)(Addressables.LoadAssetAsync<object>((path)))
				}
			};

			[PoolManualRelease("由加载完成、取消或 finally 流程统一归还 s_loadItemPool")]
			private static ObjectPool<AssetLoadItem> s_loadItemPool = new ObjectPool<AssetLoadItem>(null, (AssetLoadItem item) =>
			{
				item.path = string.Empty;
				item.cancel = (byte)(0) != 0;
				item.obj = null;
				item.state = (ELoadState)(0);
				item.OnFinish = null;
				item.OnFinishSuccess = null;
				item.LoadFunc = null;
				item.ReleaseFunc = null;
				item.borrowed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				item.loaderName = null;
			});

			[ThreadStatic]
			private static bool s_offMainThreadLogged;

			[PoolManualRelease("由空批、完成或取消流程统一归还 s_batchPool")]
			private static ObjectPool<LoadBatch> s_batchPool = new ObjectPool<LoadBatch>(null, (LoadBatch b) =>
			{
				((ResLoader.LoadBatch)(b)).Reset();
			});

			private LoadBatch _building;

			private LoadBatch _running;

			private readonly Queue<LoadBatch> _queue = new Queue<LoadBatch>();

			private readonly List<ETTask> _loadingTasks = new List<ETTask>();

			private ELoadState m_loadState = (ELoadState)3;

			private HashSet<string> resCache = new HashSet<string>();

			private static bool s_repairPopupShown;

			public override bool IsLoading
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (_queue.Count <= 0)
							{
								num = 5;
								break;
							}
							goto IL_0088;
						case 5:
							num = ((_building == null) ? 2 : 0);
							break;
						default:
							if (_running == null)
							{
								num = 4;
								break;
							}
							goto IL_0088;
						case 2:
							return (byte)(0) != 0;
						case 0:
							return (((ResLoader.LoadBatch)(_building)).IsEmpty ? 1 : 0) == 0;
						case 3:
							{
								return (byte)(1) != 0;
							}
							IL_0088:
							num = 3;
							break;
						}
					}
				}
			}

			public override HashSet<string> ResCache => resCache;

			public static bool CanPreload(string path)
			{
							goto __obf_state_0_default;
				__obf_state_0_3:
					return ResLoader.AssetExists((string)(path));
				__obf_state_0_1:
					if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(path)).FileIndex == -1)
					{
						goto __obf_state_0_3;
					}
					goto IL_0065;
				__obf_state_0_default:
					if (!string.IsNullOrEmpty(path))
					{
						goto __obf_state_0_1;
					}
					goto IL_0065;
				__obf_state_0_2:
					{
						return (byte)(0) != 0;
					}
				IL_0065:
					goto __obf_state_0_2;


			}

			public static bool AssetExists(string key)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						if (assetExistCache.TryGetValue(key, out var flag))
						{
							return flag;
						}
						break;
					}
					case 0:
					{
						bool flag = ResLoader.LocateAsset((string)(key));
						assetExistCache[key] = flag;
						return flag;
					}
					}
					num = 0;
				}
			}

			public unsafe static bool LocateAsset(string key)
			{
				int num = 0;
				IList<IResourceLocation> list = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = (Application.isPlaying ? 1 : 2);
						break;
					case 2:
						return (byte)(0) != 0;
					case 1:
					{
						using (IEnumerator<IResourceLocator> enumerator = Addressables.ResourceLocators.GetEnumerator())
						{
							while (true)
							{
								IL_009c:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0064;
										}
										num = 2;
										continue;
									case 1:
										return (byte)(1) != 0;
									}
									if (((IResourceLocator)(enumerator.Current)).Locate((key), (Type)(null), out *(IList<IResourceLocation>*)((UIntPtr)(&list))))
									{
										num = 1;
										continue;
									}
									goto IL_009c;
									continue;
									end_IL_0064:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					}
				}
			}

			internal static void LogIfOffMainThread(string loaderName, string path, Type loadType, string phase)
			{
				if (s_offMainThreadLogged)
				{
					return;
				}
				int num = 4;
				string[] array6 = default;
				string[] array5 = default;
				int num4 = default;
				string[] array2 = default;
				string[] array3 = default;
				int num2 = default;
				object obj = default;
				while (true)
				{
					string[] array7;
					string[] array8;
					int num5;
					object obj2;
					switch (num)
					{
					case 3:
						array7 = array6;
						array8 = array5;
						num5 = num4;
						obj2 = loadType.FullName;
						goto IL_0116;
					case 2:
						array7 = array6;
						array8 = array5;
						num5 = num4;
						obj2 = null;
						goto IL_0116;
					default:
						if (ThreadBoundary.IsMainThread)
						{
							return;
						}
						num = 0;
						break;
					case 0:
					{
						s_offMainThreadLogged = (byte)(1) != 0;
						string[] array4 = new string[10];
						array4[ExprUtility.Multiply((-1691519837), (0))] = "[ResLoader][OffMainThread] phase=";
						array4[ExprUtility.Xor((-2097817526), (-2097817525))] = phase;
						array4[2] = ", loader=";
						array4[3] = loaderName;
						array4[4] = ", path=";
						array4[5] = path;
						array4[6] = ", type=";
						int num3 = 7;
						if ((object)loadType == null)
						{
							num4 = num3;
							array5 = array4;
							array6 = array4;
							num = 2;
						}
						else
						{
							num4 = num3;
							array5 = array4;
							array6 = array4;
							num = 3;
						}
						break;
					}
					case 1:
						{
							string[] array = array2;
							array3[num2] = (string)obj;
							array[8] = ", ";
							array[9] = $"threadId={Thread.CurrentThread.ManagedThreadId}, threadName={Thread.CurrentThread.Name}\n{Environment.StackTrace}";
							Log.Error((string)(string.Concat(array)));
							return;
						}
						IL_0116:
						obj = obj2;
						num2 = num5;
						array3 = array8;
						array2 = array7;
						num = 1;
						break;
					}
				}
			}

			public static void HandleLoadFailed(string path, string loaderName = null)
			{
				int num = 2;
				object obj3 = default;
				object obj4 = default;
				object obj6 = default;
				object obj8 = default;
				Action action = default;
				object obj2 = default;
				object obj = default;
				while (true)
				{
					object obj9;
					object obj7;
					object obj5;
					string text;
					object obj11;
					object obj10;
					Action action2;
					switch (num)
					{
					default:
						obj9 = "[ResLoader] 资源加载失败: ";
						obj7 = path;
						obj5 = ", loader=";
						text = loaderName;
						if (text == null)
						{
							obj3 = text;
							obj4 = obj5;
							obj6 = obj7;
							obj8 = obj9;
							num = 6;
							break;
						}
						goto IL_0125;
					case 4:
						obj11 = "提示";
						obj10 = "资源加载失败，请重启修复资源";
						action2 = <>c.<>9__21_0;
						if (action2 == null)
						{
							action = action2;
							obj2 = obj10;
							obj = obj11;
							num = 7;
							break;
						}
						goto IL_0146;
					case 7:
						obj11 = obj;
						obj10 = obj2;
						action2 = (<>c.<>9__21_0 = () =>
						{
							Application.Quit();
						});
						goto IL_0146;
					case 6:
						obj9 = obj8;
						obj7 = obj6;
						obj5 = obj4;
						text = "<unknown>";
						goto IL_0125;
					case 1:
						Log.Error((string)((string)obj8 + (string)obj6 + (string)obj4 + (string)obj3));
						if (!PatchOptions.EnableResLoadRepair)
						{
							return;
						}
						num = 3;
						break;
					case 3:
						ResLoadRepairFlag.SetResLoadFailed();
						if (!s_repairPopupShown)
						{
							num = 5;
							break;
						}
						return;
					case 5:
						s_repairPopupShown = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						if (!PatchOptions.EnableResLoadRepairPopup)
						{
							return;
						}
						num = 4;
						break;
					case 0:
						{
							NativeDialog.ShowOk((string)(obj), (string)(obj2), (Action)(action));
							return;
						}
						IL_0125:
						obj3 = text;
						obj4 = obj5;
						obj6 = obj7;
						obj8 = obj9;
						num = 1;
						break;
						IL_0146:
						action = action2;
						obj2 = obj10;
						obj = obj11;
						num = 0;
						break;
					}
				}
			}

			public static void Prepare(int count)
			{
				int num2 = default;
							goto __obf_state_1_default;
				__obf_state_1_1:
					((ObjectPool<AssetLoadItem>)(s_loadItemPool)).Release((AssetLoadItem)(new AssetLoadItem()));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b1;
				__obf_state_1_3:
					if (((ObjectPool<AssetLoadItem>)(s_loadItemPool)).CountAll > count - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					goto __obf_state_1_4;
				__obf_state_1_default:
					if (count <= 0)
					{
						return;
					}
					goto __obf_state_1_3;
				__obf_state_1_2:
					if (num2 >= count)
					{
						return;
					}
					goto __obf_state_1_1;
				__obf_state_1_4:
					{
						num2 = 0;
						goto IL_00b1;
					}
				IL_00b1:
					goto __obf_state_1_2;


			}

			private bool CanAcceptLoadRequest(string operation)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(1) != 0;
					default:
						num = ((!((ALoader)(this)).IsActive) ? 2 : 0);
						break;
					case 2:
						Log.Warning((string)($"[ResLoader] {operation} ignored, loader is not active: name={Name}, state={((ALoader)(this)).LifecycleState}"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			public override T Load<T>(string path)
			{
				ResLoader.LogIfOffMainThread((string)(Name), (string)(path), (Type)(typeof(T)), (string)("Load"));
				if (!((ResLoader)(this)).CanAcceptLoadRequest((string)("Load")))
				{
					return null;
				}
				if (string.IsNullOrEmpty(path))
				{
					Log.Error((string)("[ResLoader] AddLoadTask: 路径为空"));
					return null;
				}
				if (m_loadState == (ELoadState)2)
				{
					Log.Error((string)("[ResLoader] Load: 当前正在加载中"));
					return null;
				}
				if (((HashSet<string>)(resCache)).Contains((string)(path)))
				{
					((ALoader)(this)).OnAssetLoaded((string)(path));
					return AssetCache.GetCachedAssetAutoLoad<T>(path);
				}
				if (AssetCache.GetCacheObject((string)(path)) != null)
				{
					AssetCache.Borrow((string)(path));
					((HashSet<string>)(resCache)).Add((string)(path));
					((ALoader)(this)).OnAssetLoaded((string)(path));
					return AssetCache.GetCachedAssetAutoLoad<T>(path);
				}
				AssetLoadItem assetLoadItem = null;
				try
				{
					assetLoadItem = ((ObjectPool<AssetLoadItem>)(s_loadItemPool)).Get();
					assetLoadItem.path = path;
					if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(path)).FileIndex != -1)
					{
						return SerializedPrefabMap.LoadFunc(assetLoadItem) as T;
					}
					if (ALoader.IsConfigPath((string)(path)))
					{
						T val = Singleton<ConfigComponent>.Instance.Load<T>(assetLoadItem);
						AssetCache.StoreContent((ObjectInfo)(AssetCache.Borrow((string)(path))), (string)(path), (val));
						((HashSet<string>)(resCache)).Add((string)(path));
						((ALoader)(this)).OnAssetLoaded((string)(path));
						return val;
					}
					T val2 = null;
					if (val2 == null)
					{
						val2 = Addressables.LoadAssetAsync<T>(path).WaitForCompletion();
					}
					if (val2 == null)
					{
						ResLoader.HandleLoadFailed((string)(path), (string)(Name));
						return null;
					}
					AssetCache.StoreContent((ObjectInfo)(AssetCache.Borrow((string)(path))), (string)(path), (val2));
					((HashSet<string>)(resCache)).Add((string)(path));
					((ALoader)(this)).OnAssetLoaded((string)(path));
					return val2;
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError((ex));
					ResLoader.HandleLoadFailed((string)(path), (string)(Name));
				}
				finally
				{
					if (assetLoadItem != null)
					{
						((ObjectPool<AssetLoadItem>)(s_loadItemPool)).Release((AssetLoadItem)(assetLoadItem));
					}
				}
				return null;
			}

			private LoadBatch EnsureBuilding()
			{
				int num = 2;
				LoadBatch result = default;
				while (true)
				{
					LoadBatch loadBatch;
					switch (num)
					{
					case 1:
						loadBatch = (_building = ((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Get());
						goto IL_0052;
					default:
						loadBatch = _building;
						if (loadBatch == null)
						{
							result = loadBatch;
							num = 1;
							break;
						}
						goto IL_0052;
					case 0:
						{
							return result;
						}
						IL_0052:
						result = loadBatch;
						num = 0;
						break;
					}
				}
			}

			private static void Reserve(List<AssetLoadItem> list, int extra)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = list.Count + extra;
						if (list.Capacity < num2)
						{
							break;
						}
						return;
					case 0:
						list.Capacity = num2;
						return;
					}
					num = 0;
				}
			}

			public override void AddLoadTask(List<string> pathList)
			{
				int num = 7;
				int num2 = default;
				int num4 = default;
				int num3 = default;
				int num5 = default;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0102;
					case 3:
						((ALoader)(this)).AddLoadTask((string)(pathList[num4]));
						num4 += 1;
						goto IL_003f;
					case 10:
						num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					case 8:
						num = ((num2 >= pathList.Count) ? 1 : 0);
						continue;
					case 6:
						num5 = ExprUtility.Add((num5), (1));
						break;
					case 9:
						if (num4 >= pathList.Count)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
					{
						LoadBatch loadBatch = ((ResLoader)(this)).EnsureBuilding();
						ResLoader.Reserve((List<AssetLoadItem>)(loadBatch.configItems), (num3));
						ResLoader.Reserve((List<AssetLoadItem>)(loadBatch.assetItems), (num5));
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_003f;
					}
					case 2:
						num3 = 0;
						num5 = 0;
						num2 = 0;
						goto IL_0102;
					case 5:
						num = ((!ALoader.IsConfigPath((string)(text))) ? 6 : 10);
						continue;
					case 0:
						text = pathList[num2];
						if (!string.IsNullOrEmpty(text))
						{
							num = 5;
							continue;
						}
						break;
					default:
						{
							if (!((ResLoader)(this)).CanAcceptLoadRequest((string)("AddLoadTask")) || pathList == null)
							{
								return;
							}
							num = 2;
							continue;
						}
						IL_0102:
						num = 8;
						continue;
						IL_003f:
						num = 9;
						continue;
					}
					num = 4;
				}
			}

			public override void AddLoadTask(string path)
			{
				((ResLoader)(this)).AddLoadTask<object>((string)(path), (Action<string>)(null));
			}

			public override void AddLoadTask<T>(string path)
			{
				AddLoadTask<T>(path, null);
			}

			public override void AddLoadTask(string path, Action<string> onLoaded)
			{
				((ResLoader)(this)).AddLoadTask<object>((string)(path), (Action<string>)(onLoaded));
			}

			public void AddLoadTask<T>(string path, Action<string> onLoaded)
			{
				if (((ResLoader)(this)).CanAcceptLoadRequest((string)("AddLoadTask")))
				{
					if (string.IsNullOrEmpty(path))
					{
						Log.Error((string)("[ResLoader] AddLoadTask: 路径为空"));
					}
					else
					{
						((ResLoader)(this)).AddLoadItemToBatch((ResLoader.LoadBatch)(((ResLoader)(this)).EnsureBuilding()), (string)(path), (Type)(typeof(T)), (Action<string>)(onLoaded));
					}
				}
			}

			private void AddLoadItemToBatch(LoadBatch batch, string path, Type loadType, Action<string> onLoaded)
			{
				int num = 5;
				List<AssetLoadItem> list4 = default;
				AssetLoadItem assetLoadItem = default;
				List<AssetLoadItem> list5 = default;
				List<AssetLoadItem> list8 = default;
				bool flag = default;
				List<AssetLoadItem> list3 = default;
				List<AssetLoadItem> list = default;
				while (true)
				{
					List<AssetLoadItem> list9;
					List<AssetLoadItem> list10;
					List<AssetLoadItem> list6;
					switch (num)
					{
					case 11:
						list9 = list4;
						assetLoadItem.LoadFunc = Singleton<ConfigComponent>.Instance.LoadAsync;
						goto IL_024e;
					case 6:
						((ALoader)(this)).OnAssetLoaded((string)(path));
						return;
					case 0:
					{
						list10 = list5;
						assetLoadItem = ((ObjectPool<AssetLoadItem>)(s_loadItemPool)).Get();
						assetLoadItem.path = path;
						assetLoadItem.loaderName = Name;
						AssetLoadItem assetLoadItem2 = assetLoadItem;
						assetLoadItem2.OnFinish = (Action<string>)Delegate.Combine(assetLoadItem2.OnFinish, new Action<string>(Process));
						if (onLoaded != null)
						{
							list8 = list10;
							num = 12;
							break;
						}
						goto IL_020d;
					}
					case 1:
						if (!((HashSet<string>)(batch.paths)).Add((string)(path)))
						{
							return;
						}
						num = 9;
						break;
					case 9:
						flag = ALoader.IsConfigPath((string)(path));
						if (flag)
						{
							list6 = batch.configItems;
							goto IL_01f4;
						}
						num = 10;
						break;
					case 2:
						list9 = list4;
						assetLoadItem.loadType = loadType;
						assetLoadItem.LoadFunc = LoadAssetAsync;
						goto IL_024e;
					case 12:
						list10 = list8;
						assetLoadItem.OnFinishSuccess = onLoaded;
						goto IL_020d;
					default:
						num = ((!((HashSet<string>)(resCache)).Contains((string)(path))) ? 1 : 6);
						break;
					case 7:
						list9 = list3;
						assetLoadItem.LoadFunc = SerializedPrefabMap.LoadAsyncFunc;
						assetLoadItem.ReleaseFunc = SerializedPrefabMap.ReleaseFunc;
						assetLoadItem.cacheResult = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_024e;
					case 4:
					{
						List<AssetLoadItem> list7 = list8;
						short fileIndex = SerializedPrefabMap.GetSerializeFileInfoByName((string)(path)).FileIndex;
						assetLoadItem.cacheResult = (byte)(1) != 0;
						if (fileIndex != -1)
						{
							list3 = list7;
							num = 7;
						}
						else
						{
							list3 = list7;
							num = 3;
						}
						break;
					}
					case 10:
						list6 = batch.assetItems;
						goto IL_01f4;
					case 3:
					{
						List<AssetLoadItem> list2 = list3;
						if (!flag)
						{
							list4 = list2;
							num = 2;
						}
						else
						{
							list4 = list2;
							num = 11;
						}
						break;
					}
					case 8:
						{
							list.Add(assetLoadItem);
							batch.totalTaskCount = ExprUtility.Add((batch.totalTaskCount), (1));
							return;
						}
						IL_01f4:
						list5 = list6;
						num = 0;
						break;
						IL_024e:
						list = list9;
						num = 8;
						break;
						IL_020d:
						list8 = list10;
						num = 4;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<StartLoadTaskAsync>d__33))]
			public unsafe override ETTask StartLoadTaskAsync(Action<float> onProgress)
			{
				<StartLoadTaskAsync>d__33 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.onProgress = onProgress;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ResLoader.<StartLoadTaskAsync>d__33*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			private void Kick(LoadBatch batch)
			{
				_running = batch;
				m_loadState = (ELoadState)2;
				((ETTask)(((ResLoader)(this)).RunBatch((ResLoader.LoadBatch)(batch)))).Coroutine();
			}

			public bool ContainsRes(string path)
			{
				return ((HashSet<string>)(resCache)).Contains((string)(path));
			}

			public bool ContainsRes(List<string> resList)
			{
				int num = 5;
				int num2 = default;
				bool result = default;
				int num3 = default;
				int num5 = default;
				while (true)
				{
					int num4;
					switch (num)
					{
					case 2:
					{
						string text = resList[num2];
						num = ((!((HashSet<string>)(resCache)).Contains((string)(text))) ? 3 : 6);
						continue;
					}
					case 6:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0069;
					default:
						result = (byte)(1) != 0;
						if (resList != null)
						{
							num4 = resList.Count;
							goto IL_010d;
						}
						num = 1;
						continue;
					case 0:
						num3 = num5;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0069;
					case 3:
						result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						break;
					case 1:
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_010d;
					case 4:
						{
							if (num2 < num3)
							{
								num = 2;
								continue;
							}
							break;
						}
						IL_0069:
						num = 4;
						continue;
						IL_010d:
						num5 = num4;
						num = 0;
						continue;
					}
					break;
				}
				return result;
			}

			public void GetUnCached(List<string> pathList, List<string> uncacheList)
			{
				int num;
				if (pathList != null)
				{
					num = pathList.Count;
					goto IL_00c3;
				}
				int num2 = 2;
				goto IL_0008;
				IL_00c3:
				int num3 = num;
				num2 = 4;
				goto IL_0008;
				IL_0008:
				string text = default;
				int num4 = default;
				int num5 = default;
				while (true)
				{
					switch (num2)
					{
					case 1:
						uncacheList.Add(text);
						goto IL_005c;
					case 0:
						if (num4 >= num5)
						{
							return;
						}
						num2 = 3;
						continue;
					case 3:
						text = pathList[num4];
						if (!((HashSet<string>)(resCache)).Contains((string)(text)))
						{
							num2 = 1;
							continue;
						}
						goto IL_005c;
					case 4:
						num5 = num3;
						num4 = 0;
						goto IL_0095;
					case 5:
						{
							num4 += 1;
							goto IL_0095;
						}
						IL_0095:
						num2 = 0;
						continue;
						IL_005c:
						num2 = 5;
						continue;
					}
					break;
				}
				num = 0;
				goto IL_00c3;
			}

			public void StopLoadTask()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						((ResLoader)(this)).DiscardBuilding();
						((ResLoader)(this)).CancelQueuedBatches();
						num = ((_running == null) ? 0 : 1);
						break;
					case 0:
						m_loadState = (ELoadState)3;
						return;
					case 1:
						_running.cancelled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						_running.progress = null;
						ResLoader.MarkCancel((List<AssetLoadItem>)(_running.configItems));
						ResLoader.MarkCancel((List<AssetLoadItem>)(_running.assetItems));
						((LoaderQueue)(LoaderQueue.Instance)).BreakLoadTask((ResLoader)(this));
						return;
					}
				}
			}

			public override void RequestRecycle()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.Warning((string)($"[ResLoader] Recycle request ignored, loader is not releasing: name={Name}, state={((ALoader)(this)).LifecycleState}"));
						return;
					default:
						num = ((!((ALoader)(this)).IsReleasing) ? 2 : 1);
						break;
					case 1:
						((ResLoader)(this)).StopLoadTask();
						((ResLoader)(this)).CompleteRecycleIfNeeded();
						return;
					}
				}
			}

			private static void MarkCancel(List<AssetLoadItem> items)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 >= items.Count)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num2 = 0;
						break;
					case 0:
						items[num2].cancel = (byte)(1) != 0;
						num2 = ExprUtility.Add((num2), (1));
						break;
					}
					num = 2;
				}
			}

			private void ReleaseLoadItems(List<AssetLoadItem> items)
			{
				switch (0)
				{
				}
				List<AssetLoadItem>.Enumerator enumerator = items.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0046:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 1;
								continue;
							}
							AssetLoadItem current = enumerator.Current;
							((ObjectPool<AssetLoadItem>)(s_loadItemPool)).Release((AssetLoadItem)(current));
							goto IL_0046;
							continue;
							end_IL_0029:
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
				}
				items.Clear();
			}

			private void DiscardBuilding()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_building == null)
						{
							return;
						}
						break;
					case 0:
						((ResLoader)(this)).ReleaseLoadItems((List<AssetLoadItem>)(_building.configItems));
						((ResLoader)(this)).ReleaseLoadItems((List<AssetLoadItem>)(_building.assetItems));
						((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Release((ResLoader.LoadBatch)(_building));
						_building = null;
						return;
					}
					num = 0;
				}
			}

			private void CancelQueuedBatches()
			{
				ETTask eTTask = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 3:
							((ETTask)(eTTask)).SetResult();
							break;
						default:
						{
							LoadBatch loadBatch = _queue.Dequeue();
							loadBatch.cancelled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ResLoader)(this)).ReleaseLoadItems((List<AssetLoadItem>)(loadBatch.configItems));
							((ResLoader)(this)).ReleaseLoadItems((List<AssetLoadItem>)(loadBatch.assetItems));
							ETTask completionTcs = loadBatch.completionTcs;
							loadBatch.completionTcs = null;
							((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Release((ResLoader.LoadBatch)(loadBatch));
							if (completionTcs == null)
							{
								eTTask = completionTcs;
								num = 1;
							}
							else
							{
								eTTask = completionTcs;
								num = 3;
							}
							continue;
						}
						case 1:
							break;
						case 0:
							if (_queue.Count > 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						break;
					}
				}
			}

			private void CompleteRecycleIfNeeded()
			{
				int num = 0;
				LoaderComponent loaderComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						loaderComponent = Singleton<LoaderComponent>.Instance;
						num = ((loaderComponent == null) ? 4 : 3);
						break;
					case 1:
						if (!((ALoader)(this)).IsLoading)
						{
							num = 2;
							break;
						}
						return;
					default:
						if (!((ALoader)(this)).IsReleasing)
						{
							return;
						}
						num = 1;
						break;
					case 4:
						((ALoader)(this)).MarkFaulted();
						Log.Error((string)("[ResLoader] Recycle failed, LoaderComponent is unavailable."));
						return;
					case 3:
						((LoaderComponent)(loaderComponent)).TryRecycleToPool((ALoader)(this));
						return;
					}
				}
			}

			private unsafe Exception ReleaseCachedRes()
			{
				switch (0)
				{
				default:
				{
					Exception ex = null;
					HashSet<string>.Enumerator enumerator = resCache.GetEnumerator();
					try
					{
						Exception ex3 = default;
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								try
								{
									switch (0)
									{
									}
									AssetCache.Return((string)(text));
								}
								catch (Exception ex2)
								{
									int num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											ex3 = ex2;
											if (ex == null)
											{
												ex = ex3;
											}
											goto IL_00a4;
										case 0:
											Log.Error((string)($"[ResLoader] Return cached resource failed: loader={Name}, asset={text}, error={ex3}"));
											break;
										}
										break;
										IL_00a4:
										num = 0;
									}
								}
								continue;
							}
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
						((HashSet<string>)(resCache)).Clear();
						((ALoader)(this)).ClearEviction();
						return ex;
					}
				}
				}
			}

			public void Unload(string path)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						AssetCache.Return((string)(path));
						((HashSet<string>)(resCache)).Remove((string)(path));
						((ALoader)(this)).RemoveFromEviction((string)(path));
						return;
					}
					if (((HashSet<string>)(resCache)).Contains((string)(path)))
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			public void Unload(List<string> res_list)
			{
				int num = 2;
				int count = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						count = res_list.Count;
						num2 = 0;
						break;
					case 1:
						if (num2 < count)
						{
							num = 0;
							continue;
						}
						return;
					case 0:
						((ResLoader)(this)).Unload((string)(res_list[num2]));
						num2 += 1;
						break;
					}
					num = 1;
				}
			}

			public void UnloadAll()
			{
				try
				{
					switch (0)
					{
					default:
						((ResLoader)(this)).StopLoadTask();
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
						Log.Error((string)($"[ResLoader] UnloadAll failed to stop loading: loader={Name}, error={arg}"));
						break;
					}
					}
				}
				int num = 1;
				Exception ex2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						Log.Error((string)($"[ResLoader] UnloadAll completed with resource return failures: loader={Name}, error={ex2}"));
						return;
					}
					ex2 = ((ResLoader)(this)).ReleaseCachedRes();
					if (ex2 != null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			protected override void UnloadAsset(string path)
			{
				((ResLoader)(this)).Unload((string)(path));
			}

			public override void Clear()
			{
				Exception ex = null;
				try
				{
					switch (0)
					{
					default:
						((ResLoader)(this)).StopLoadTask();
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					default:
					{
						Exception ex3 = ex2;
						ex = ex3;
						Log.Error((string)($"[ResLoader] Stop load task failed while clearing: loader={Name}, error={ex3}"));
						break;
					}
					}
				}
				int num = 1;
				Exception ex4 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						Exception[] array = new Exception[2];
						array[0] = ex;
						array[1] = ex4;
						throw new AggregateException("ResLoader clear failed.", array);
					}
					case 3:
						throw new InvalidOperationException("ResLoader failed to stop loading while clearing.", ex);
					case 0:
						throw new InvalidOperationException("ResLoader failed to return cached resources while clearing.", ex4);
					}
					ex4 = ((ResLoader)(this)).ReleaseCachedRes();
					m_loadState = (ELoadState)3;
					IsPinned = (byte)(0) != 0;
					if (ex != null && ex4 != null)
					{
						num = 2;
					}
					else if (ex == null)
					{
						if (ex4 == null)
						{
							return;
						}
						num = 0;
					}
					else
					{
						num = 3;
					}
				}
			}

			[AsyncStateMachine(typeof(<WaitForFinish>d__51))]
			public unsafe ETTask WaitForFinish()
			{
				<WaitForFinish>d__51 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ResLoader.<WaitForFinish>d__51*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			private static void CollectUncached(List<AssetLoadItem> items, List<AssetLoadItem> pending)
			{
				switch (0)
				{
				default:
				{
					List<AssetLoadItem>.Enumerator enumerator = items.GetEnumerator();
					try
					{
						AssetLoadItem current = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									pending.Add(current);
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if (!((AssetLoadItem)(current)).TryBorrowCachedAsset())
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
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
				}
				}
			}

			[AsyncStateMachine(typeof(<RunBatch>d__53))]
			private unsafe ETTask RunBatch(LoadBatch batch)
			{
				<RunBatch>d__53 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.batch = batch;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ResLoader.<RunBatch>d__53*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			private void CommitLoadedRes(List<AssetLoadItem> items)
			{
				int num = 1;
				AssetLoadItem assetLoadItem = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ALoader)(this)).OnAssetLoaded((string)(assetLoadItem.path));
						goto IL_0072;
					case 4:
						assetLoadItem = items[num2];
						if (assetLoadItem.borrowed)
						{
							num = 2;
							continue;
						}
						goto IL_0072;
					case 5:
						if (num2 < items.Count)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						AssetCache.Return((string)(assetLoadItem.path));
						goto IL_008c;
					default:
						num2 = 0;
						break;
					case 2:
						if (!((HashSet<string>)(resCache)).Add((string)(assetLoadItem.path)))
						{
							num = 0;
							continue;
						}
						goto IL_008c;
					case 6:
						{
							num2 += 1;
							break;
						}
						IL_0072:
						num = 6;
						continue;
						IL_008c:
						num = 3;
						continue;
					}
					num = 5;
				}
			}

			private void ReturnBorrowed(List<AssetLoadItem> items)
			{
				int num2 = default;
							goto __obf_state_2_default;
				__obf_state_2_1:
					if (num2 >= items.Count)
					{
						return;
					}
					goto __obf_state_2_4;
				__obf_state_2_3:
					num2 += 1;
					goto IL_00a8;
				__obf_state_2_4:
					if (items[num2].borrowed)
					{
						goto __obf_state_2_2;
					}
					goto IL_009d;
				__obf_state_2_2:
					AssetCache.Return((string)(items[num2].path));
					items[num2].borrowed = (byte)(0) != 0;
					goto IL_009d;
				__obf_state_2_default:
					{
						num2 = 0;
						goto IL_00a8;
					}
				IL_009d:
					goto __obf_state_2_3;
				IL_00a8:
					goto __obf_state_2_1;


			}

			private void OnBatchDone(LoadBatch batch)
			{
				int num = 6;
				ETTask completionTcs = default;
				while (true)
				{
					switch (num)
					{
					default:
						m_loadState = (ELoadState)3;
						completionTcs = batch.completionTcs;
						batch.completionTcs = null;
						((ObjectPool<ResLoader.LoadBatch>)(s_batchPool)).Release((ResLoader.LoadBatch)(batch));
						num = ((!((ALoader)(this)).IsReleasing) ? 4 : 3);
						break;
					case 7:
						_running = null;
						if (completionTcs != null)
						{
							num = 8;
							break;
						}
						return;
					case 0:
						((ETTask)(completionTcs)).SetResult();
						return;
					case 1:
					{
						LoadBatch loadBatch = _queue.Dequeue();
						((ResLoader)(this)).Kick((ResLoader.LoadBatch)(loadBatch));
						if (completionTcs != null)
						{
							num = 0;
							break;
						}
						return;
					}
					case 2:
						((ResLoader)(this)).CompleteRecycleIfNeeded();
						return;
					case 5:
						((ETTask)(completionTcs)).SetResult();
						goto IL_003a;
					case 8:
						((ETTask)(completionTcs)).SetResult();
						return;
					case 4:
						num = ((_queue.Count > 0) ? 1 : 7);
						break;
					case 3:
						{
							_running = null;
							((ResLoader)(this)).CancelQueuedBatches();
							if (completionTcs != null)
							{
								num = 5;
								break;
							}
							goto IL_003a;
						}
						IL_003a:
						num = 2;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<LoadAssetAsync>d__57))]
			private static ETTask LoadAssetAsync(AssetLoadItem item)
			{
				<LoadAssetAsync>d__57 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.item = item;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}

			private void Process(string path)
			{
				int num = 0;
				Action<float> action = default;
				LoadBatch running = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						action((float)running.completedCount / (float)running.totalTaskCount);
						return;
					case 2:
						return;
					case 4:
					{
						Action<float> progress = running.progress;
						if (progress == null)
						{
							action = progress;
							num = 2;
						}
						else
						{
							action = progress;
							num = 3;
						}
						break;
					}
					default:
						((LoaderQueue)(LoaderQueue.Instance)).UpdateLoadState();
						running = _running;
						if (running == null)
						{
							return;
						}
						num = 1;
						break;
					case 1:
					{
						LoadBatch loadBatch = running;
						loadBatch.completedCount = ExprUtility.Add((loadBatch.completedCount), (1));
						if (running.totalTaskCount > 0)
						{
							num = 4;
							break;
						}
						return;
					}
					}
				}
			}

			public unsafe override string ToString()
			{
				switch (0)
				{
				default:
				{
					StringBuilder stringBuilder = new StringBuilder();
					HashSet<string>.Enumerator enumerator = resCache.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007d:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_0034;
									}
									num = 1;
									continue;
								}
								string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								stringBuilder.Append(text + " ");
								goto IL_007d;
								continue;
								end_IL_0034:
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
					return 0 switch
					{
						_ => stringBuilder.ToString(), 
					};
				}
				}
			}
		}
}

namespace Game.BaseExt.Module.Loader
{
	public class ConfigComponent : Singleton<ConfigComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<AssetLoadItem> loadItems;

			public ConfigComponent <>4__this;

			private PooledObject<List<Task>> <__listTasks>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ConfigComponent configComponent = <>4__this;
				try
				{
					List<Task> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__listTasks>5__2 = ListPool<Task>.Get(out *(List<Task>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							List<AssetLoadItem>.Enumerator enumerator = loadItems.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00f1:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a0;
											}
											num2 = 1;
											continue;
										}
										ConfigComponent configComponent2 = configComponent;
										AssetLoadItem loadItem = enumerator.Current;
										Task item = Task.Run(() =>
										{
											((ConfigComponent)(configComponent2)).LoadOneInThread((AssetLoadItem)(loadItem));
										});
										list.Add(item);
										goto IL_00f1;
										continue;
										end_IL_00a0:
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
									default:
										if (num < 0)
										{
											goto IL_0122;
										}
										break;
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0122:
									num2 = 1;
								}
							}
							num2 = 1;
						}
						else
						{
							num2 = 2;
						}
						TaskAwaiter taskAwaiter = default;
						AssetLoadItem current = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							default:
								taskAwaiter = Task.WhenAll(list.ToArray()).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01c4;
							case 2:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_01c4;
							case 3:
								{
									taskAwaiter.GetResult();
									List<AssetLoadItem>.Enumerator enumerator = loadItems.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0297:
											num2 = 2;
											while (true)
											{
												switch (num2)
												{
												case 0:
													AssetCache.StoreContent((ObjectInfo)(AssetCache.Borrow((string)(current.path))), (string)(current.path), (current.obj));
													break;
												case 2:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_022d;
												default:
													current = enumerator.Current;
													if (!current.cancel)
													{
														num2 = 0;
														continue;
													}
													break;
												}
												goto IL_0297;
												continue;
												end_IL_022d:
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
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < 0)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											break;
										}
									}
									break;
								}
								IL_01c4:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0347;
								}
								break;
							case 1:
								((IDisposable)<__listTasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0347:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__listTasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__listTasks>5__2 = default;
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
		private struct <LoadAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ConfigComponent <>4__this;

			public AssetLoadItem loadItem;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ConfigComponent configComponent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ConfigComponent)(configComponent)).LoadOneInMainThreadAsync((AssetLoadItem)(loadItem)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0089;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0089:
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
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <LoadOneInMainThreadAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssetLoadItem loadItem;

			private string <relativePath>5__2;

			private AsyncOperationHandle<TextAsset> <handle>5__3;

			private TaskAwaiter<TextAsset> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 13 : 3);
					TaskAwaiter<TextAsset> taskAwaiter = default;
					TextAsset textAsset = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (loadItem.obj == null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0030;
						default:
							<relativePath>5__2 = GameCfgPath.Key((string)(loadItem.path));
							num2 = (GameOptions.EnableAALoadDll ? 6 : 0);
							break;
						case 6:
							<handle>5__3 = Addressables.LoadAssetAsync<TextAsset>((<relativePath>5__2));
							taskAwaiter = ((AsyncOperationHandle<TextAsset>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__3)))->Task.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_0211;
						case 9:
							loadItem.obj = PatchPathLayout.ReadBytes((string)(<relativePath>5__2));
							goto IL_0124;
						case 2:
							Log.Error((string)("加载失败： " + <relativePath>5__2));
							goto end_IL_0030;
						case 10:
							num2 = ((!loadItem.path.EndsWith(".bytes", (StringComparison)(4))) ? 12 : 14);
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<TextAsset>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 4:
							loadItem.obj = PatchPathLayout.ReadText((string)(<relativePath>5__2));
							goto IL_0124;
						case 13:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0211;
						case 11:
							taskAwaiter.GetResult();
							textAsset = ((AsyncOperationHandle<TextAsset>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__3)))->Result;
							num2 = ((UnityEngine.Object)(textAsset) == (UnityEngine.Object)(null) ? 5 : 10);
							break;
						case 8:
							<handle>5__3 = default;
							goto end_IL_0030;
						case 5:
							Log.Error((string)("加载失败： " + <relativePath>5__2));
							goto end_IL_0030;
						case 14:
							loadItem.obj = ((TextAsset)(textAsset)).bytes;
							goto IL_0165;
						case 12:
							loadItem.obj = ((TextAsset)(textAsset)).text;
							Addressables.Release((TextAsset)(textAsset));
							goto IL_0165;
						case 0:
							{
								num2 = ((!loadItem.path.EndsWith(".bytes", (StringComparison)(4))) ? 4 : 9);
								break;
							}
							IL_0124:
							num2 = 7;
							break;
							IL_0165:
							num2 = 8;
							break;
							IL_0211:
							num2 = 11;
							break;
						}
						continue;
						end_IL_0030:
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
					<relativePath>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<relativePath>5__2 = null;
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

		public T Load<T>(AssetLoadItem loadItem) where T : class
		{
			((ConfigComponent)(this)).LoadOneInMainThread((AssetLoadItem)(loadItem));
			return loadItem.obj as T;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__1))]
		public unsafe ETTask LoadAsync(List<AssetLoadItem> loadItems)
		{
			<LoadAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.loadItems = loadItems;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ConfigComponent.<LoadAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__2))]
		public unsafe ETTask LoadAsync(AssetLoadItem loadItem)
		{
			<LoadAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.loadItem = loadItem;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ConfigComponent.<LoadAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void LoadOneInThread(AssetLoadItem loadItem)
		{
			switch (0)
			{
			default:
			{
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 4;
					string text = default;
					while (true)
					{
						switch (num)
						{
						case 0:
						{
							string obj2 = File.ReadAllText(text);
							loadItem.obj = obj2;
							return;
						}
						case 1:
							num = ((!File.Exists(text)) ? 5 : 0);
							break;
						case 3:
							num = ((!File.Exists(text)) ? 6 : 2);
							break;
						case 6:
							Log.Error((string)(ZString.Format((string)("{0}配置文件不存在"), (string)(text))));
							return;
						default:
							Monitor.Enter(this, ref lockTaken);
							text = GameCfgPath.Key((string)(loadItem.path));
							num = ((!loadItem.path.EndsWith(".bytes", (StringComparison)(4))) ? 1 : 3);
							break;
						case 2:
						{
							byte[] obj = File.ReadAllBytes(text);
							loadItem.obj = obj;
							return;
						}
						case 5:
							Log.Error((string)(ZString.Format((string)("{0}配置文件不存在"), (string)(text))));
							return;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(this);
					}
				}
			}
			}
		}

		private unsafe void LoadOneInMainThread(AssetLoadItem loadItem)
		{
			int num = 1;
			string text = default;
			TextAsset textAsset = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.Error((string)("加载失败： " + text));
					return;
				case 5:
					num = (loadItem.path.EndsWith(".bytes", (StringComparison)(4)) ? 8 : 7);
					break;
				case 3:
					loadItem.obj = PatchPathLayout.ReadText((string)(text));
					goto IL_011a;
				default:
					text = GameCfgPath.Key((string)(loadItem.path));
					num = ((!GameOptions.EnableAALoadDll) ? 6 : 0);
					break;
				case 0:
				{
					AsyncOperationHandle<TextAsset> asyncOperationHandle = Addressables.LoadAssetAsync<TextAsset>((text));
					textAsset = ((AsyncOperationHandle<TextAsset>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					num = ((!(UnityEngine.Object)(textAsset) == (UnityEngine.Object)(null)) ? 5 : 4);
					break;
				}
				case 7:
					loadItem.obj = ((TextAsset)(textAsset)).text;
					Addressables.Release((TextAsset)(textAsset));
					return;
				case 8:
					loadItem.obj = ((TextAsset)(textAsset)).bytes;
					return;
				case 6:
					num = (loadItem.path.EndsWith(".bytes", (StringComparison)(4)) ? 2 : 3);
					break;
				case 10:
					Log.Error((string)("加载失败： " + text));
					return;
				case 9:
					if (loadItem.obj == null)
					{
						num = 10;
						break;
					}
					return;
				case 2:
					{
						loadItem.obj = PatchPathLayout.ReadBytes((string)(text));
						goto IL_011a;
					}
					IL_011a:
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadOneInMainThreadAsync>d__5))]
		private unsafe ETTask LoadOneInMainThreadAsync(AssetLoadItem loadItem)
		{
			<LoadOneInMainThreadAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loadItem = loadItem;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ConfigComponent.<LoadOneInMainThreadAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}

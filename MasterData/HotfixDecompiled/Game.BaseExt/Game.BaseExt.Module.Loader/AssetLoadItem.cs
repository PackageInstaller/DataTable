namespace Game.BaseExt.Module.Loader
{
		public class AssetLoadItem
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <FinishLoad>d__13 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public AssetLoadItem <>4__this;

				public bool success;

				public bool deferCallback;

				private TaskAwaiter <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					AssetLoadItem assetLoadItem = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 7 : 4);
						TaskAwaiter taskAwaiter = default;
						Action<string> action = default;
						Action<string> action2 = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_011b;
							case 5:
								taskAwaiter = Task.Delay(1).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_011b;
							case 2:
								if (!success)
								{
									goto end_IL_0034;
								}
								num2 = 0;
								continue;
							case 0:
								if (deferCallback)
								{
									num2 = 5;
									continue;
								}
								break;
							default:
							{
								assetLoadItem.state = (ELoadState)3;
								Action<string> onFinish = assetLoadItem.OnFinish;
								if (onFinish == null)
								{
									action = onFinish;
									num2 = 1;
								}
								else
								{
									action = onFinish;
									num2 = 6;
								}
								continue;
							}
							case 1:
								num2 = 2;
								continue;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 6:
								{
									action(assetLoadItem.path);
									goto case 1;
								}
								IL_011b:
								taskAwaiter.GetResult();
								break;
							}
							try
							{
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 0:
										break;
									default:
									{
										Action<string> onFinishSuccess = assetLoadItem.OnFinishSuccess;
										if (onFinishSuccess == null)
										{
											action2 = onFinishSuccess;
											num2 = 0;
										}
										else
										{
											action2 = onFinishSuccess;
											num2 = 1;
										}
										continue;
									}
									case 1:
										action2(assetLoadItem.path);
										break;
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
							break;
							continue;
							end_IL_0034:
							break;
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						}
						Exception ex3 = ex2;
						<>1__state = -2;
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
			private struct <StartLoad>d__14 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public AssetLoadItem <>4__this;

				private object <>u__1;

				private TaskAwaiter <>u__2;

				private object <>7__wrap1;

				private int <>7__wrap2;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					AssetLoadItem assetLoadItem = <>4__this;
					try
					{
						ETTask eTTask = default;
						int num2;
						TaskAwaiter taskAwaiter = default;
						Action<string> action = default;
						switch (num)
						{
						case 3:
							num2 = 20;
							goto IL_0037;
						case 1:
							num2 = 4;
							goto IL_0037;
						case 2:
							num2 = 14;
							goto IL_0037;
						case 0:
							num2 = 2;
							goto IL_0037;
						default:
							num2 = 10;
							goto IL_0037;
						case 4:
						case 5:
						case 6:
						case 7:
							try
							{
								num2 = 17;
								Action<object> action3 = default;
								Action<object> action2 = default;
								while (true)
								{
									switch (num2)
									{
									case 2:
										eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 27;
											break;
										}
										goto IL_09f7;
									case 19:
										eTTask = ((ETTask)(assetLoadItem.LoadFunc(assetLoadItem))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 16;
											break;
										}
										goto IL_0921;
									case 26:
										num2 = ((!assetLoadItem.cacheResult) ? 24 : 7);
										break;
									case 0:
										eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 23;
											break;
										}
										goto IL_0763;
									case 13:
										((ETTask)(eTTask)).GetResult();
										num2 = ((!assetLoadItem.cancel) ? 11 : 6);
										break;
									case 8:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0890;
									case 1:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_09f7;
									case 22:
										action3(assetLoadItem.obj);
										goto case 18;
									case 5:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_0532;
									case 14:
										ResLoader.HandleLoadFailed((string)(assetLoadItem.path), (string)(assetLoadItem.loaderName));
										eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 3;
											break;
										}
										goto IL_0890;
									case 10:
										AssetCache.StoreContent((ObjectInfo)(AssetCache.Borrow((string)(assetLoadItem.path))), (string)(assetLoadItem.path), (assetLoadItem.obj));
										assetLoadItem.borrowed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto IL_0710;
									case 4:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0921;
									default:
										num2 = (num - (4)) switch
										{
											1 => 12, 
											0 => 4, 
											2 => 8, 
											3 => 1, 
											_ => 25, 
										};
										break;
									case 20:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_002b;
									case 12:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0763;
									case 27:
										num = (<>1__state = 7);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 21:
										if (assetLoadItem.cacheResult)
										{
											num2 = 10;
											break;
										}
										goto IL_0710;
									case 18:
									case 28:
										num2 = 0;
										break;
									case 7:
									{
										Action<object> onReleaseAsset = AssetDelegates.OnReleaseAsset;
										if (onReleaseAsset == null)
										{
											action3 = onReleaseAsset;
											num2 = 18;
										}
										else
										{
											action3 = onReleaseAsset;
											num2 = 22;
										}
										break;
									}
									case 15:
										action2(assetLoadItem.obj);
										goto case 18;
									case 23:
										num = (<>1__state = 5);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 3:
										num = (<>1__state = 6);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 24:
									{
										Action<object> releaseFunc = assetLoadItem.ReleaseFunc;
										if (releaseFunc == null)
										{
											action2 = releaseFunc;
											num2 = 28;
										}
										else
										{
											action2 = releaseFunc;
											num2 = 15;
										}
										break;
									}
									case 11:
										num2 = ((assetLoadItem.obj == null) ? 14 : 21);
										break;
									case 9:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_002b;
									case 25:
										if (assetLoadItem.LoadFunc != null)
										{
											num2 = 19;
											break;
										}
										goto end_IL_0532;
									case 6:
										if (assetLoadItem.obj != null)
										{
											num2 = 26;
											break;
										}
										goto case 18;
									case 16:
										{
											num = (<>1__state = 4);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										}
										IL_0890:
										num2 = 20;
										break;
										IL_09f7:
										num2 = 5;
										break;
										IL_0763:
										num2 = 9;
										break;
										IL_0710:
										num2 = 2;
										break;
										IL_0921:
										num2 = 13;
										break;
									}
									continue;
									end_IL_0532:
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									<>7__wrap1 = ex2;
									<>7__wrap2 = 1;
									break;
								}
								}
							}
							num2 = 3;
							break;
						case 8:
							{
								num2 = 0;
								break;
							}
							IL_0037:
							while (true)
							{
								switch (num2)
								{
								case 15:
									goto end_IL_0037;
								case 12:
									<>7__wrap2 = 0;
									break;
								case 4:
									taskAwaiter = <>u__2;
									<>u__2 = default;
									num = (<>1__state = -1);
									goto IL_02e4;
								default:
									ResLoader.LogIfOffMainThread((string)(assetLoadItem.loaderName), (string)(assetLoadItem.path), (Type)(assetLoadItem.loadType), (string)("StartLoad"));
									num2 = ((!assetLoadItem.cancel) ? 21 : 9);
									continue;
								case 19:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0037;
								case 14:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04ea;
								case 21:
									if (assetLoadItem.borrowed)
									{
										num2 = 18;
										continue;
									}
									goto IL_0121;
								case 17:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 16:
									num2 = ((!((AssetLoadItem)(assetLoadItem)).TryBorrowCachedAsset()) ? 12 : 23);
									continue;
								case 20:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0300;
								case 22:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0037;
								case 5:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0037;
								case 13:
									num2 = (assetLoadItem.cancel ? 1 : 16);
									continue;
								case 0:
									num2 = ((assetLoadItem.state != ELoadState.Pending) ? 13 : 11);
									continue;
								case 7:
									action(assetLoadItem.path);
									goto end_IL_0037;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_015e;
								case 1:
									eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)(0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_04ea;
								case 11:
									taskAwaiter = Task.Delay(16).GetAwaiter();
									if (!taskAwaiter.IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_02e4;
								case 8:
									num = (<>1__state = 1);
									<>u__2 = taskAwaiter;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
									return;
								case 23:
									eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)(1))) != 0, (((byte)(1))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 17;
										continue;
									}
									goto IL_0300;
								case 9:
								{
									assetLoadItem.state = (ELoadState)3;
									Action<string> onFinish = assetLoadItem.OnFinish;
									if (onFinish == null)
									{
										action = onFinish;
										num2 = 15;
									}
									else
									{
										action = onFinish;
										num2 = 7;
									}
									continue;
								}
								case 6:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 18:
									{
										eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 19;
											continue;
										}
										goto IL_015e;
									}
									IL_02e4:
									taskAwaiter.GetResult();
									goto IL_0121;
									IL_04ea:
									num2 = 5;
									continue;
									IL_015e:
									num2 = 22;
									continue;
									IL_0121:
									num2 = 0;
									continue;
									IL_0300:
									num2 = 3;
									continue;
								}
								goto case 4;
								continue;
								end_IL_0037:
								break;
							}
							goto end_IL_002b;
						}
						while (true)
						{
							switch (num2)
							{
							case 2:
							{
								Exception ex3 = (Exception)<>7__wrap1;
								Log.Error((string)(ex3.Message + "
	" + ex3.StackTrace));
								ResLoader.HandleLoadFailed((string)(assetLoadItem.path), (string)(assetLoadItem.loaderName));
								eTTask = ((ETTask)(((AssetLoadItem)(assetLoadItem)).FinishLoad((((byte)(0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0bd2;
							}
							default:
							{
								int num3 = <>7__wrap2;
								if (num3 == (1))
								{
									num2 = 2;
									continue;
								}
								goto IL_0b3d;
							}
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto IL_0b3d;
							case 5:
								num = (<>1__state = 8);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0bd2;
							case 4:
								{
									<>7__wrap1 = null;
									break;
								}
								IL_0bd2:
								num2 = 1;
								continue;
								IL_0b3d:
								num2 = 4;
								continue;
							}
							break;
						}
						end_IL_002b:;
					}
					catch (Exception ex4)
					{
						switch (0)
						{
						}
						Exception ex5 = ex4;
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex5));
						return;
					}
					switch (0)
					{
					}
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			public bool cancel;

			public ELoadState state;

			public string path;

			public object obj;

			public Type loadType;

			public string loaderName;

			public bool borrowed;

			public Action<string> OnFinish;

			public Action<string> OnFinishSuccess;

			public Func<AssetLoadItem, ETTask> LoadFunc;

			public Action<object> ReleaseFunc;

			public bool cacheResult = (byte)(1) != 0;

			internal bool TryBorrowCachedAsset()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					default:
						num = ((!AssetCache.HasCachedAsset((string)(path))) ? 2 : 1);
						break;
					case 1:
						AssetCache.Borrow((string)(path));
						borrowed = (byte)(1) != 0;
						return (byte)(1) != 0;
					}
				}
			}

			[AsyncStateMachine(typeof(<FinishLoad>d__13))]
			private unsafe ETTask FinishLoad(bool success, bool deferCallback = true)
			{
				<FinishLoad>d__13 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.success = success;
				obj.deferCallback = deferCallback;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AssetLoadItem.<FinishLoad>d__13*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<StartLoad>d__14))]
			public unsafe ETTask StartLoad()
			{
				<StartLoad>d__14 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AssetLoadItem.<StartLoad>d__14*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}
}

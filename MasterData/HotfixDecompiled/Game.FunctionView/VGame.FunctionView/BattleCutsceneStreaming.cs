namespace VGame.FunctionView
{
	public static class BattleCutsceneStreaming
	{
		private enum ELoadEnd : byte
		{
			Abort,
			Fail,
			Ok
		}

		private enum EPlayResult : byte
		{
			Ready,
			Waited,
			Skipped,
			FinishTimeout,
			Failed
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleCutsceneLoad load;

			public int generation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
					{
						ELoadEnd eLoadEnd;
						int num2;
						try
						{
							num2 = ((num != 0) ? 3 : 1);
							ETTask<ELoadEnd> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<BattleCutsceneStreaming.ELoadEnd>*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									eTTask = ((ETTask<BattleCutsceneStreaming.ELoadEnd>)(BattleCutsceneStreaming.LoadResources((BattleCutsceneLoad)(load), (generation)))).GetAwaiter();
									if (!((ETTask<BattleCutsceneStreaming.ELoadEnd>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0110;
								case 1:
									eTTask = (ETTask<ELoadEnd>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0110;
								case 2:
									{
										eLoadEnd = ((ETTask<BattleCutsceneStreaming.ELoadEnd>)(eTTask)).GetResult();
										break;
									}
									IL_0110:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[BattleCutscene] 加载失败 {0}: {1}"), (string)(load.Path), (Exception)(ex2))));
								eLoadEnd = (ELoadEnd)(1);
								break;
							}
							}
						}
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (generation == BattleCutsceneLoads.Generation)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								BattleCutsceneLoads.Loading -= ExprUtility.Xor((-2097817526), (-2097817525));
								load.DoneTimestamp = Stopwatch.GetTimestamp();
								num2 = (((int)eLoadEnd == 2) ? 0 : 3);
								continue;
							case 0:
								load.State = (EBattleCutsceneLoadState)2;
								BattleCutsceneStreaming.Spawn((BattleCutsceneLoad)(load));
								break;
							case 3:
								load.State = (EBattleCutsceneLoadState)3;
								BattleCutsceneLoads.FailCount = ExprUtility.Add((BattleCutsceneLoads.FailCount), (1));
								break;
							}
							break;
						}
						break;
					}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadResources>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ELoadEnd> <>t__builder;

			public BattleCutsceneLoad load;

			public int generation;

			private ALoader <loader>5__2;

			private long <leaseId>5__3;

			private Cutscene <template>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ELoadEnd eLoadEnd;
				try
				{
					GameObject gameObject = default;
					ETTask eTTask = default;
					ObjectInfo objectInfo = default;
					object obj2 = default;
					LoaderComponent loaderComponent = default;
					VGame.Core.Pool.PooledObject<List<string>> pooledObject;
					List<string> list = default;
					bool flag = default;
					VGame.Core.Pool.PooledObject<List<string>> pooledObject2;
					List<string> list2 = default;
					int num2;
					switch (num)
					{
					default:
						num2 = 1;
						goto IL_0030;
					case 0:
						num2 = 4;
						goto IL_0030;
					case 1:
						num2 = 5;
						goto IL_059f;
					case 2:
						num2 = 7;
						break;
					case 3:
						{
							num2 = 0;
							break;
						}
						IL_0030:
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 14:
								Log.Error((string)(ZString.Format((string)("[BattleCutscene] 拿不到加载器: {0}"), (string)(load.Path))));
								eLoadEnd = (ELoadEnd)(1);
								goto end_IL_0024;
							case 17:
								Log.Error((string)(ZString.Format((string)("[BattleCutscene] prefab 上没有 Cutscene: {0}"), (string)(load.Path))));
								eLoadEnd = (ELoadEnd)(1);
								goto end_IL_0024;
							case 13:
								<template>5__4 = ((GameObject)(gameObject)).GetComponentInChildren<Cutscene>((((byte)(1))) != 0);
								goto IL_0119;
							case 9:
								break;
							case 5:
								goto IL_0176;
							case 11:
								<leaseId>5__3 = <loader>5__2.LeaseId;
								load.Loader = <loader>5__2;
								load.LeaseId = <leaseId>5__3;
								((ALoader)(<loader>5__2)).AddLoadTask((string)(load.Path));
								eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_046a;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_046a;
							case 16:
								goto IL_029b;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 7:
								Log.Error((string)(ZString.Format((string)("[BattleCutscene] 拿不到加载器: {0}"), (string)(load.Path))));
								eLoadEnd = (ELoadEnd)(1);
								goto end_IL_0024;
							default:
								goto IL_032a;
							case 12:
								Log.Error((string)(ZString.Format((string)("[BattleCutscene] 找不到 prefab: {0}"), (string)(load.Path))));
								eLoadEnd = (ELoadEnd)(1);
								goto end_IL_0024;
							case 15:
								goto IL_037b;
							case 3:
								<template>5__4 = ((GameObject)(gameObject)).GetComponent<Cutscene>();
								if ((UnityEngine.Object)(<template>5__4) == (UnityEngine.Object)(null))
								{
									num2 = 13;
									continue;
								}
								goto IL_0119;
							case 6:
								objectInfo = AssetCache.GetCacheObject((string)(load.Path));
								if (objectInfo != null)
								{
									num2 = 8;
									continue;
								}
								obj = null;
								goto IL_0476;
							case 10:
								eLoadEnd = (ELoadEnd)(0);
								goto end_IL_0024;
							case 8:
								obj = objectInfo.obj as GameObject;
								goto IL_0476;
							case 2:
								goto end_IL_0030;
								IL_0119:
								num2 = 16;
								continue;
								IL_0476:
								obj2 = obj;
								num2 = 5;
								continue;
								IL_046a:
								num2 = 15;
								continue;
							}
							<loader>5__2 = ((LoaderComponent)(loaderComponent)).Get((string)(ZString.Concat((string)("BattleCutscene_"), (string)(load.Path))), (((byte)(1))) != 0, (((byte)(1))) != 0);
							num2 = ((<loader>5__2 != null) ? 11 : 14);
							continue;
							IL_037b:
							((ETTask)(eTTask)).GetResult();
							num2 = (BattleCutsceneStreaming.Alive((generation), (ALoader)(<loader>5__2), (<leaseId>5__3)) ? 6 : 10);
							continue;
							IL_029b:
							num2 = ((!(UnityEngine.Object)(<template>5__4) == (UnityEngine.Object)(null)) ? 2 : 17);
							continue;
							IL_0176:
							gameObject = (GameObject)obj2;
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 3 : 12);
							continue;
							IL_032a:
							loaderComponent = ET.Singleton<LoaderComponent>.Instance;
							num2 = ((loaderComponent != null) ? 9 : 7);
							continue;
							end_IL_0030:
							break;
						}
						pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
						try
						{
							num2 = 0;
							int num3 = default;
							while (true)
							{
								switch (num2)
								{
								default:
									BattleCutsceneManifestBuilder.CollectPrerequisites((Cutscene)(<template>5__4), (List<string>)(list));
									flag = list.Count > 0;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_04fb;
								case 1:
									if (num3 >= list.Count)
									{
										break;
									}
									num2 = 2;
									continue;
								case 2:
									{
										((ALoader)(<loader>5__2)).AddLoadTask((string)(list[num3]));
										num3 += 1;
										goto IL_04fb;
									}
									IL_04fb:
									num2 = 1;
									continue;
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
						if (flag)
						{
							num2 = 3;
							goto IL_059f;
						}
						goto IL_05c0;
						IL_059f:
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_05c9;
							case 2:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								eLoadEnd = (ELoadEnd)(0);
								goto end_IL_0024;
							case 1:
								break;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_05c9;
							case 0:
								goto end_IL_059f;
								IL_05c9:
								num2 = 1;
								continue;
							}
							((ETTask)(eTTask)).GetResult();
							if (!BattleCutsceneStreaming.Alive((generation), (ALoader)(<loader>5__2), (<leaseId>5__3)))
							{
								num2 = 4;
								continue;
							}
							goto IL_05c0;
							continue;
							end_IL_059f:
							break;
						}
						load.Manifest = BattleCutsceneManifestBuilder.Build((Cutscene)(<template>5__4));
						pooledObject2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
						try
						{
							num2 = 0;
							int num4 = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((ALoader)(<loader>5__2)).AddLoadTask((string)(list2[num4]));
									num4 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_071f;
								default:
									((CutsceneResourceManifest)(load.Manifest)).AppendInitialResources((List<string>)(list2));
									num4 = 0;
									goto IL_071f;
								case 2:
									{
										if (num4 < list2.Count)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									IL_071f:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_07c1;
									}
									break;
								case 0:
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_07c1:
								num2 = 0;
							}
						}
						num2 = 3;
						break;
						IL_05c0:
						num2 = 0;
						goto IL_059f;
					}
					while (true)
					{
						switch (num2)
						{
						case 9:
							Log.Warning((string)(ZString.Format((string)("[BattleCutscene] 首批资源没加载全，按原方式播: {0}"), (string)(load.Path))));
							goto IL_083a;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0acd;
						case 11:
							BattleCutsceneStreaming.PromoteOwnedPools((BattleCutsceneLoad)(load));
							load.Bindable = BattleCutsceneStreaming.InitialCached((CutsceneResourceManifest)(load.Manifest));
							if (!load.Bindable)
							{
								num2 = 9;
								continue;
							}
							goto IL_083a;
						case 4:
							BattleCutsceneStreaming.NoteOwnedPools((BattleCutsceneLoad)(load));
							eTTask = ((ETTask)(StoryCharacterPreloadUtil.PrewarmPoolsAsync((ALoader)(<loader>5__2), (IReadOnlyCollection<int>)(((CutsceneResourceManifest)(load.Manifest)).PooledCharacterIds), (PoolEvictPolicy)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0875;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0acd;
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!BattleCutsceneStreaming.Alive((generation), (ALoader)(<loader>5__2), (<leaseId>5__3))) ? 2 : 11);
							continue;
						case 6:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0875;
						case 8:
							eLoadEnd = (ELoadEnd)(0);
							break;
						case 12:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!BattleCutsceneStreaming.Alive((generation), (ALoader)(<loader>5__2), (<leaseId>5__3))) ? 8 : 4);
							continue;
						case 2:
							eLoadEnd = (ELoadEnd)(0);
							break;
						case 5:
							{
								eLoadEnd = (ELoadEnd)2;
								break;
							}
							IL_0875:
							num2 = 1;
							continue;
							IL_083a:
							num2 = 5;
							continue;
							IL_0acd:
							num2 = 12;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<loader>5__2 = null;
					<template>5__4 = null;
					((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<loader>5__2 = null;
				<template>5__4 = null;
				((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BattleCutsceneStreaming.ELoadEnd)(((byte)eLoadEnd)));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreparePlaybackAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string cutscenePath;

			public bool finishCutscene;

			public Scene scene;

			private BattleCutsceneLoad <load>5__2;

			private int <generation>5__3;

			private long <sinceMs>5__4;

			private long <limit>5__5;

			private IDisposable <hold>5__6;

			private long <waitStart>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					if (num == 0)
					{
						goto IL_0402;
					}
					int num2 = 7;
					int num14 = default;
					BattleCutsceneLoad battleCutsceneLoad3 = default;
					long num7 = default;
					long num8 = default;
					int num9 = default;
					BattleCutsceneLoad battleCutsceneLoad2 = default;
					long num6 = default;
					long num5 = default;
					while (true)
					{
						int num13;
						BattleCutsceneLoad battleCutsceneLoad4;
						long num10;
						long num11;
						int num12;
						switch (num2)
						{
						default:
							if (!string.IsNullOrEmpty(cutscenePath))
							{
								num2 = 8;
								continue;
							}
							goto IL_02bd;
						case 11:
						{
							int num15 = num14;
							<limit>5__5 = ExprUtility.Divide((num15 * Stopwatch.Frequency), (1000));
							<hold>5__6 = BattleAPI.HoldPresentation((Scene)(scene), (num15));
							<waitStart>5__7 = Stopwatch.GetTimestamp();
							break;
						}
						case 9:
							num13 = 1000;
							goto IL_03f3;
						case 6:
							BattleCutsceneStreaming.LogPlay((BattleCutsceneLoad)(battleCutsceneLoad3), (num7), (num8), (BattleCutsceneStreaming.EPlayResult)(((byte)num9)));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto end_IL_0030;
						case 5:
							<load>5__2.FirstPlayTimestamp = Stopwatch.GetTimestamp();
							goto IL_00e5;
						case 15:
							BattleCutsceneStreaming.CancelRelease((BattleCutsceneLoad)(<load>5__2));
							<generation>5__3 = BattleCutsceneLoads.Generation;
							BattleCutsceneLoads.PlayCount += 1;
							<load>5__2.PlayCount += ExprUtility.Xor((-2097817526), (-2097817525));
							if (<load>5__2.FirstPlayTimestamp == 0L)
							{
								num2 = 5;
								continue;
							}
							goto IL_00e5;
						case 8:
							if (BattleCutsceneLoads.Entries.TryGetValue(cutscenePath, out <load>5__2))
							{
								num2 = 15;
								continue;
							}
							goto IL_02bd;
						case 16:
							battleCutsceneLoad4 = battleCutsceneLoad2;
							num10 = num6;
							num11 = num5;
							num12 = ExprUtility.Add((2018297415), (-2018297411));
							goto IL_03df;
						case 1:
							flag = (byte)(1) != 0;
							goto end_IL_0030;
						case 10:
							if (!finishCutscene)
							{
								num2 = 9;
								continue;
							}
							num13 = 10000;
							goto IL_03f3;
						case 14:
							if ((int)<load>5__2.State != 2)
							{
								num2 = 4;
								continue;
							}
							goto IL_03af;
						case 0:
							battleCutsceneLoad4 = battleCutsceneLoad2;
							num10 = num6;
							num11 = num5;
							num12 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_03df;
						case 3:
							BattleCutsceneStreaming.Request((BattleCutsceneLoad)(<load>5__2), (EBattleCutsceneLoadSource)(((byte)3)));
							<sinceMs>5__4 = 0;
							goto IL_039b;
						case 13:
							num2 = ((<load>5__2.State == EBattleCutsceneLoadState.None) ? 3 : 2);
							continue;
						case 12:
						{
							BattleCutsceneLoads.PlayReady += ExprUtility.Xor((-2097817526), (-2097817525));
							BattleCutsceneLoad battleCutsceneLoad = <load>5__2;
							long num3 = <sinceMs>5__4;
							long num4 = 0;
							if ((int)<load>5__2.State != 2)
							{
								num5 = num4;
								num6 = num3;
								battleCutsceneLoad2 = battleCutsceneLoad;
								num2 = 16;
							}
							else
							{
								num5 = num4;
								num6 = num3;
								battleCutsceneLoad2 = battleCutsceneLoad;
								num2 = 0;
							}
							continue;
						}
						case 2:
							<sinceMs>5__4 = BattleCutsceneStreaming.ElapsedMilliseconds((<load>5__2.RequestTimestamp), (Stopwatch.GetTimestamp()));
							goto IL_039b;
						case 4:
							{
								if ((int)<load>5__2.State != 3)
								{
									num2 = 10;
									continue;
								}
								goto IL_03af;
							}
							IL_02bd:
							num2 = 1;
							continue;
							IL_00e5:
							num2 = 13;
							continue;
							IL_039b:
							num2 = 14;
							continue;
							IL_03af:
							num2 = 12;
							continue;
							IL_03f3:
							num14 = num13;
							num2 = 11;
							continue;
							IL_03df:
							num9 = num12;
							num8 = num11;
							num7 = num10;
							battleCutsceneLoad3 = battleCutsceneLoad4;
							num2 = 6;
							continue;
						}
						goto IL_0402;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0402:
					try
					{
						if (num != 0)
						{
							goto IL_05b8;
						}
						num2 = 4;
						goto IL_040e;
						IL_040e:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_0592;
							case 1:
								if ((int)<load>5__2.State == 3)
								{
									goto end_IL_040e;
								}
								num2 = 3;
								continue;
							case 2:
								if ((int)<load>5__2.State != 2)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_040e;
							case 8:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								if (<generation>5__3 == BattleCutsceneLoads.Generation)
								{
									num2 = 6;
									continue;
								}
								goto end_IL_040e;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0592;
							case 7:
								if (ET.Singleton<TimerComponent>.Instance != null)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_040e;
							case 6:
								if (ExprUtility.Subtract((Stopwatch.GetTimestamp()), (<waitStart>5__7)) < <limit>5__5)
								{
									num2 = 7;
									continue;
								}
								goto end_IL_040e;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0592:
								num2 = 0;
								continue;
							}
							goto IL_05b8;
							continue;
							end_IL_040e:
							break;
						}
						goto end_IL_0402;
						IL_05b8:
						num2 = 2;
						goto IL_040e;
						end_IL_0402:;
					}
					finally
					{
						num2 = 0;
						IDisposable disposable = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
							{
								IDisposable disposable2 = <hold>5__6;
								if (disposable2 == null)
								{
									disposable = disposable2;
									num2 = 1;
								}
								else
								{
									disposable = disposable2;
									num2 = 2;
								}
								continue;
							}
							case 2:
								disposable.Dispose();
								break;
							case 1:
								break;
							}
							break;
						}
					}
					num2 = 2;
					long num16 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							BattleCutsceneLoads.PlayFinishTimeout += 1;
							Log.Warning((string)(ZString.Format((string)("[BattleCutscene] 结算 cutscene 没加载完，改走原播放: {0}"), (string)(cutscenePath))));
							BattleCutsceneStreaming.LogPlay((BattleCutsceneLoad)(<load>5__2), (<sinceMs>5__4), (num16), (BattleCutsceneStreaming.EPlayResult)(((byte)3)));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 5:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 8:
							BattleCutsceneLoads.PlayWaited += 1;
							BattleCutsceneStreaming.LogPlay((BattleCutsceneLoad)(<load>5__2), (<sinceMs>5__4), (num16), (BattleCutsceneStreaming.EPlayResult)(((byte)(1))));
							flag = (byte)(1) != 0;
							break;
						default:
							num2 = ((<generation>5__3 != BattleCutsceneLoads.Generation) ? 5 : 7);
							continue;
						case 3:
							num2 = ((!finishCutscene) ? 0 : 1);
							continue;
						case 4:
							BattleCutsceneStreaming.LogPlay((BattleCutsceneLoad)(<load>5__2), (<sinceMs>5__4), (num16), (BattleCutsceneStreaming.EPlayResult)(((byte)(4))));
							flag = (byte)(1) != 0;
							break;
						case 6:
							num2 = (((int)<load>5__2.State != 3) ? 3 : 4);
							continue;
						case 7:
							num16 = BattleCutsceneStreaming.ElapsedMilliseconds((<waitStart>5__7), (Stopwatch.GetTimestamp()));
							<load>5__2.HoldMilliseconds += num16;
							num2 = (((int)<load>5__2.State == 2) ? 8 : 6);
							continue;
						case 0:
							BattleCutsceneLoads.PlaySkipped = ExprUtility.Add((BattleCutsceneLoads.PlaySkipped), (ExprUtility.Xor((-2097817526), (-2097817525))));
							Log.Warning((string)(ZString.Format((string)("[BattleCutscene] 没加载完，跳过: {0}"), (string)(cutscenePath))));
							BattleCutsceneStreaming.LogPlay((BattleCutsceneLoad)(<load>5__2), (<sinceMs>5__4), (num16), (BattleCutsceneStreaming.EPlayResult)(((byte)2)));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<load>5__2 = null;
					<hold>5__6 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<load>5__2 = null;
				<hold>5__6 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int PlayWaitMilliseconds = 1000;

		private const int FinishWaitMilliseconds = 10000;

		private const float ReleaseDelaySeconds = 3f;

		private const float PoolIdleSeconds = 10f;

		private const string LoaderNamePrefix = "BattleCutscene_";

		public static bool Enabled => BattleCutsceneLoads.Enabled;

		public static bool BeginBattle(Scene battleScene, bool incremental)
		{
			int num = ((!incremental) ? 2 : 1);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = num2;
					Log.Info((string)("[BattleCutscene] 预计没有领先，开战全量加载"));
					goto IL_007b;
				default:
					return BattleCutsceneStreaming.Enabled;
				case 2:
					BattleCutsceneStreaming.ClearBattle();
					num3 = ((BattleCutsceneLoads.Enabled = BattleTurnResComponentSystem.ExpectLead((Scene)(battleScene))) ? 1 : 0);
					if (num3 == 0)
					{
						num2 = num3;
						num = 3;
						break;
					}
					goto IL_007b;
				case 0:
					{
						return (byte)num2 != 0;
					}
					IL_007b:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		public static bool Adopt(HashSet<string> cutscenePaths)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleCutsceneStreaming.Enabled) ? 2 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					BattleCutsceneStreaming.AdoptSet((HashSet<string>)(cutscenePaths));
					return (byte)(1) != 0;
				}
			}
		}

		public static bool Adopt(List<string> cutscenePaths)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleCutsceneStreaming.Enabled) ? 0 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					BattleCutsceneStreaming.AdoptList((List<string>)(cutscenePaths));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static void EndBattle()
		{
			int num;
			if (BattleCutsceneLoads.Enabled)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				BattleCutsceneStreaming.ClearBattle();
				return;
			}
			if (BattleCutsceneLoads.Entries.Count > 0)
			{
				BattleCutsceneStreaming.LogSummary();
			}
			goto IL_004e;
		}

		public static bool ShouldStream(string cutscenePath)
		{
						goto __obf_state_280_default;
			__obf_state_280_2:
				return BattleCutsceneLoads.Entries.ContainsKey(cutscenePath);
			__obf_state_280_default:
				if (BattleCutsceneStreaming.Enabled && RenderManager.isInBattleScene)
				{
					goto __obf_state_280_3;
				}
				goto IL_005b;
			__obf_state_280_3:
				if (!string.IsNullOrEmpty(cutscenePath))
				{
					goto __obf_state_280_2;
				}
				goto IL_005b;
			__obf_state_280_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_005b:
				goto __obf_state_280_1;


		}

		public static void Tick(Scene scene)
		{
			if (!BattleCutsceneLoads.Enabled)
			{
				return;
			}
			BattleWorldSnapshot battleWorldSnapshot = default;
			Queue<string> waiting = default;
			Dictionary<string, BattleCutsceneLoad> entries = default;
			BattleCutsceneLoad value = default;
						goto __obf_state_281_default;
			__obf_state_281_12:
				if (BattleAPI.IsPresentationLeading((Scene)(scene)))
				{
					return;
				}
				goto IL_01cb;
			__obf_state_281_6:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle)
				{
					goto __obf_state_281_5;
				}
				return;
			__obf_state_281_3:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd)
				{
					return;
				}
				if (!BattleCutsceneLoads.Fallback)
				{
					goto __obf_state_281_6;
				}
				goto IL_00d6;
			__obf_state_281_default:
				BattleCutsceneStreaming.ReleaseDue();
				if (BattleCutsceneLoads.Waiting.Count == 0)
				{
					return;
				}
				goto __obf_state_281_9;
			__obf_state_281_5:
				if (BattleWorldView.TurnResEnabled((Scene)(scene)))
				{
					goto __obf_state_281_12;
				}
				goto IL_01cb;
			__obf_state_281_0:
				waiting = BattleCutsceneLoads.Waiting;
				entries = BattleCutsceneLoads.Entries;
				goto IL_0227;
			__obf_state_281_10:
				BattleCutsceneLoads.Fallback = (byte)(1) != 0;
				Log.Info((string)(ZString.Format((string)("[BattleCutscene] 没有领先，改为逐条加载，剩余 {0}"), (BattleCutsceneLoads.Waiting.Count))));
				goto IL_00d6;
			__obf_state_281_9:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((1305297707), (-1553834280))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_281_3;
					}
					return;
				}
			__obf_state_281_7:
				if (BattleCutsceneLoads.Loading <= 0)
				{
					goto __obf_state_281_0;
				}
				return;
			__obf_state_281_1:
				if (waiting.Count > 0)
				{
					goto __obf_state_281_11;
				}
				return;
			__obf_state_281_11:
				{
					string key = waiting.Dequeue();
					if (entries.TryGetValue(key, out value))
					{
						goto __obf_state_281_8;
					}
					goto IL_0227;
				}
			__obf_state_281_8:
				if (value.State == EBattleCutsceneLoadState.None)
				{
					goto __obf_state_281_4;
				}
				goto IL_0227;
			__obf_state_281_4:
				{
					BattleCutsceneStreaming.Request((BattleCutsceneLoad)(value), (EBattleCutsceneLoadSource)(((byte)2)));
					return;
				}
			IL_01cb:
				goto __obf_state_281_10;
			IL_0227:
				goto __obf_state_281_1;
			IL_00d6:
				goto __obf_state_281_7;


		}

		public static void Prefetch(Scene battleScene, string cutscenePath)
		{
			BattleCutsceneLoad value = default;
						goto __obf_state_282_default;
			__obf_state_282_2:
				if (!BattleCutsceneLoads.Entries.TryGetValue(cutscenePath, out value))
				{
					return;
				}
				goto __obf_state_282_0;
			__obf_state_282_default:
				if (BattleCutsceneStreaming.ShouldStream((string)(cutscenePath)))
				{
					goto __obf_state_282_2;
				}
				return;
			__obf_state_282_0:
				BattleCutsceneStreaming.CancelRelease((BattleCutsceneLoad)(value));
				BattleCutsceneStreaming.Request((BattleCutsceneLoad)(value), (EBattleCutsceneLoadSource)(((byte)(1))));
				return;


		}

		public static void NotePlaybackStart(string cutscenePath)
		{
			BattleCutsceneLoad value = default;
						goto __obf_state_283_default;
			__obf_state_283_default:
				if (string.IsNullOrEmpty(cutscenePath))
				{
					return;
				}
				goto __obf_state_283_2;
			__obf_state_283_2:
				if (BattleCutsceneLoads.Entries.TryGetValue(cutscenePath, out value))
				{
					goto __obf_state_283_1;
				}
				return;
			__obf_state_283_1:
				value.Playing += 1;
				BattleCutsceneStreaming.CancelRelease((BattleCutsceneLoad)(value));
				return;


		}

		public static void NotePlaybackEnd(string cutscenePath)
		{
			BattleCutsceneLoad value = default;
			List<BattleCutsceneLoad> releasing = default;
						goto __obf_state_284_default;
			__obf_state_284_0:
				value.Playing -= 1;
				if (value.Playing > ExprUtility.Multiply((-1691519837), (0)) || BattleCutsceneLoads.Fallback)
				{
					return;
				}
				goto __obf_state_284_2;
			__obf_state_284_default:
				if (string.IsNullOrEmpty(cutscenePath))
				{
					return;
				}
				goto __obf_state_284_4;
			__obf_state_284_6:
				releasing.Add(value);
				return;
			__obf_state_284_1:
				if (value.Playing > 0)
				{
					goto __obf_state_284_0;
				}
				return;
			__obf_state_284_4:
				if (!BattleCutsceneLoads.Entries.TryGetValue(cutscenePath, out value))
				{
					return;
				}
				goto __obf_state_284_1;
			__obf_state_284_5:
				value.ReleaseAt = ExprUtility.Add((Time.realtimeSinceStartup), (-875652431));
				releasing = BattleCutsceneLoads.Releasing;
				if (!releasing.Contains(value))
				{
					goto __obf_state_284_6;
				}
				return;
			__obf_state_284_2:
				if ((int)value.State != 2)
				{
					return;
				}
				goto __obf_state_284_5;


		}

		[AsyncStateMachine(typeof(<PreparePlaybackAsync>d__18))]
		public unsafe static ETTask<bool> PreparePlaybackAsync(Scene scene, string cutscenePath, bool finishCutscene)
		{
			<PreparePlaybackAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scene = scene;
			obj.cutscenePath = cutscenePath;
			obj.finishCutscene = finishCutscene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCutsceneStreaming.<PreparePlaybackAsync>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void BindIfNeeded(Cutscene cutscene, string cutscenePath)
		{
			BattleCutsceneLoad value = default;
						goto __obf_state_285_default;
			__obf_state_285_2:
				if (CutsceneResourceScope.IsBound((Cutscene)(cutscene)))
				{
					return;
				}
				goto __obf_state_285_3;
			__obf_state_285_0:
				if (value.Manifest == null)
				{
					return;
				}
				goto __obf_state_285_1;
			__obf_state_285_3:
				if (BattleCutsceneLoads.Entries.TryGetValue(cutscenePath, out value))
				{
					goto __obf_state_285_7;
				}
				return;
			__obf_state_285_7:
				if ((int)value.State != 2)
				{
					return;
				}
				goto __obf_state_285_6;
			__obf_state_285_6:
				if (value.Bindable)
				{
					goto __obf_state_285_0;
				}
				return;
			__obf_state_285_5:
				if (BattleCutsceneStreaming.ShouldStream((string)(cutscenePath)))
				{
					goto __obf_state_285_2;
				}
				return;
			__obf_state_285_default:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_285_5;
				}
				return;
			__obf_state_285_1:
				CutsceneResourceScope.Bind((GameObject)(((UnityEngine.Component)(cutscene)).gameObject), (CutsceneResourceManifest)(value.Manifest), (string)(cutscenePath));
				return;


		}

		private static void ClearBattle()
		{
			BattleCutsceneLoads.Generation += 1;
			BattleCutsceneLoads.Enabled = (byte)(0) != 0;
			BattleCutsceneLoads.Fallback = (byte)(0) != 0;
			BattleCutsceneLoads.Loading = 0;
			BattleCutsceneLoads.Entries.Clear();
			BattleCutsceneLoads.Waiting.Clear();
			BattleCutsceneLoads.RequestScan = 0;
			BattleCutsceneLoads.RequestFallback = 0;
			BattleCutsceneLoads.RequestPlay = ExprUtility.Multiply((-1691519837), (0));
			BattleCutsceneLoads.FailCount = 0;
			BattleCutsceneLoads.PlayCount = 0;
			BattleCutsceneLoads.PlayReady = 0;
			BattleCutsceneLoads.PlayWaited = 0;
			BattleCutsceneLoads.PlaySkipped = 0;
			BattleCutsceneLoads.PlayFinishTimeout = 0;
			BattleCutsceneLoads.ReleaseTotal = ExprUtility.Multiply((-1691519837), (0));
			BattleCutsceneLoads.Releasing.Clear();
		}

		private static void AdoptList(List<string> cutscenePaths)
		{
			if (cutscenePaths == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_286_default;
			__obf_state_286_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001d;
			__obf_state_286_1:
				BattleCutsceneStreaming.AdoptOne((string)(cutscenePaths[num2]));
				num2 += 1;
				goto IL_001d;
			__obf_state_286_2:
				{
					if (num2 < cutscenePaths.Count)
					{
						goto __obf_state_286_1;
					}
					return;
				}
			IL_001d:
				goto __obf_state_286_2;


		}

		private unsafe static void AdoptSet(HashSet<string> cutscenePaths)
		{
			if (cutscenePaths == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = cutscenePaths.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						BattleCutsceneStreaming.AdoptOne((string)(((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current));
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

		private static void AdoptOne(string path)
		{
						goto __obf_state_287_default;
			__obf_state_287_0:
				if (BattleCutsceneLoads.Entries.ContainsKey(path))
				{
					return;
				}
				goto __obf_state_287_2;
			__obf_state_287_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_287_0;
				}
				return;
			__obf_state_287_2:
				{
					BattleCutsceneLoad battleCutsceneLoad = new BattleCutsceneLoad();
					battleCutsceneLoad.Path = path;
					BattleCutsceneLoads.Entries.Add(path, battleCutsceneLoad);
					BattleCutsceneLoads.Waiting.Enqueue(path);
					return;
				}


		}

		private static void Request(BattleCutsceneLoad load, EBattleCutsceneLoadSource source)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					BattleCutsceneLoads.RequestFallback += 1;
					goto IL_002e;
				case 3:
					BattleCutsceneLoads.RequestPlay += 1;
					goto IL_002e;
				default:
					if (load.State == EBattleCutsceneLoadState.None)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					BattleCutsceneLoads.RequestScan = ExprUtility.Add((BattleCutsceneLoads.RequestScan), (1));
					goto IL_002e;
				case 2:
					load.State = (EBattleCutsceneLoadState)ExprUtility.Xor((-2097817526), (-2097817525));
					load.Source = source;
					load.RequestTimestamp = Stopwatch.GetTimestamp();
					switch ((int)source - (1))
					{
					case 0:
						num = 1;
						goto end_IL_0007;
					case 2:
						num = 3;
						goto end_IL_0007;
					case 1:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_002e;
				case 5:
					{
						BattleCutsceneLoads.Loading = ExprUtility.Add((BattleCutsceneLoads.Loading), (1));
						((ETTask)(BattleCutsceneStreaming.LoadAsync((BattleCutsceneLoad)(load), (BattleCutsceneLoads.Generation)))).Coroutine();
						return;
					}
					IL_002e:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__25))]
		private unsafe static ETTask LoadAsync(BattleCutsceneLoad load, int generation)
		{
			<LoadAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.load = load;
			obj.generation = generation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCutsceneStreaming.<LoadAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadResources>d__26))]
		private unsafe static ETTask<ELoadEnd> LoadResources(BattleCutsceneLoad load, int generation)
		{
			<LoadResources>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>.Create();
			obj.load = load;
			obj.generation = generation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCutsceneStreaming.<LoadResources>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<BattleCutsceneStreaming.ELoadEnd>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool Alive(int generation, ALoader loader, long leaseId)
		{
			int num = 4;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(loader), (leaseId));
				case 3:
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					num = ((loaderComponent != null) ? 2 : 0);
					break;
				default:
					num = ((generation != BattleCutsceneLoads.Generation) ? 1 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private unsafe static bool InitialCached(CutsceneResourceManifest manifest)
		{
			switch ((manifest == null) ? 0 : 1)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				HashSet<string>.Enumerator enumerator = ((CutsceneResourceManifest)(manifest)).BaselineResources.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0089:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_005b;
							case 1:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							if (AssetCache.GetCacheObject((string)(((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current)) == null)
							{
								num = 1;
								continue;
							}
							goto IL_0089;
							continue;
							end_IL_005b:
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
				num = 0;
				CutsceneResourceSegment cutsceneResourceSegment = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(1) != 0;
					default:
						num = ((!((CutsceneResourceManifest)(manifest)).TryGetSegment((ExprUtility.Multiply((-1691519837), (0))), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment)))) ? 2 : 1);
						break;
					case 1:
						enumerator = ((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01d1:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_0173;
										}
										num = 0;
										continue;
									case 1:
										return (byte)(0) != 0;
									}
									if (AssetCache.GetCacheObject((string)(((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current)) == null)
									{
										num = 1;
										continue;
									}
									goto IL_01d1;
									continue;
									end_IL_0173:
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
							_ => (byte)(1) != 0, 
						};
					}
				}
			}
			}
		}

		private static void Spawn(BattleCutsceneLoad load)
		{
			Cutscene cutscene = default;
						goto __obf_state_288_default;
			__obf_state_288_1:
				cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).InstantiateAndCacheCutscene((string)(load.Path));
				goto IL_00e2;
			__obf_state_288_default:
				cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(load.Path));
				if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_288_1;
				}
				goto IL_00e2;
			__obf_state_288_0:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_288_4;
				}
				return;
			__obf_state_288_2:
				CutsceneResourceScope.PrefetchSegment((Cutscene)(cutscene), (ExprUtility.Xor((-2097817526), (-2097817525))));
				return;
			__obf_state_288_4:
				{
					BattleCutsceneStreaming.BindIfNeeded((Cutscene)(cutscene), (string)(load.Path));
					if (CutsceneResourceScope.IsBound((Cutscene)(cutscene)))
					{
						goto __obf_state_288_2;
					}
					return;
				}
			IL_00e2:
				goto __obf_state_288_0;


		}

		private static void CancelRelease(BattleCutsceneLoad load)
		{
			load.ReleaseAt = 943836882;
			BattleCutsceneLoads.Releasing.Remove(load);
		}

		private static void ReleaseDue()
		{
			if (BattleCutsceneLoads.Fallback)
			{
				return;
			}
			int num = 3;
			BattleCutsceneLoad battleCutsceneLoad = default;
			List<BattleCutsceneLoad> releasing = default;
			int num2 = default;
			float num3 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					battleCutsceneLoad = releasing[num2];
					if (!(battleCutsceneLoad.ReleaseAt < 1913848805))
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 4:
					releasing.RemoveAt(num2);
					BattleCutsceneStreaming.ReleaseLoaded((BattleCutsceneLoad)(battleCutsceneLoad));
					goto IL_0042;
				case 2:
					num3 = Time.realtimeSinceStartup;
					num2 = ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_015e;
				case 8:
					battleCutsceneLoad.ReleaseAt = num3 + -875652431;
					goto IL_0042;
				case 0:
					if (!(num3 < battleCutsceneLoad.ReleaseAt))
					{
						num = 5;
						continue;
					}
					goto IL_0042;
				case 6:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015e;
				case 5:
					num = ((!BattleCutsceneStreaming.IsCutscenePlaying((BattleCutsceneLoad)(battleCutsceneLoad))) ? 4 : 8);
					continue;
				case 7:
					{
						if (num2 >= 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0042:
					num = 6;
					continue;
					IL_015e:
					num = 7;
					continue;
				}
				releasing = BattleCutsceneLoads.Releasing;
				count = releasing.Count;
				if (count == 0)
				{
					return;
				}
				num = 2;
			}
		}

		private static bool IsCutscenePlaying(BattleCutsceneLoad load)
		{
			int num = 1;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Cutscene)(cutscene)).isActive;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(load.Path));
				num = ((!(UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null)) ? 0 : 2);
			}
		}

		private static void ReleaseLoaded(BattleCutsceneLoad load)
		{
			int num = 5;
			Cutscene cutscene = default;
			List<string> ownedPools = default;
			int num2 = default;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					CutsceneResourceScope.Unbind((Cutscene)(cutscene));
					BattleCutsceneStreaming.ReturnCutsceneActors((Cutscene)(cutscene));
					goto IL_0058;
				case 3:
					load.State = (EBattleCutsceneLoadState)(0);
					ownedPools = load.OwnedPools;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018a;
				case 8:
					num = ((num2 >= ownedPools.Count) ? 9 : 11);
					break;
				default:
					cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(load.Path));
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0058;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_018a;
				case 7:
					((LoaderComponent)(loaderComponent)).Release((ALoader)(load.Loader), (load.LeaseId));
					goto IL_0217;
				case 1:
					if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(load.Loader), (load.LeaseId)))
					{
						num = 7;
						break;
					}
					goto IL_0217;
				case 0:
					GameObjectPoolHelper.SetPoolEvict((string)(ownedPools[num2]), (PoolEvictPolicy)(ExprUtility.Xor((-2097817526), (-2097817525))), (-649406715));
					goto IL_01a2;
				case 6:
					((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).Release((string)(load.Path));
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					if (loaderComponent != null)
					{
						num = 10;
						break;
					}
					goto IL_0217;
				case 11:
					if (!BattleCutsceneStreaming.OwnedByOther((BattleCutsceneLoad)(load), (string)(ownedPools[num2]), (((byte)(1))) != 0))
					{
						num = 0;
						break;
					}
					goto IL_01a2;
				case 10:
					if (load.Loader != null)
					{
						num = 1;
						break;
					}
					goto IL_0217;
				case 9:
					{
						load.Bindable = (byte)(0) != 0;
						load.Manifest = null;
						load.Loader = null;
						load.LeaseId = ExprUtility.Multiply((-1691519837), (0));
						load.ReleaseAt = 943836882;
						load.RequestTimestamp = ExprUtility.Multiply((-1691519837), (0));
						load.DoneTimestamp = 0;
						load.ReleaseCount += 1;
						BattleCutsceneLoads.ReleaseTotal += 1;
						Log.Info((string)(ZString.Format((string)("[BattleCutscene] 放掉 {0} 第 {1} 次"), (string)(load.Path), (load.ReleaseCount))));
						return;
					}
					IL_0058:
					num = 6;
					break;
					IL_01a2:
					num = 2;
					break;
					IL_0217:
					num = 3;
					break;
					IL_018a:
					num = 8;
					break;
				}
			}
		}

		private static void ReturnCutsceneActors(Cutscene cutscene)
		{
			BattleCutsceneStreaming.ReturnCutsceneActors((Cutscene)(cutscene), (0));
		}

		private static void ReturnCutsceneActors(Cutscene cutscene, int depth)
		{
			int num = 8;
			List<Slate.IDirectable> list = default;
			int num3 = default;
			List<CutsceneGroup> groups = default;
			int num2 = default;
			Slate.IDirectable directable = default;
			SubCutscene subCutscene = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					list = ((Cutscene)(cutscene)).directables;
					if (list == null)
					{
						return;
					}
					num = 1;
					continue;
				case 10:
					num3 = 0;
					goto IL_015d;
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015d;
				case 2:
					groups = cutscene.groups;
					if (groups != null)
					{
						num = 10;
						continue;
					}
					goto IL_0139;
				case 1:
					num2 = 0;
					goto IL_01e3;
				case 4:
					if (num3 < groups.Count)
					{
						num = 6;
						continue;
					}
					goto IL_0139;
				case 13:
					((Slate.IDirectable)(directable)).RootDestroyed();
					goto IL_01ef;
				case 6:
					directable = groups[num3];
					if (directable != null)
					{
						num = 13;
						continue;
					}
					goto IL_01ef;
				default:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					return;
				case 12:
					subCutscene = list[num2] as SubCutscene;
					if ((object)subCutscene != null)
					{
						num = 5;
						continue;
					}
					break;
				case 7:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 12;
					continue;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01e3;
				case 5:
					BattleCutsceneStreaming.ReturnCutsceneActors((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst), (depth + ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 9:
					{
						if (depth <= 8)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0139:
					num = 11;
					continue;
					IL_01ef:
					num = 3;
					continue;
					IL_015d:
					num = 4;
					continue;
					IL_01e3:
					num = 7;
					continue;
				}
				num = 0;
			}
		}

		private unsafe static void NoteOwnedPools(BattleCutsceneLoad load)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = ((CutsceneResourceManifest)(load.Manifest)).PooledCharacterIds;
				List<string> ownedPools = load.OwnedPools;
				HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								if (!BattleCutsceneStreaming.OwnedByOther((BattleCutsceneLoad)(load), (string)(text), (((byte)(0))) != 0))
								{
									break;
								}
								goto IL_0097;
							case 1:
								ownedPools.Add(text);
								break;
							case 0:
								if (!ownedPools.Contains(text))
								{
									num = 5;
									continue;
								}
								break;
							default:
								text = DialogueUtil.GetCharacterPrefabPath((((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current));
								if (!string.IsNullOrEmpty(text))
								{
									num = 0;
									continue;
								}
								break;
							case 5:
								{
									if (GameObjectPoolHelper.HasPool((string)(text)))
									{
										num = 2;
										continue;
									}
									goto IL_0097;
								}
								IL_0097:
								num = 1;
								continue;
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

		private static bool OwnedByOther(BattleCutsceneLoad load, string path, bool liveOnly)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, BattleCutsceneLoad>.ValueCollection.Enumerator enumerator = BattleCutsceneLoads.Entries.Values.GetEnumerator();
				try
				{
					BattleCutsceneLoad current = default;
					while (true)
					{
						IL_0094:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (current.OwnedPools.Contains(path))
								{
									num = 2;
									continue;
								}
								break;
							case 5:
								if ((int)current.State != 2)
								{
									break;
								}
								goto IL_006d;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0035;
							default:
								current = enumerator.Current;
								if (current == load)
								{
									break;
								}
								if (liveOnly)
								{
									num = 1;
									continue;
								}
								goto IL_006d;
							case 1:
								if ((int)current.State != (1))
								{
									num = 5;
									continue;
								}
								goto IL_006d;
							case 2:
								{
									return (byte)(1) != 0;
								}
								IL_006d:
								num = 0;
								continue;
							}
							goto IL_0094;
							continue;
							end_IL_0035:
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		private static void PromoteOwnedPools(BattleCutsceneLoad load)
		{
			List<string> ownedPools = default;
			int num2 = default;
						goto __obf_state_289_default;
			__obf_state_289_default:
				ownedPools = load.OwnedPools;
				num2 = 0;
				goto IL_0095;
			__obf_state_289_0:
				if (GameObjectPoolHelper.HasPool((string)(ownedPools[num2])))
				{
					goto __obf_state_289_3;
				}
				goto IL_0022;
			__obf_state_289_3:
				GameObjectPoolHelper.SetPoolEvict((string)(ownedPools[num2]), (PoolEvictPolicy)(0), (1625819369));
				goto IL_0022;
			__obf_state_289_1:
				if (num2 < ownedPools.Count)
				{
					goto __obf_state_289_0;
				}
				return;
			__obf_state_289_4:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_289_1;
			IL_0022:
				goto __obf_state_289_4;


		}

		private static void LogPlay(BattleCutsceneLoad load, long sinceMs, long holdMs, EPlayResult result)
		{
			Log.Info((string)(ZString.Format((string)("[BattleCutscene] 开播 {0} 结果 {1} 来源 {2} 距发起 {3}毫秒 加载 {4}毫秒 停住 {5}毫秒"), (string)(load.Path), (string)(BattleCutsceneStreaming.PlayResultText((BattleCutsceneStreaming.EPlayResult)(((byte)result)))), (string)(BattleCutsceneStreaming.SourceText((EBattleCutsceneLoadSource)(((byte)load.Source)))), (sinceMs), (BattleCutsceneStreaming.LoadMilliseconds((BattleCutsceneLoad)(load))), (holdMs))));
		}

		private static void LogSummary()
		{
			int num = 1;
			object obj4 = default;
			int num13 = default;
			int num15 = default;
			int num17 = default;
			int num19 = default;
			int num21 = default;
			int num23 = default;
			int num25 = default;
			int num27 = default;
			int num29 = default;
			int num31 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			int num10 = default;
			int num11 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				int num12;
				int num14;
				int num16;
				int num18;
				int num20;
				int num22;
				int num24;
				int num26;
				int num28;
				int num30;
				string text;
				switch (num)
				{
				case 2:
					obj3 = obj4;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					text = "否";
					goto IL_00e1;
				case 0:
					obj3 = obj4;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					text = "是";
					goto IL_00e1;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (num3), (num4), (num5), (num6), (num7), (num8), (num9), (num10), (num11), (string)(obj2), (BattleCutsceneLoads.ReleaseTotal))));
						return;
					}
					IL_00e1:
					obj2 = text;
					num11 = num30;
					num10 = num28;
					num9 = num26;
					num8 = num24;
					num7 = num22;
					num6 = num20;
					num5 = num18;
					num4 = num16;
					num3 = num14;
					num2 = num12;
					obj = obj3;
					num = 3;
					continue;
				}
				int count = BattleCutsceneLoads.Entries.Count;
				int requestScan = BattleCutsceneLoads.RequestScan;
				int requestFallback = BattleCutsceneLoads.RequestFallback;
				int requestPlay = BattleCutsceneLoads.RequestPlay;
				int failCount = BattleCutsceneLoads.FailCount;
				int playCount = BattleCutsceneLoads.PlayCount;
				int playReady = BattleCutsceneLoads.PlayReady;
				int playWaited = BattleCutsceneLoads.PlayWaited;
				int playSkipped = BattleCutsceneLoads.PlaySkipped;
				int playFinishTimeout = BattleCutsceneLoads.PlayFinishTimeout;
				if (!BattleCutsceneLoads.Fallback)
				{
					num31 = playFinishTimeout;
					num29 = playSkipped;
					num27 = playWaited;
					num25 = playReady;
					num23 = playCount;
					num21 = failCount;
					num19 = requestPlay;
					num17 = requestFallback;
					num15 = requestScan;
					num13 = count;
					obj4 = "[BattleCutscene] 本场 条数 {0} 扫描 {1} 兜底 {2} 开播发起 {3} 失败 {4} 开播 {5} 已就绪 {6} 等到就绪 {7} 跳过 {8} 结算超时 {9} 进过兜底 {10} 放掉 {11}";
					num = 2;
				}
				else
				{
					num31 = playFinishTimeout;
					num29 = playSkipped;
					num27 = playWaited;
					num25 = playReady;
					num23 = playCount;
					num21 = failCount;
					num19 = requestPlay;
					num17 = requestFallback;
					num15 = requestScan;
					num13 = count;
					obj4 = "[BattleCutscene] 本场 条数 {0} 扫描 {1} 兜底 {2} 开播发起 {3} 失败 {4} 开播 {5} 已就绪 {6} 等到就绪 {7} 跳过 {8} 结算超时 {9} 进过兜底 {10} 放掉 {11}";
					num = 0;
				}
			}
		}

		private static string PlayResultText(EPlayResult result)
		{
			return result switch
			{
				EPlayResult.Ready => "就绪", 
				EPlayResult.Waited => "等到就绪", 
				EPlayResult.Skipped => "跳过", 
				EPlayResult.FinishTimeout => "结算超时", 
				EPlayResult.Failed => "加载失败", 
				_ => "未知", 
			};
		}

		private static string SourceText(EBattleCutsceneLoadSource source)
		{
			return 0 switch
			{
				_ => ((int)source - (1)) switch
				{
					0 => "扫描", 
					2 => "开播", 
					1 => "兜底", 
					_ => "无", 
				}, 
			};
		}

		private static long LoadMilliseconds(BattleCutsceneLoad load)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return -1;
				case 2:
					return BattleCutsceneStreaming.ElapsedMilliseconds((load.RequestTimestamp), (load.DoneTimestamp));
				}
				num = ((load.DoneTimestamp == 0L) ? 1 : 2);
			}
		}

		private static long ElapsedMilliseconds(long start, long end)
		{
			long frequency = default;
						goto __obf_state_290_default;
			__obf_state_290_1:
				if (end <= start)
				{
					goto IL_0069;
				}
				goto __obf_state_290_0;
			__obf_state_290_2:
				return 0;
			__obf_state_290_default:
				frequency = Stopwatch.Frequency;
				if (frequency > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_290_1;
				}
				goto IL_0069;
			__obf_state_290_0:
				{
					return (end - start) * (1000) / frequency;
				}
			IL_0069:
				goto __obf_state_290_2;


		}
	}
}

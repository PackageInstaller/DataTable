namespace VGame.Function
{
	public abstract class CultivationStoryPlayerBase : ICultivationStoryPlayer
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public CultivationStoryPlayerBase <>4__this;

			public ICultivationLogicStoryData logicData;

			public CultivationUnitStoryData unitData;

			public CultivationCacheComponent cacheComp;

			public Scene clientScene;

			public bool logicFinished;

			public ETTask<bool> requestTask;

			internal void <PlayUnitStory>b__3()
			{
				((CultivationStoryPlayerBase)(<>4__this)).OnUnitStoryLoadFinish((ICultivationLogicStoryData)(logicData), (CultivationUnitStoryData)(unitData));
				((CultivationStoryPlayerBase)(<>4__this)).TriggerStoryStagePrepared();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPlayLogicStoryEnd>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a2;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a2:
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
		private struct <OnPlayLogicStoryStart>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d9;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d9:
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
		private struct <OnPlayUnitStoryEnd>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0073;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0073:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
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
		private struct <OnPlayUnitStoryStart>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b5;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b5:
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
		private struct <Play>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public CultivationStoryPlayerBase <>4__this;

			public ICultivationLogicStoryData logicData;

			public ECultivationStorySourceType sourceType;

			public EStoryDisposeMode disposeMode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					int num2 = ((num == 0) ? 8 : 5);
					ETTask<ECultivationStoryEndType> eTTask = default;
					ECultivationStoryEndType eCultivationStoryEndType2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							cultivationStoryPlayerBase.Counter += 1;
							eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStory((ICultivationLogicStoryData)(logicData), (ECultivationStorySourceType)((int)sourceType), (EStoryDisposeMode)((int)disposeMode)))).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_012b;
						case 2:
							((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).HandleServerInterrupt();
							goto IL_0150;
						case 9:
							eCultivationStoryEndType2 = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
							num2 = ((eCultivationStoryEndType2 != (ECultivationStoryEndType)3) ? 0 : 1);
							continue;
						case 1:
							if (!cultivationStoryPlayerBase.IsPlayingStoryList)
							{
								num2 = 2;
								continue;
							}
							goto IL_0150;
						case 3:
							((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).TriggerStoryStageFinished();
							goto IL_00e3;
						case 0:
							if (!cultivationStoryPlayerBase.IsPlayingStoryList)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e3;
						case 4:
							eCultivationStoryEndType = eCultivationStoryEndType2;
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ECultivationStoryEndType>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 7:
							{
								eCultivationStoryEndType = eCultivationStoryEndType2;
								break;
							}
							IL_00e3:
							num2 = 7;
							continue;
							IL_0150:
							num2 = 4;
							continue;
							IL_012b:
							num2 = 9;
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
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ECultivationStoryEndType)((int)eCultivationStoryEndType));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public CultivationStoryPlayerBase <>4__this;

			public List<ICultivationLogicStoryData> logicList;

			public ECultivationStorySourceType sourceType;

			public EStoryDisposeMode disposeMode;

			private bool <playedAny>5__2;

			private List<ICultivationLogicStoryData>.Enumerator <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				ECultivationStoryEndType eCultivationStoryEndType2;
				try
				{
					ECultivationStoryEndType eCultivationStoryEndType = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						cultivationStoryPlayerBase.CancelToken = new ETCancellationToken();
						cultivationStoryPlayerBase.IsPlayingStoryList = (byte)(1) != 0;
						eCultivationStoryEndType = (ECultivationStoryEndType)(1);
						<playedAny>5__2 = (byte)(0) != 0;
						<>7__wrap2 = logicList.GetEnumerator();
					}
					int num2;
					try
					{
						if (num != 0)
						{
							goto IL_0144;
						}
						num2 = 4;
						goto IL_00a5;
						IL_00a5:
						ETTask<ECultivationStoryEndType> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).HandleServerInterrupt();
								eCultivationStoryEndType2 = eCultivationStoryEndType;
								goto end_IL_002b;
							case 8:
								eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
								num2 = ((eCultivationStoryEndType != (ECultivationStoryEndType)3) ? 2 : 6);
								continue;
							case 0:
								if (((ETCancellationToken)(cultivationStoryPlayerBase.CancelToken)).IsCancel())
								{
									num2 = 5;
									continue;
								}
								break;
							case 5:
								eCultivationStoryEndType = (ECultivationStoryEndType)2;
								goto end_IL_00a5;
							case 4:
								eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e8;
							default:
							{
								ICultivationLogicStoryData current = <>7__wrap2.Current;
								<playedAny>5__2 = (byte)(1) != 0;
								eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Play((ICultivationLogicStoryData)(current), (ECultivationStorySourceType)((int)sourceType), (EStoryDisposeMode)((int)disposeMode)))).GetAwaiter();
								if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_01e8;
							}
							case 3:
								if (<>7__wrap2.MoveNext())
								{
									num2 = 1;
									continue;
								}
								goto end_IL_00a5;
							case 2:
								if (cultivationStoryPlayerBase.CancelToken != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 7:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ECultivationStoryEndType>*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_01e8:
								num2 = 8;
								continue;
							}
							goto IL_0144;
							continue;
							end_IL_00a5:
							break;
						}
						goto end_IL_009c;
						IL_0144:
						num2 = 3;
						goto IL_00a5;
						end_IL_009c:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_02a1;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02a1:
							num2 = 1;
						}
					}
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							<>7__wrap2 = default;
							cultivationStoryPlayerBase.CancelToken = null;
							if (!<playedAny>5__2)
							{
								num2 = 2;
								continue;
							}
							goto IL_0303;
						case 2:
							((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).TriggerStoryStagePrepared();
							goto IL_0303;
						case 1:
							{
								((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).TriggerStoryStageFinished();
								eCultivationStoryEndType2 = eCultivationStoryEndType;
								break;
							}
							IL_0303:
							num2 = 1;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ECultivationStoryEndType)((int)eCultivationStoryEndType2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayLogicStory>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public ICultivationLogicStoryData logicData;

			public CultivationStoryPlayerBase <>4__this;

			public ECultivationStorySourceType sourceType;

			public EStoryDisposeMode disposeMode;

			private List<CultivationUnitStoryData> <unitStories>5__2;

			private bool <hasPlayableStories>5__3;

			private object <>u__1;

			private List<CultivationUnitStoryData>.Enumerator <>7__wrap3;

			private ECultivationStoryEndType <endType>5__5;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					ETTask eTTask2 = default;
					int num2;
					ref <PlayLogicStory>d__19 reference3 = default;
					ETTask<bool> eTTask = default;
					ref <PlayLogicStory>d__19 reference = default;
					int num3 = default;
					switch (num)
					{
					case 2:
						num2 = 7;
						goto IL_0037;
					default:
						num2 = 0;
						goto IL_0037;
					case 0:
						num2 = 11;
						goto IL_0037;
					case 1:
						num2 = 12;
						goto IL_0037;
					case 4:
						num2 = 14;
						goto IL_0037;
					case 3:
						num2 = 21;
						goto IL_0037;
					case 5:
					case 6:
						try
						{
							num2 = 4;
							ETTask<ECultivationStoryEndType> eTTask3 = default;
							ICultivationLogicStoryData cultivationLogicStoryData = default;
							CultivationUnitStoryData current = default;
							CultivationUnitStoryData cultivationUnitStoryData = default;
							while (true)
							{
								switch (num2)
								{
								case 13:
									eTTask3 = (ETTask<ECultivationStoryEndType>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_09c8;
								case 11:
									((ETTask)(eTTask2)).GetResult();
									eCultivationStoryEndType = <endType>5__5;
									goto end_IL_002b;
								case 16:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0955;
								case 8:
									Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情 {0} 播放结束，播放结果：被服务端打断，中止剧情播放流程"), (ICultivationLogicStoryData)(logicData));
									eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryEnd((((byte)(0))) != 0, (ICultivationLogicStoryData)(logicData), (((byte)(1))) != 0, (ECultivationStorySourceType)((int)sourceType), (string)("被服务端打断")))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_0955;
								case 1:
									if (((ICultivationLogicStoryData)(cultivationLogicStoryData)).TryGetUnitStoryByID((current.StoryID), out *(CultivationUnitStoryData*)((UIntPtr)(&cultivationUnitStoryData))))
									{
										num2 = 14;
										continue;
									}
									goto IL_0a0e;
								case 10:
								{
									ECultivationStoryEndType eCultivationStoryEndType2 = ((ETTask<ECultivationStoryEndType>)(eTTask3)).GetResult();
									<endType>5__5 = eCultivationStoryEndType2;
									if (<endType>5__5 == (ECultivationStoryEndType)3)
									{
										num2 = 8;
										continue;
									}
									goto IL_0831;
								}
								case 9:
									Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情组 {0} 已完成或已不存在，停止播放后续剧情单元，下一个剧情单元 {1}"), (((ICultivationLogicStoryData)(logicData)).LogicID), (current.StoryID));
									goto end_IL_079b;
								case 15:
									if (!((ICultivationLogicStoryData)(cultivationLogicStoryData)).Completed)
									{
										num2 = 1;
										continue;
									}
									break;
								case 3:
									if (num != 6)
									{
										goto IL_0831;
									}
									num2 = 16;
									continue;
								case 5:
									num = (<>1__state = 6);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 12:
									if (!<>7__wrap3.MoveNext())
									{
										goto end_IL_079b;
									}
									num2 = 6;
									continue;
								default:
									num2 = ((num != 5) ? 3 : 13);
									continue;
								case 7:
									num = (<>1__state = 5);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ECultivationStoryEndType>*)((UIntPtr)(&eTTask3)), ref this);
									return;
								case 6:
									current = <>7__wrap3.Current;
									cultivationLogicStoryData = ((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).GetLogicStoryByInstanceID((((ICultivationLogicStoryData)(logicData)).InstanceID));
									if (cultivationLogicStoryData != null)
									{
										num2 = 15;
										continue;
									}
									break;
								case 2:
									Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情单元 {0} 已完成，跳过播放，所属剧情组 {1}"), (current.StoryID), (((ICultivationLogicStoryData)(logicData)).LogicID));
									goto IL_0831;
								case 0:
									eTTask3 = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayUnitStory((ICultivationLogicStoryData)(logicData), (CultivationUnitStoryData)(current), (EStoryDisposeMode)((int)disposeMode)))).GetAwaiter();
									if (!((ETTask<ECultivationStoryEndType>)(eTTask3)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_09c8;
								case 14:
									{
										if (cultivationUnitStoryData.Completed)
										{
											num2 = 2;
											continue;
										}
										goto IL_0a0e;
									}
									IL_0831:
									num2 = 12;
									continue;
									IL_0a0e:
									num2 = 0;
									continue;
									IL_09c8:
									num2 = 10;
									continue;
									IL_0955:
									num2 = 11;
									continue;
								}
								num2 = 9;
								continue;
								end_IL_079b:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0b63;
									}
									break;
								case 0:
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0b63:
								num2 = 0;
							}
						}
						num2 = 0;
						break;
					case 7:
						{
							num2 = 1;
							break;
						}
						IL_0037:
						while (true)
						{
							ref <PlayLogicStory>d__19 reference2;
							ref <PlayLogicStory>d__19 reference4;
							int num4;
							switch (num2)
							{
							case 19:
								<unitStories>5__2 = ((ICultivationLogicStoryData)(logicData)).GetPlayableUnitStories();
								reference2 = ref this;
								if (!((ICultivationLogicStoryData)(logicData)).Completed)
								{
									reference3 = ref reference2;
									num2 = 17;
									continue;
								}
								goto IL_0775;
							case 10:
								num = (<>1__state = 2);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 27:
								((ETTask)(eTTask2)).GetResult();
								eCultivationStoryEndType = (ECultivationStoryEndType)ExprUtility.Multiply((-1691519837), (0));
								goto end_IL_0037;
							case 2:
								((ETTask)(eTTask2)).GetResult();
								num2 = (<hasPlayableStories>5__3 ? 28 : 20);
								continue;
							case 17:
								reference2 = ref reference3;
								if (<unitStories>5__2 != null)
								{
									reference3 = ref reference2;
									num2 = 25;
									continue;
								}
								goto IL_0775;
							case 16:
								if (((ICultivationLogicStoryData)(logicData)).LogicID == 0)
								{
									goto IL_00b7;
								}
								num2 = 3;
								continue;
							case 11:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03d6;
							case 18:
								((ETTask)(eTTask2)).GetResult();
								eCultivationStoryEndType = (ECultivationStoryEndType)(0);
								goto end_IL_0037;
							case 26:
								num = (<>1__state = 3);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 23:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								reference4 = ref reference3;
								num4 = 0;
								goto IL_0783;
							case 8:
								eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryEnd((((byte)(0))) != 0, (ICultivationLogicStoryData)(null), (((byte)(0))) != 0, (ECultivationStorySourceType)((int)sourceType), (string)("剧情配置错误")))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 22;
									continue;
								}
								goto IL_03d6;
							case 1:
								num = (<>1__state = 4);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 25:
								reference4 = ref reference3;
								num4 = (((uint)<unitStories>5__2.Count > (uint)(0)) ? 1 : 0);
								goto IL_0783;
							case 24:
								((ETTask)(eTTask2)).GetResult();
								eCultivationStoryEndType = (ECultivationStoryEndType)(1);
								goto end_IL_0037;
							case 22:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 4:
								logicData = ((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).GetLogicStoryByInstanceID((((ICultivationLogicStoryData)(logicData)).InstanceID));
								goto IL_032b;
							case 28:
								<>7__wrap3 = <unitStories>5__2.GetEnumerator();
								break;
							case 9:
								eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryEnd((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ICultivationLogicStoryData)(logicData), (((byte)(0))) != 0, (ECultivationStorySourceType)((int)sourceType), (string)(ZString.Format((string)("剧情组 {0} 展开失败"), (((ICultivationLogicStoryData)(logicData)).LogicID)))))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0231;
							case 21:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0520;
							case 7:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0231;
							case 14:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0100;
							case 20:
								Log.Info((string)("[Cultivation][Story] 养成系统剧情结束，无可播放剧情"));
								((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).TriggerStoryStagePrepared();
								eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryEnd((((byte)(1))) != 0, (ICultivationLogicStoryData)(logicData), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ECultivationStorySourceType)((int)sourceType), (string)("")))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0100;
							case 3:
								logicData = ((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).GetLogicStoryByInstanceID((((ICultivationLogicStoryData)(logicData)).InstanceID));
								if (!((ICultivationLogicStoryData)(logicData)).Expanded)
								{
									num2 = 5;
									continue;
								}
								goto IL_032b;
							case 13:
								reference.<hasPlayableStories>5__3 = (byte)num3 != 0;
								eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryStart((ICultivationLogicStoryData)(logicData), ((<hasPlayableStories>5__3 ? ((byte)1) : ((byte)0))) != 0, (ECultivationStorySourceType)((int)sourceType)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 26;
									continue;
								}
								goto IL_0520;
							default:
								if (logicData != null)
								{
									num2 = 16;
									continue;
								}
								goto IL_00b7;
							case 15:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 4 : 9);
								continue;
							case 5:
							{
								bool flag = ((SettingsComponent)(((Entity)(((Entity)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).ClientScene())).SettingsComp())).GetAutoJumpReadPlot();
								eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).NetworkComp())).RequestCultivateExpandLogic((ICultivationLogicStoryData)(logicData), ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 23;
									continue;
								}
								goto IL_04e3;
							}
							case 12:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04e3;
								}
								IL_03d6:
								num2 = 18;
								continue;
								IL_04e3:
								num2 = 15;
								continue;
								IL_00b7:
								num2 = 8;
								continue;
								IL_0100:
								num2 = 24;
								continue;
								IL_0520:
								num2 = 2;
								continue;
								IL_0231:
								num2 = 27;
								continue;
								IL_032b:
								num2 = 19;
								continue;
								IL_0775:
								reference3 = ref reference2;
								num2 = 6;
								continue;
								IL_0783:
								num3 = num4;
								reference = ref reference4;
								num2 = 13;
								continue;
							}
							goto case 5;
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
							num = (<>1__state = 7);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
							<>7__wrap3 = default;
							eTTask2 = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayLogicStoryEnd((((byte)(1))) != 0, (ICultivationLogicStoryData)(logicData), (((byte)(1))) != 0, (ECultivationStorySourceType)((int)sourceType), (string)("")))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0c7d;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0c7d;
						case 3:
							{
								((ETTask)(eTTask2)).GetResult();
								eCultivationStoryEndType = (ECultivationStoryEndType)(1);
								break;
							}
							IL_0c7d:
							num2 = 3;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<unitStories>5__2 = null;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<unitStories>5__2 = null;
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ECultivationStoryEndType)((int)eCultivationStoryEndType));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayLogicStoryEnd>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool hasPlayableStories;

			public CultivationStoryPlayerBase <>4__this;

			public ICultivationLogicStoryData logicData;

			public ECultivationStorySourceType sourceType;

			public bool success;

			public string failReason;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					int num4 = default;
					ETTask eTTask = default;
					ICultivationLogicStoryData cultivationLogicStoryData2 = default;
					int num5 = default;
					Scene scene = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 5:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情 {0} 播放结束，播放结果：失败，原因：{1}"), (num4), (string)(failReason));
							goto end_IL_0034;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0109;
						case 10:
							num3 = ((ICultivationLogicStoryData)(cultivationLogicStoryData2)).LogicID;
							break;
						default:
							if (hasPlayableStories)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ce;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_00ce;
						case 1:
						{
							num4 = num5;
							Evt_CultivationLogicStoryPlayEnd evt_CultivationLogicStoryPlayEnd = new Evt_CultivationLogicStoryPlayEnd
							{
								LogicID = num4,
								Type = sourceType
							};
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene2 = scene;
							TraceRt.ViewEnter((442627042));
							((EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_CultivationLogicStoryPlayEnd));
							TraceRt.ViewExit();
							((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_CultivationLogicStoryPlayEnd));
							num2 = (success ? 4 : 5);
							continue;
						}
						case 4:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情 {0} 播放结束，播放结果：成功"), (num4));
							goto end_IL_0034;
						case 2:
						{
							scene = ((Entity)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).ClientScene();
							ICultivationLogicStoryData cultivationLogicStoryData = logicData;
							if (cultivationLogicStoryData == null)
							{
								cultivationLogicStoryData2 = cultivationLogicStoryData;
								num2 = 0;
							}
							else
							{
								cultivationLogicStoryData2 = cultivationLogicStoryData;
								num2 = 10;
							}
							continue;
						}
						case 0:
							num3 = 0;
							break;
						case 8:
							{
								eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).OnPlayLogicStoryEnd((ICultivationLogicStoryData)(logicData)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0109;
							}
							IL_00ce:
							num2 = 2;
							continue;
							IL_0109:
							num2 = 7;
							continue;
						}
						num5 = num3;
						num2 = 1;
						continue;
						end_IL_0034:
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
		private struct <PlayLogicStoryStart>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationLogicStoryData logicData;

			public CultivationStoryPlayerBase <>4__this;

			public ECultivationStorySourceType sourceType;

			public bool hasPlayableStories;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情组 {0} 播放开始，剧情实例 ID {1}，播放器类型 {2}"), (((ICultivationLogicStoryData)(logicData)).LogicID), (((ICultivationLogicStoryData)(logicData)).InstanceID), (string)(cultivationStoryPlayerBase.GetType().Name));
							Scene scene = ((Entity)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).ClientScene();
							Evt_CultivationLogicStoryPlayStart evt_CultivationLogicStoryPlayStart = new Evt_CultivationLogicStoryPlayStart
							{
								LogicID = ((ICultivationLogicStoryData)(logicData)).LogicID,
								Type = sourceType
							};
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							TraceRt.ViewEnter((ExprUtility.Multiply((-529853491), (-76491393))));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationLogicStoryPlayStart));
							TraceRt.ViewExit();
							((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_CultivationLogicStoryPlayStart));
							if (hasPlayableStories)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013d;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).OnPlayLogicStoryStart((ICultivationLogicStoryData)(logicData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_013d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_013d:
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
		private struct <PlayUnitStory>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public CultivationStoryPlayerBase <>4__this;

			public ICultivationLogicStoryData logicData;

			public CultivationUnitStoryData unitData;

			private <>c__DisplayClass20_0 <>8__1;

			public EStoryDisposeMode disposeMode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					int num2 = num switch
					{
						3 => 9, 
						1 => 25, 
						2 => 18, 
						0 => 7, 
						4 => 2, 
						_ => 14, 
					};
					ETTask<bool> eTTask3 = default;
					ETTask eTTask = default;
					string loadingPanelName = default;
					CultivationStoryPlayerBase cultivationStoryPlayerBase4 = default;
					int num6 = default;
					ICultivationLogicStoryData cultivationLogicStoryData4 = default;
					CultivationUnitStoryData cultivationUnitStoryData4 = default;
					object obj = default;
					CultivationStoryPlayerBase cultivationStoryPlayerBase2 = default;
					int num4 = default;
					ICultivationLogicStoryData cultivationLogicStoryData2 = default;
					CultivationUnitStoryData cultivationUnitStoryData2 = default;
					while (true)
					{
						CultivationStoryPlayerBase cultivationStoryPlayerBase3;
						int num5;
						ICultivationLogicStoryData cultivationLogicStoryData3;
						CultivationUnitStoryData cultivationUnitStoryData3;
						string text;
						switch (num2)
						{
						case 18:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0656;
						case 12:
							if (cultivationStoryPlayerBase.Counter > ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 22;
								continue;
							}
							goto IL_07df;
						default:
							<>8__1 = new <>c__DisplayClass20_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.logicData = logicData;
							<>8__1.unitData = unitData;
							eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayUnitStoryStart((ICultivationLogicStoryData)(<>8__1.logicData), (CultivationUnitStoryData)(<>8__1.unitData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0546;
						case 15:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							((ETTask)(eTTask)).GetResult();
							<>8__1.requestTask = ETTask<bool>.Create((((byte)(1))) != 0);
							<>8__1.logicFinished = (byte)(0) != 0;
							<>8__1.clientScene = ((Entity)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).ClientScene();
							<>8__1.cacheComp = ((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).CacheComp();
							((StoryComponent)(((Entity)(<>8__1.clientScene)).GetComponent<StoryComponent>())).SetCurSceneSubLevel((cfg.Cultivation.SceneSubLevel)((int)((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).GetSceneSubLevel()));
							loadingPanelName = string.Empty;
							if (cultivationStoryPlayerBase.CurrentStage == (cfg.Cultivation.EScheduleStageType)(0x23965891 ^ 597055631))
							{
								num2 = 12;
								continue;
							}
							goto IL_07df;
						case 23:
						{
							LogicStartArgs logicArgs = new LogicStartArgs(((ICultivationLogicStoryData)(<>8__1.logicData)).LogicID, (ESystemType)2, 0, ((ICultivationLogicStoryData)(<>8__1.logicData)).InstanceID, onStoryLogicFinish: OnAllStoryFinish, onStoryFinish: OnSigleStoryFinish, onStoryCmdNodesFinish: null, onAllCmdNodesFinish: OnAllStoryChoiceFinish, storyBlackBoardParams: null, isPhoneStory: (byte)(0) != 0, firstStoryLoadFinish: () =>
							{
								((CultivationStoryPlayerBase)(<>8__1.<>4__this)).OnUnitStoryLoadFinish((ICultivationLogicStoryData)(<>8__1.logicData), (CultivationUnitStoryData)(<>8__1.unitData));
								((CultivationStoryPlayerBase)(<>8__1.<>4__this)).TriggerStoryStagePrepared();
							});
							List<PlayStoryData> storyList = new List<PlayStoryData>
							{
								new PlayStoryData
								{
									StoryID = <>8__1.unitData.StoryID,
									LogicID = ((ICultivationLogicStoryData)(<>8__1.logicData)).LogicID,
									SkipTwo = <>8__1.unitData.SkipTwo,
									RandomChoiceList = <>8__1.unitData.RandomChoiceList
								}
							};
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = <>8__1.clientScene;
							Evt_CultivationStoryStageRecord evt_CultivationStoryStageRecord = new Evt_CultivationStoryStageRecord
							{
								CurrentStage = cultivationStoryPlayerBase.CurrentStage,
								LogicData = <>8__1.logicData,
								UnitData = <>8__1.unitData
							};
							TraceRt.ViewEnter((ExprUtility.Add((-790515607), (1318147053))));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationStoryStageRecord));
							TraceRt.ViewExit();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = <>8__1.clientScene;
							Evt_PlayStoryList evt_PlayStoryList = new Evt_PlayStoryList(logicArgs, storyList, null)
							{
								PlayMode = (EStoryPlayMode)(0),
								DisposeMode = disposeMode,
								LoadingPanelName = loadingPanelName
							};
							TraceRt.ViewEnter((ExprUtility.Add((-735737837), (1094689725))));
							ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_PlayStoryList));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0516;
						}
						case 17:
							eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase4)).PlayUnitStoryEnd((((byte)num6)) != 0, (ICultivationLogicStoryData)(cultivationLogicStoryData4), (CultivationUnitStoryData)(cultivationUnitStoryData4), (string)(obj)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02b2;
						case 10:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 19:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情单元 {0} 播放结束，所属剧情组 {1}，播放结果：被服务端打断，中止剧情播放流程"), (<>8__1.unitData.StoryID), (((ICultivationLogicStoryData)(<>8__1.logicData)).LogicID));
							eCultivationStoryEndType = (ECultivationStoryEndType)3;
							break;
						case 1:
							cultivationStoryPlayerBase3 = cultivationStoryPlayerBase2;
							num5 = num4;
							cultivationLogicStoryData3 = cultivationLogicStoryData2;
							cultivationUnitStoryData3 = cultivationUnitStoryData2;
							text = "剧情被强制销毁，播放中断";
							goto IL_0987;
						case 27:
							eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).PlayUnitStoryEnd((((byte)(1))) != 0, (ICultivationLogicStoryData)(<>8__1.logicData), (CultivationUnitStoryData)(<>8__1.unitData), (string)("")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_06ae;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b2;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0546;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06ae;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0516;
						case 11:
							cultivationStoryPlayerBase3 = cultivationStoryPlayerBase2;
							num5 = num4;
							cultivationLogicStoryData3 = cultivationLogicStoryData2;
							cultivationUnitStoryData3 = cultivationUnitStoryData2;
							text = "剧情协议错误";
							goto IL_0987;
						case 3:
							eTTask3 = ((ETTask<bool>)(<>8__1.requestTask)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0656;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eCultivationStoryEndType = (ECultivationStoryEndType)(0);
							break;
						case 24:
							((ETTask)(eTTask)).GetResult();
							num2 = (((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).IsInterruptedByServer() ? 19 : 20);
							continue;
						case 22:
							loadingPanelName = ((TbLoadingCONST)(((Tables)(CfgManager.tables)).TbLoadingCONST)).CultivationScheduleWatchSwitchLoading;
							goto IL_07df;
						case 5:
							((ETTask<bool>)(<>8__1.requestTask)).SetResult((((byte)(0))) != 0);
							goto IL_02a6;
						case 13:
							num2 = (((ETTask<bool>)(eTTask3)).GetResult() ? 27 : 21);
							continue;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 21:
						{
							int num3 = 0;
							ICultivationLogicStoryData cultivationLogicStoryData = <>8__1.logicData;
							CultivationUnitStoryData cultivationUnitStoryData = <>8__1.unitData;
							if (!<>8__1.logicFinished)
							{
								cultivationUnitStoryData2 = cultivationUnitStoryData;
								cultivationLogicStoryData2 = cultivationLogicStoryData;
								num4 = num3;
								cultivationStoryPlayerBase2 = cultivationStoryPlayerBase;
								num2 = 1;
							}
							else
							{
								cultivationUnitStoryData2 = cultivationUnitStoryData;
								cultivationLogicStoryData2 = cultivationLogicStoryData;
								num4 = num3;
								cultivationStoryPlayerBase2 = cultivationStoryPlayerBase;
								num2 = 11;
							}
							continue;
						}
						case 8:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 26:
							((ETTask)(eTTask)).GetResult();
							if (!<>8__1.logicFinished)
							{
								num2 = 5;
								continue;
							}
							goto IL_02a6;
						case 20:
							{
								eCultivationStoryEndType = (ECultivationStoryEndType)(1);
								break;
							}
							IL_0656:
							num2 = 13;
							continue;
							IL_0516:
							num2 = 26;
							continue;
							IL_07df:
							num2 = 23;
							continue;
							IL_02a6:
							num2 = 3;
							continue;
							IL_0546:
							num2 = 16;
							continue;
							IL_06ae:
							num2 = 24;
							continue;
							IL_0987:
							obj = text;
							cultivationUnitStoryData4 = cultivationUnitStoryData3;
							cultivationLogicStoryData4 = cultivationLogicStoryData3;
							num6 = num5;
							cultivationStoryPlayerBase4 = cultivationStoryPlayerBase3;
							num2 = 17;
							continue;
							IL_02b2:
							num2 = 6;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ECultivationStoryEndType)((int)eCultivationStoryEndType));
				void OnAllStoryChoiceFinish(LogicFinishInfo logicFinishInfos)
				{
					int num7 = 0;
					StoryFinishInfo value = default;
					while (true)
					{
						switch (num7)
						{
						default:
							if (!logicFinishInfos.StoryFinishInfos.TryGetValue(((<>c__DisplayClass20_0)(object)this).unitData.StoryID, out value))
							{
								return;
							}
							break;
						case 1:
						{
							((<>c__DisplayClass20_0)(object)this).unitData.CmdList = value.TriggeredCmdNodes;
							((<>c__DisplayClass20_0)(object)this).unitData.DiaryID = value.DiaryId;
							((<>c__DisplayClass20_0)(object)this).unitData.EndType = value.EndType;
							((CultivationCacheComponent)(((<>c__DisplayClass20_0)(object)this).cacheComp)).SetNotifiedStoryTips((List<IStoryTipsData>)(value.TriggeredTips));
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((<>c__DisplayClass20_0)(object)this).clientScene;
							Evt_CultivationStoryStageRecord evt_CultivationStoryStageRecord2 = new Evt_CultivationStoryStageRecord
							{
								CurrentStage = ((<>c__DisplayClass20_0)(object)this).<>4__this.CurrentStage,
								LogicData = ((<>c__DisplayClass20_0)(object)this).logicData,
								UnitData = ((<>c__DisplayClass20_0)(object)this).unitData
							};
							TraceRt.ViewEnter((ExprUtility.Add((258991521), (-89095635))));
							((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_CultivationStoryStageRecord2));
							TraceRt.ViewExit();
							return;
						}
						}
						num7 = 1;
					}
				}
				void OnAllStoryFinish(LogicFinishInfo _)
				{
					((<>c__DisplayClass20_0)(object)this).logicFinished = (byte)(1) != 0;
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((<>c__DisplayClass20_0)(object)this).clientScene;
					Evt_CultivationUnitStoryRequestEnd evt_CultivationUnitStoryRequestEnd = new Evt_CultivationUnitStoryRequestEnd
					{
						CurrentStage = ((<>c__DisplayClass20_0)(object)this).<>4__this.CurrentStage,
						LogicData = ((<>c__DisplayClass20_0)(object)this).logicData,
						UnitData = ((<>c__DisplayClass20_0)(object)this).unitData,
						RequestTask = ((<>c__DisplayClass20_0)(object)this).requestTask
					};
					TraceRt.ViewEnter((321732378));
					((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_CultivationUnitStoryRequestEnd));
					TraceRt.ViewExit();
				}
				void OnSigleStoryFinish(StoryFinishInfo storyFinishInfo)
				{
										goto __obf_state_87_default;
					__obf_state_87_2:
						((<>c__DisplayClass20_0)(object)this).unitData.SelectedDynamicChoice = new List<int>();
						goto IL_004b;
					__obf_state_87_default:
						if (((<>c__DisplayClass20_0)(object)this).unitData.SelectedDynamicChoice == null)
						{
							goto __obf_state_87_2;
						}
						goto IL_004b;
					__obf_state_87_0:
						{
							((<>c__DisplayClass20_0)(object)this).unitData.SelectedDynamicChoice.AddRange(storyFinishInfo.SelectedDynamicChoiceChoice);
							((<>c__DisplayClass20_0)(object)this).unitData.DiaryID = storyFinishInfo.DiaryId;
							((<>c__DisplayClass20_0)(object)this).unitData.EndType = storyFinishInfo.EndType;
							return;
						}
					IL_004b:
						goto __obf_state_87_0;


				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUnitStoryEnd>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStoryPlayerBase <>4__this;

			public ICultivationLogicStoryData logicData;

			public CultivationUnitStoryData unitData;

			public bool success;

			public string failReason;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情单元 {0} 播放结束，所属剧情组 {1}，播放结果：成功"), (unitData.StoryID), (((ICultivationLogicStoryData)(logicData)).LogicID));
							goto end_IL_0037;
						case 1:
							((ETTask)(eTTask)).GetResult();
							((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).UpdatePlayingStoryData((ExprUtility.Multiply((-1691519837), (0))), (0));
							num2 = ((!success) ? 2 : 5);
							break;
						case 2:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情单元 {0} 播放结束，所属剧情组 {1}，播放结果：失败，原因：{2}"), (unitData.StoryID), (((ICultivationLogicStoryData)(logicData)).LogicID), (string)(failReason));
							goto end_IL_0037;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						default:
							{
								eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).OnPlayUnitStoryEnd((ICultivationLogicStoryData)(logicData), (CultivationUnitStoryData)(unitData)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_0076;
							}
							IL_0076:
							num2 = 1;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <PlayUnitStoryStart>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationUnitStoryData unitData;

			public ICultivationLogicStoryData logicData;

			public CultivationStoryPlayerBase <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryPlayerBase cultivationStoryPlayerBase = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						default:
							Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情单元 {0} 播放开始，所属剧情组 {1}"), (unitData.StoryID), (((ICultivationLogicStoryData)(logicData)).LogicID));
							((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).Owner)).UpdatePlayingStoryData((((ICultivationLogicStoryData)(logicData)).LogicID), (unitData.StoryID));
							eTTask = ((ETTask)(((CultivationStoryPlayerBase)(cultivationStoryPlayerBase)).OnPlayUnitStoryStart((ICultivationLogicStoryData)(logicData), (CultivationUnitStoryData)(unitData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011d:
							num2 = 0;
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

		protected cfg.Cultivation.EScheduleStageType CurrentStage;

		protected bool IsPlayingStoryList;

		protected ETCancellationToken CancelToken;

		protected int Counter;

		public static bool GMInterrupted { get; set; }

		public CultivationStoryComponent Owner { get; set; }

		public void Init()
		{
			CultivationComponent cultivationComponent = ((CultivationStoryComponent)(((CultivationStoryPlayerBase)(this)).Owner)).CultivationComp();
			CurrentStage = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
			IsPlayingStoryList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			CancelToken = null;
			Counter = 0;
		}

		[AsyncStateMachine(typeof(<Play>d__13))]
		public unsafe virtual ETTask<ECultivationStoryEndType> Play(ICultivationLogicStoryData logicData, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode = EStoryDisposeMode.None)
		{
			<Play>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.sourceType = sourceType;
			obj.disposeMode = disposeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<Play>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Play>d__14))]
		public unsafe ETTask<ECultivationStoryEndType> Play(List<ICultivationLogicStoryData> logicList, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode = EStoryDisposeMode.None)
		{
			<Play>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>4__this = this;
			obj.logicList = logicList;
			obj.sourceType = sourceType;
			obj.disposeMode = disposeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<Play>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Stop()
		{
			int num = 0;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					return;
				}
				ETCancellationToken cancelToken = CancelToken;
				if (cancelToken == null)
				{
					eTCancellationToken = cancelToken;
					num = 1;
				}
				else
				{
					eTCancellationToken = cancelToken;
					num = 2;
				}
			}
		}

		private void HandleServerInterrupt()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(this)).Owner)).CultivationComp())).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)CurrentStage));
					return;
				}
				if (((CultivationStoryComponent)(((CultivationStoryPlayerBase)(this)).Owner)).IsForceNextStage())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void TriggerStoryStagePrepared()
		{
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(((CultivationStoryPlayerBase)(this)).Owner)).ClientScene();
			Evt_CultivationStoryStagePrepared evt_CultivationStoryStagePrepared = new Evt_CultivationStoryStagePrepared
			{
				CurrentStage = CurrentStage
			};
			TraceRt.ViewEnter((345071104));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationStoryStagePrepared));
			TraceRt.ViewExit();
		}

		private void TriggerStoryStageFinished()
		{
			Log.Info((string)("[Cultivation][Story] 养成系统剧情结束"));
			Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情结束, 当前阶段: {0}"), (cfg.Cultivation.EScheduleStageType)((int)CurrentStage))));
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(((CultivationStoryPlayerBase)(this)).Owner)).ClientScene();
			Evt_CultivationStoryStageFinished evt_CultivationStoryStageFinished = new Evt_CultivationStoryStageFinished
			{
				CurrentStage = CurrentStage
			};
			TraceRt.ViewEnter((484154567));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationStoryStageFinished));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<PlayLogicStory>d__19))]
		private unsafe ETTask<ECultivationStoryEndType> PlayLogicStory(ICultivationLogicStoryData logicData, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode)
		{
			<PlayLogicStory>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.sourceType = sourceType;
			obj.disposeMode = disposeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayLogicStory>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayUnitStory>d__20))]
		private unsafe ETTask<ECultivationStoryEndType> PlayUnitStory(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData, EStoryDisposeMode disposeMode)
		{
			<PlayUnitStory>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.unitData = unitData;
			obj.disposeMode = disposeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayUnitStory>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayLogicStoryStart>d__21))]
		private unsafe ETTask PlayLogicStoryStart(ICultivationLogicStoryData logicData, bool hasPlayableStories, ECultivationStorySourceType sourceType)
		{
			<PlayLogicStoryStart>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.hasPlayableStories = hasPlayableStories;
			obj.sourceType = sourceType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayLogicStoryStart>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayUnitStoryStart>d__22))]
		private unsafe ETTask PlayUnitStoryStart(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			<PlayUnitStoryStart>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.unitData = unitData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayUnitStoryStart>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayUnitStoryEnd>d__23))]
		private unsafe ETTask PlayUnitStoryEnd(bool success, ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData, string failReason = "")
		{
			<PlayUnitStoryEnd>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.success = success;
			obj.logicData = logicData;
			obj.unitData = unitData;
			obj.failReason = failReason;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayUnitStoryEnd>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayLogicStoryEnd>d__24))]
		private unsafe ETTask PlayLogicStoryEnd(bool success, ICultivationLogicStoryData logicData, bool hasPlayableStories, ECultivationStorySourceType sourceType, string failReason = "")
		{
			<PlayLogicStoryEnd>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.success = success;
			obj.logicData = logicData;
			obj.hasPlayableStories = hasPlayableStories;
			obj.sourceType = sourceType;
			obj.failReason = failReason;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<PlayLogicStoryEnd>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayLogicStoryStart>d__25))]
		protected unsafe virtual ETTask OnPlayLogicStoryStart(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryStart>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<OnPlayLogicStoryStart>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayUnitStoryStart>d__26))]
		protected unsafe virtual ETTask OnPlayUnitStoryStart(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			<OnPlayUnitStoryStart>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<OnPlayUnitStoryStart>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnUnitStoryLoadFinish(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
		}

		[AsyncStateMachine(typeof(<OnPlayUnitStoryEnd>d__28))]
		protected unsafe virtual ETTask OnPlayUnitStoryEnd(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			<OnPlayUnitStoryEnd>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<OnPlayUnitStoryEnd>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayLogicStoryEnd>d__29))]
		protected unsafe virtual ETTask OnPlayLogicStoryEnd(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryEnd>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationStoryPlayerBase.<OnPlayLogicStoryEnd>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}

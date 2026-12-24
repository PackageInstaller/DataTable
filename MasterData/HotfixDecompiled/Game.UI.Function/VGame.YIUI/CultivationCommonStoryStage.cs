namespace VGame.YIUI
{
	public abstract class CultivationCommonStoryStage : CultivationScheduleStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AfterStoryEnd>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage cultivationCommonStoryStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_009f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationComponent)(((CultivationScheduleStage)(cultivationCommonStoryStage)).Owner)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(cultivationCommonStoryStage)).StageType));
								break;
							}
							IL_009f:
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
		private struct <BeforeStoryStart>d__11 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0044;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <EnterPostprocess>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage cultivationCommonStoryStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((CultivationCommonStoryStage)(cultivationCommonStoryStage)).EnterPostprocessWhenNoStory();
							goto end_IL_0034;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!cultivationCommonStoryStage.ShouldPlayStory)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0034;
						default:
							eTTask = ((ETTask)(((CultivationCommonStoryStage)(cultivationCommonStoryStage)).<>n__2((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_006b;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006b;
							}
							IL_006b:
							num2 = 0;
							break;
						}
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
		private struct <EnterPreprocess>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 14, 
						0 => 10, 
						3 => 13, 
						1 => 11, 
						_ => 1, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_034e;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019c;
						case 0:
							eTTask = ((ETTask)(((CultivationCommonStoryStage)(CS$<>8__locals6)).EnterPreprocessWhenNoStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_034e;
						case 8:
							((ETTask)(eTTask)).GetResult();
							num2 = (CS$<>8__locals6.ShouldPlayStory ? 9 : 0);
							break;
						default:
							eTTask = ((ETTask)(((CultivationCommonStoryStage)(CS$<>8__locals6)).<>n__1((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_0113;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((CultivationCommonStoryStage)(CS$<>8__locals6)).StartStoryPlay();
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() => CS$<>8__locals6.IsStoryPrepared)), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_019c;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 9:
							eTTask = ((ETTask)(((CultivationCommonStoryStage)(CS$<>8__locals6)).BeforeStoryStart())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_00d2;
						case 5:
							{
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_019c:
							num2 = 3;
							break;
							IL_00d2:
							num2 = 2;
							break;
							IL_034e:
							num2 = 4;
							break;
							IL_0113:
							num2 = 8;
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
		private struct <EnterPreprocessWhenNoStory>d__14 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e8:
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
		private struct <Prepare>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage cultivationCommonStoryStage = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							cultivationCommonStoryStage.UnrequestedStories = new Dictionary<int, (ICultivationLogicStoryData, CultivationUnitStoryData)>();
							cultivationCommonStoryStage.ShouldPlayStory = ((CultivationCommonStoryStage)(cultivationCommonStoryStage)).HasUnCompletedStory();
							cultivationCommonStoryStage.IsStoryPrepared = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							cultivationCommonStoryStage.IsStoryFinished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							cultivationCommonStoryStage.StoryRequestLock = (byte)(0) != 0;
							cultivationCommonStoryStage.StoryBatchLock = (byte)(0) != 0;
							eTTask = ((ETTask<bool>)(((CultivationCommonStoryStage)(cultivationCommonStoryStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestStory>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			public ETTask<bool> requestTask;

			public CultivationUnitStoryData unitData;

			public ICultivationLogicStoryData logicData;

			private int <storyID>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage CS$<>8__locals7 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0288;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 0);
							continue;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022a;
						case 10:
						{
							((ETTask)(eTTask)).GetResult();
							CS$<>8__locals7.StoryRequestLock = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							Log.LogInfo((string)("[Cultivation] 养成阶段，排队请求剧情组 {0} 的剧情单元 {1} 结束"), (((ICultivationLogicStoryData)(logicData)).LogicID), (unitData.StoryID));
							bool flag2 = ((SettingsComponent)(((Entity)(YIUIComponent.ClientScene)).SettingsComp())).GetAutoJumpReadPlot();
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(CS$<>8__locals7)).Owner)).NetworkComp())).RequestCultivatePlotEnd((ICultivationLogicStoryData)(logicData), (CultivationUnitStoryData)(unitData), ((flag2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_022a;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							((ETTask<bool>)(requestTask)).SetResult((((byte)(1))) != 0);
							break;
						case 9:
							CS$<>8__locals7.UnrequestedStories.Remove(<storyID>5__2);
							goto IL_00c8;
						case 4:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							if (flag)
							{
								num2 = 9;
								continue;
							}
							goto IL_00c8;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							((ETTask<bool>)(requestTask)).SetResult((((byte)(1))) != 0);
							break;
						case 7:
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() => (CS$<>8__locals7.StoryRequestLock ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)))), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0288;
						case 1:
							<storyID>5__2 = unitData.StoryID;
							num2 = ((!CS$<>8__locals7.UnrequestedStories.ContainsKey(<storyID>5__2)) ? 12 : 7);
							continue;
						case 11:
							num2 = ((!CS$<>8__locals7.StoryBatchLock) ? 1 : 3);
							continue;
						case 8:
							{
								((ETTask<bool>)(requestTask)).SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
								CS$<>8__locals7.StoryRequestLock = (byte)(0) != 0;
								break;
							}
							IL_0288:
							num2 = 10;
							continue;
							IL_022a:
							num2 = 4;
							continue;
							IL_00c8:
							num2 = 8;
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
		private struct <RequestStoryBatch>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryStage <>4__this;

			private CultivationNetworkComponent <networkComp>5__2;

			private object <>u__1;

			private Dictionary<int, (ICultivationLogicStoryData, CultivationUnitStoryData)>.Enumerator <>7__wrap2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryStage CS$<>8__locals8 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() => (CS$<>8__locals8.StoryRequestLock ? 1 : 0) == 0)), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0161;
						case 0:
							((ETTask)(eTTask)).GetResult();
							<networkComp>5__2 = ((CultivationComponent)(((CultivationScheduleStage)(CS$<>8__locals8)).Owner)).NetworkComp();
							CS$<>8__locals8.StoryBatchLock = (byte)(1) != 0;
							CS$<>8__locals8.StoryRequestLock = (byte)(1) != 0;
							<>7__wrap2 = CS$<>8__locals8.UnrequestedStories.GetEnumerator();
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0161:
							num2 = 0;
							continue;
						}
						break;
					}
					try
					{
						num2 = 0;
						ETTask<bool> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num != (1))
								{
									goto IL_01d3;
								}
								num2 = 2;
								break;
							case 2:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0237;
							case 4:
								if (!<>7__wrap2.MoveNext())
								{
									goto end_IL_01a2;
								}
								num2 = 3;
								break;
							case 3:
							{
								<>7__wrap2.Current.Deconstruct(out var _, out var value);
								var (cultivationLogicStoryData, cultivationUnitStoryData) = value;
								Log.LogInfo((string)("[Cultivation] 养成阶段结束前，批量请求剧情组 {0} 的剧情单元 {1} 结束"), (((ICultivationLogicStoryData)(cultivationLogicStoryData)).LogicID), (cultivationUnitStoryData.StoryID));
								bool flag = ((SettingsComponent)(((Entity)(YIUIComponent.ClientScene)).SettingsComp())).GetAutoJumpReadPlot();
								eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(<networkComp>5__2)).RequestCultivatePlotEnd((ICultivationLogicStoryData)(cultivationLogicStoryData), (CultivationUnitStoryData)(cultivationUnitStoryData), ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_0237;
							}
							case 5:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 1:
								{
									((ETTask<bool>)(eTTask2)).GetResult();
									goto IL_01d3;
								}
								IL_01d3:
								num2 = 4;
								break;
								IL_0237:
								num2 = 1;
								break;
							}
							continue;
							end_IL_01a2:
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
							case 0:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap2 = default;
						CS$<>8__locals8.UnrequestedStories.Clear();
						CS$<>8__locals8.StoryRequestLock = (byte)(0) != 0;
						CS$<>8__locals8.StoryBatchLock = (byte)(0) != 0;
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
					<networkComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<networkComp>5__2 = null;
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

		protected bool ShouldPlayStory;

		protected bool IsStoryPrepared;

		protected bool IsStoryFinished;

		protected bool StoryRequestLock;

		protected bool StoryBatchLock;

		protected Dictionary<int, (ICultivationLogicStoryData, CultivationUnitStoryData)> UnrequestedStories = new Dictionary<int, (ICultivationLogicStoryData, CultivationUnitStoryData)>();

		protected abstract bool HasUnCompletedStory();

		public override bool HasAnythingToDo()
		{
			return ((CultivationCommonStoryStage)(this)).HasUnCompletedStory();
		}

		[AsyncStateMachine(typeof(<Prepare>d__8))]
		public unsafe override ETTask<bool> Prepare(CultivationStageSwitchContext context)
		{
			<Prepare>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPreprocess>d__9))]
		public unsafe override ETTask EnterPreprocess(CultivationStageSwitchContext context)
		{
			<EnterPreprocess>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPostprocess>d__10))]
		public unsafe override ETTask EnterPostprocess(CultivationStageSwitchContext context)
		{
			<EnterPostprocess>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BeforeStoryStart>d__11))]
		protected unsafe virtual ETTask BeforeStoryStart()
		{
			<BeforeStoryStart>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected abstract void StartStoryPlay();

		[AsyncStateMachine(typeof(<AfterStoryEnd>d__13))]
		protected unsafe virtual ETTask AfterStoryEnd()
		{
			<AfterStoryEnd>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPreprocessWhenNoStory>d__14))]
		protected unsafe virtual ETTask EnterPreprocessWhenNoStory()
		{
			<EnterPreprocessWhenNoStory>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void EnterPostprocessWhenNoStory()
		{
			((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(this)).StageType));
		}

		internal void StoryPrepared()
		{
			IsStoryPrepared = (byte)(1) != 0;
		}

		internal void StoryFinished()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (IsStoryFinished)
					{
						return;
					}
					break;
				case 1:
					IsStoryFinished = (byte)(1) != 0;
					((ETTask)(((CultivationCommonStoryStage)(this)).AfterStoryEnd())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		internal void RecordStory(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryBatchLock)
					{
						return;
					}
					break;
				case 1:
				{
					int storyID = unitData.StoryID;
					UnrequestedStories[storyID] = (logicData, unitData);
					return;
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RequestStory>d__19))]
		internal unsafe ETTask RequestStory(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData, ETTask<bool> requestTask)
		{
			<RequestStory>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.unitData = unitData;
			obj.requestTask = requestTask;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestStoryBatch>d__20))]
		internal unsafe ETTask RequestStoryBatch()
		{
			<RequestStoryBatch>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}

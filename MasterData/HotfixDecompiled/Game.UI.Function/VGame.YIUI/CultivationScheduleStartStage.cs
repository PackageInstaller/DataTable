namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.ScheduleStart)]
	public class CultivationScheduleStartStage : CultivationStageStoryStage, ICultivationLoadingScheduleStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreprocessWhenNoStory>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleStartStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleStartStage cultivationScheduleStartStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((CultivationScheduleStartStage)(cultivationScheduleStartStage)).TransferInEnterPreprocess = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((CultivationComponent)(((CultivationScheduleStage)(cultivationScheduleStartStage)).Owner)).TransferToNextStageAsync((cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(cultivationScheduleStartStage)).StageType)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0050;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <Prepare>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationScheduleStartStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleStartStage cultivationScheduleStartStage = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0197;
						case 7:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 9 : 6);
							continue;
						case 5:
							((CultivationScheduleStartStage)(cultivationScheduleStartStage)).TransferInEnterPreprocess = (((byte)(0))) != 0;
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationScheduleStartStage)).Owner)).NetworkComp())).RequestCultivateCellBoxCalTask())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0197;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 4);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = ((ETTask<bool>)(((CultivationScheduleStartStage)(cultivationScheduleStartStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01e1;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e1;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0197:
							num2 = 7;
							continue;
							IL_01e1:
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

		public bool TransferInEnterPreprocess { get; private set; }

		public override bool HasAnythingToDo()
		{
			return (byte)(1) != 0;
		}

		public override LoadingConfig GetLoadingName(CultivationStageSwitchContext context)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (ShouldPlayStory)
					{
						return LoadingConfig.Default;
					}
					break;
				case 0:
					return ((CultivationScheduleStage)(this)).GetLoadingName((context));
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__6))]
		public unsafe override ETTask<bool> Prepare(CultivationStageSwitchContext context)
		{
			<Prepare>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPreprocessWhenNoStory>d__7))]
		protected unsafe override ETTask EnterPreprocessWhenNoStory()
		{
			<EnterPreprocessWhenNoStory>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void EnterPostprocessWhenNoStory()
		{
		}
	}
}

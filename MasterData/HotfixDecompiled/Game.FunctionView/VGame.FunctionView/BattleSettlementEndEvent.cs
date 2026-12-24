namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class BattleSettlementEndEvent : AAsyncEvent<Evt_BattleSettlementEnd>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_BattleSettlementEnd evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 13 : 3);
					ETTask<bool> eTTask2 = default;
					BattleSettleComponent battleSettleComponent = default;
					ETTask eTTask = default;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (BattleTestRuntimeContext.SuppressNetwork)
							{
								break;
							}
							goto IL_02dc;
						case 9:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 11;
								continue;
							}
							break;
						case 7:
							battleSettleComponent = ((Entity)(((Scene)(this.scene)).CurrentScene())).GetComponent<BattleSettleComponent>();
							if (battleSettleComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_031d;
						case 11:
							eTTask = ((ETTask)(BattleSettleUtils.EndBattleSettle((evt.ViewData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00db;
						case 0:
							((BattleSettleComponent)(battleSettleComponent)).ClearBattleSettleData();
							goto IL_031d;
						case 5:
						{
							Scene scene2 = scene;
							int num3 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((1903789714), (1922792059))));
							BattleAPI.SetInBattleSettle((Scene)(scene2), (((byte)num3)) != 0);
							TraceRt.ViewExit();
							goto IL_02e8;
						}
						case 2:
							eTTask2 = ((ETTask<bool>)(BattleSettleUtils.CheckRestartBattle((evt.ViewData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a4;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 8);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 13:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a4;
						case 8:
							if (BattleTestRuntimeContext.Active)
							{
								num2 = 6;
								continue;
							}
							goto IL_02dc;
						case 14:
							scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							if (scene != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_02e8;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00db:
							num2 = 12;
							continue;
							IL_031d:
							num2 = 2;
							continue;
							IL_00a4:
							num2 = 9;
							continue;
							IL_02e8:
							num2 = 7;
							continue;
							IL_02dc:
							num2 = 14;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_BattleSettlementEnd evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementEndEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}

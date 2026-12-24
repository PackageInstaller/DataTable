namespace VGame.FunctionView.NewbieGuide
{
	public class GuideBattlePauseNodeHandler : AGuideFlowNodeHandler<GuideBattlePauseNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideBattlePauseNode node;

			public GuideBattlePauseNodeHandler <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideBattlePauseNodeHandler guideBattlePauseNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					Scene scene = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							node.HasPausedBattle = (byte)(1) != 0;
							Scene scene3 = scene;
							int num3 = 1;
							int num4 = 1;
							TraceRt.ViewEnter((1622955));
							BattleAPI.Pause((Scene)(scene3), (((byte)num3)) != 0, (((byte)num4)) != 0);
							TraceRt.ViewExit();
							goto IL_0060;
						}
						case 7:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideBattlePauseNode>)(guideBattlePauseNodeHandler)).CompleteAsync((flow), (GuideBattlePauseNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0194;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0194;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							((AGuideFlowNodeHandler<GuideBattlePauseNode>)(guideBattlePauseNodeHandler)).CallFailure((flow), (GuideBattlePauseNode)(node));
							break;
						case 0:
						{
							scene = SceneUtil.FirstCurrentScene();
							Scene scene2 = scene;
							TraceRt.ViewEnter((396339578));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
							TraceRt.ViewExit();
							num2 = ((battleWorldSnapshot == null) ? 6 : 5);
							continue;
						}
						default:
							if (!node.HasPausedBattle)
							{
								num2 = 0;
								continue;
							}
							goto IL_0060;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0060:
							num2 = 7;
							continue;
							IL_0194:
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

		[AsyncStateMachine(typeof(<ExecAsync>d__0))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideBattlePauseNode node)
		{
			<ExecAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideBattlePauseNodeHandler.<ExecAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(GuideBattlePauseNode node)
		{
			Scene scene = default;
						goto __obf_state_398_default;
			__obf_state_398_2:
				{
					node.HasPausedBattle = (byte)(0) != 0;
					scene = SceneUtil.FirstCurrentScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((197869401));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_398_0;
					}
					return;
				}
			__obf_state_398_0:
				{
					Scene scene3 = scene;
					TraceRt.ViewEnter((57255342));
					BattleAPI.Resume((Scene)(scene3));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_398_default:
				if (!node.HasPausedBattle)
				{
					return;
				}
				goto __obf_state_398_2;


		}
	}
}

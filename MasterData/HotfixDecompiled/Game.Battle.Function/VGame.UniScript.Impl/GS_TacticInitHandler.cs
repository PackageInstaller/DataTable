namespace VGame.UniScript.Impl
{
	public class GS_TacticInitHandler : AsyncNodeHandler<GS_TacticInit>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_TacticInit self;

			public AsyncNode.Flag cancel;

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
					int num2 = ((num != 0) ? 1 : 0);
					TeamEntity teamEntity = default;
					int teamNum = default;
					TacticPassiveSkill tacticPassiveSkill2 = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							teamEntity = ((Entity)(((Node)(self)).GraphAgent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
							teamNum = ((BattleScriptComponent)(((Entity)(((Entity)(teamEntity)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetTeamIdx((TeamEntity)(teamEntity));
							tacticPassiveSkill2 = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetConf() as TacticPassiveSkill;
							if (tacticPassiveSkill2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0198;
						case 2:
							if (((AsyncNode.Flag)(cancel)).Cancel)
							{
								goto IL_0102;
							}
							num2 = 9;
							continue;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b3;
						case 9:
							buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0198;
						case 3:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							goto IL_0102;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 5:
						{
							TacticPassiveSkill tacticPassiveSkill = tacticPassiveSkill2;
							((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticUIView
							{
								team = teamEntity,
								TeamId = ((TeamEntity)(teamEntity)).TeamId,
								teamNum = teamNum,
								text = ((PassiveSkill)(tacticPassiveSkill)).Name,
								maxNum = ((ValueInput<int>)(self.maxNum)).value,
								curNum = 0,
								anim = "Idle",
								type = ((TacticPassiveSkill)(tacticPassiveSkill)).TactiUIType
							}));
							goto IL_0198;
						}
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_TacticInitHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(((Node)(self)).BattleTimer())).WaitFrameAsync((ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02b3;
						case 7:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0102:
							num2 = 4;
							continue;
							IL_0198:
							num2 = 7;
							continue;
							IL_02b3:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public override void RegisterPorts(GS_TacticInit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004b;
			IL_004b:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_TacticInit gS_TacticInit = default;
			ValueInput<int> valueInput = default;
			while (true)
			{
				GS_TacticInit gS_TacticInit2;
				ValueInput<int> valueInput2;
				switch (num)
				{
				case 2:
					gS_TacticInit2 = gS_TacticInit;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (ExprUtility.Xor((-1138379351), (-1132011201))));
					goto IL_00ac;
				case 3:
					gS_TacticInit2 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<int>((string)("maxNum"), (string)("maxNum"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_TacticInit = gS_TacticInit2;
						num = 2;
						continue;
					}
					goto IL_00ac;
				case 1:
					{
						gS_TacticInit.maxNum = valueInput;
						((AsyncNodeHandler<GS_TacticInit>)(this)).RegisterPorts((GS_TacticInit)(self));
						return;
					}
					IL_00ac:
					valueInput = valueInput2;
					gS_TacticInit = gS_TacticInit2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((807969483), (917550883))));
			goto IL_004b;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(GS_TacticInit self, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<Invoke>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_TacticInitHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((68909047));
			goto IL_003a;
		}
	}
}

namespace VGame.Battle.Function
{
	public class PuppetAttackStateActionHandler : AFSMActionTaskHandler<PuppetAttackStateAction>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CastSkill>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Unit unit;

			public PuppetAttackStateAction task;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 4;
								break;
							}
							goto end_IL_0030;
						case 4:
							((ActionTask)(task)).EndAction();
							goto end_IL_0030;
						default:
						{
							int num3 = BattleUtil.GetSkillIDFromTemplate((Unit)(unit), (task.templateID));
							eTTask = ((ETTask<bool>)(((SkillGraph)(((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).AddSkillInfo((num3)))).Start())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0146;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(PuppetAttackStateActionHandler.<CastSkill>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0146;
							}
							IL_0146:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override void OnExecute(PuppetAttackStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0065;
			IL_0065:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			SimpleMoveComponent simpleMoveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((AFSMActionTaskHandler<PuppetAttackStateAction>)(this)).OnExecute((PuppetAttackStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					SimpleMoveComponent simpleMoveComponent2 = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent2 == null)
					{
						simpleMoveComponent = simpleMoveComponent2;
						num = 4;
					}
					else
					{
						simpleMoveComponent = simpleMoveComponent2;
						num = 2;
					}
					continue;
				}
				case 4:
					num = 3;
					continue;
				case 2:
					((SimpleMoveComponent)(simpleMoveComponent)).Align();
					goto case 4;
				case 3:
					((ETTask)(((PuppetAttackStateActionHandler)(this)).CastSkill((PuppetAttackStateAction)(task), (Unit)(unit)))).Coroutine();
					return;
				}
				break;
			}
			TraceRt.E0((26323270));
			goto IL_0065;
		}

		[AsyncStateMachine(typeof(<CastSkill>d__1))]
		private unsafe ETTask CastSkill(PuppetAttackStateAction task, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<CastSkill>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.task = task;
				obj.unit = unit;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PuppetAttackStateActionHandler.<CastSkill>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((455380007));
			goto IL_0020;
		}
	}
}

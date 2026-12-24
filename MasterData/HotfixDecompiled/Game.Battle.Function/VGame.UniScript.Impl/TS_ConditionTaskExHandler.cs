namespace VGame.UniScript.Impl
{
	public class TS_ConditionTaskExHandler : AFlowNodeHandler<TS_ConditionTaskEx>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_ConditionTaskEx self;

			public FlowOutput truePort;

			public FlowOutput falsePort;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000b;
				}
				goto IL_0180;
				IL_0180:
				num = 5;
				goto IL_000b;
				IL_000b:
				IUniAgent uniAgent = default;
				int num3 = default;
				Unit unit = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 5:
						((Task)(self.conditionTask)).SetOwnerSystem((ITaskSystem)(((Node)(self)).graph));
						uniAgent = ((ATargetScriptBase)(self)).Owner<IUniAgent>();
						if (uniAgent != null)
						{
							num = 8;
							continue;
						}
						goto IL_0090;
					case 6:
						uniAgent = ((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(uniAgent as Entity)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetDirectorSkillTeam())).GetCurMainMember();
						goto IL_0090;
					case 4:
						((FlowOutput)(truePort)).Call((f));
						return;
					case 1:
						((ConditionTask)(self.conditionTask)).Enable((IUniAgent)(uniAgent), (IBlackboard)(((Graph)(((Node)(self)).graph)).blackboard));
						num = (((ConditionTask)(self.conditionTask)).Check((IUniAgent)(uniAgent), (IBlackboard)(((Graph)(((Node)(self)).graph)).blackboard)) ? 4 : 2);
						continue;
					case 9:
						if (num3 != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0090;
					case 0:
						num2 = 0;
						goto IL_01eb;
					case 3:
						num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 1 : 0);
						goto IL_01eb;
					case 8:
					{
						Unit obj = uniAgent as Unit;
						if (obj == null)
						{
							unit = obj;
							num = 0;
						}
						else
						{
							unit = obj;
							num = 3;
						}
						continue;
					}
					case 2:
						{
							((FlowOutput)(falsePort)).Call((f));
							return;
						}
						IL_0090:
						num = 1;
						continue;
						IL_01eb:
						num3 = num2;
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((394316304));
				goto IL_0180;
			}
		}

		public override void RegisterPorts(TS_ConditionTaskEx self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00d9;
			IL_00d9:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					obj.truePort = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					obj.falsePort = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (obj.self.conditionTask != null)
					{
						goto IL_0085;
					}
					return;
				case 2:
					((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					return;
				}
				break;
				IL_0085:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Xor((-1701392067), (-1863313193))));
			goto IL_00d9;
		}

		public override void OnGraphStarted(TS_ConditionTaskEx flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((AFlowNodeHandler<TS_ConditionTaskEx>)(this)).OnGraphStarted((TS_ConditionTaskEx)(flowNode));
					if (((Node)(flowNode)).graphAgent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					((Task)(flowNode.conditionTask)).SetOwnerSystem((ITaskSystem)(((Node)(flowNode)).graph));
					((ConditionTask)(flowNode.conditionTask)).Enable((IUniAgent)(((Node)(flowNode)).graphAgent), (IBlackboard)(((Graph)(((Node)(flowNode)).graph)).blackboard));
					return;
				case 3:
					if (flowNode.conditionTask != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((330704611));
			goto IL_004a;
		}
	}
}

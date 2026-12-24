namespace VGame.UniScript.Impl
{
	public class TS_ConditionTaskHandler : AFlowNodeHandler<TS_ConditionTask>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_ConditionTask self;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000b;
				}
				goto IL_0146;
				IL_0146:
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
						uniAgent = ((ATargetScriptBase)(self)).Owner<IUniAgent>();
						if (uniAgent != null)
						{
							num = 8;
							continue;
						}
						goto IL_0065;
					case 6:
						uniAgent = ((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(uniAgent as Entity)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetDirectorSkillTeam())).GetCurMainMember();
						goto IL_0065;
					case 4:
						((FlowOutput)(self.OnSuccess)).Call((f));
						return;
					case 1:
						((Task)(self.conditionList)).SetOwnerSystem((ITaskSystem)(((Node)(self)).graph));
						num = (((ConditionTask)(self.conditionList)).Check((IUniAgent)(uniAgent), (IBlackboard)(((Graph)(((Node)(self)).graph)).blackboard)) ? 4 : 2);
						continue;
					case 9:
						if (num3 != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0065;
					case 0:
						num2 = 0;
						goto IL_01b1;
					case 3:
						num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 1 : 0);
						goto IL_01b1;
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
							((FlowOutput)(self.OnFail)).Call((f));
							return;
						}
						IL_0065:
						num = 1;
						continue;
						IL_01b1:
						num3 = num2;
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((76778486));
				goto IL_0146;
			}
		}

		public override void RegisterPorts(TS_ConditionTask self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 4;
			goto IL_0008;
			IL_0008:
			TS_ConditionTask tS_ConditionTask3 = default;
			FlowOutput flowOutput3 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			TS_ConditionTask tS_ConditionTask = default;
			while (true)
			{
				TS_ConditionTask tS_ConditionTask2;
				FlowOutput flowOutput2;
				TS_ConditionTask tS_ConditionTask4;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 1:
					tS_ConditionTask2 = tS_ConditionTask3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (186720567));
					goto IL_0144;
				case 0:
					tS_ConditionTask3.OnSuccess = flowOutput3;
					tS_ConditionTask4 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("OnFail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						tS_ConditionTask = tS_ConditionTask4;
						num = 3;
						continue;
					}
					goto IL_0160;
				case 3:
					tS_ConditionTask4 = tS_ConditionTask;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (405103107));
					goto IL_0160;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					tS_ConditionTask2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("OnSuccess"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						tS_ConditionTask3 = tS_ConditionTask2;
						num = 1;
						continue;
					}
					goto IL_0144;
				case 5:
					{
						tS_ConditionTask.OnFail = flowOutput;
						return;
					}
					IL_0144:
					flowOutput3 = flowOutput2;
					tS_ConditionTask3 = tS_ConditionTask2;
					num = 0;
					continue;
					IL_0160:
					flowOutput = flowOutput4;
					tS_ConditionTask = tS_ConditionTask4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((282324518));
			goto IL_008a;
		}

		public override void OnGraphStarted(TS_ConditionTask flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((AFlowNodeHandler<TS_ConditionTask>)(this)).OnGraphStarted((TS_ConditionTask)(flowNode));
				((ConditionTask)(flowNode.conditionList)).Enable((IUniAgent)(((Node)(flowNode)).graphAgent), (IBlackboard)(((Graph)(((Node)(flowNode)).graph)).blackboard));
				return;
			}
			TraceRt.E0((508069061));
			goto IL_0038;
		}
	}
}

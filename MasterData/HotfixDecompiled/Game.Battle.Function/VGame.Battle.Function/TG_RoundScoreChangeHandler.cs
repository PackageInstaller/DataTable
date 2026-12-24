namespace VGame.Battle.Function
{
	public class TG_RoundScoreChangeHandler : AFlowNodeHandler<TG_RoundScoreChange>, IGenericEvtScriptHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TG_RoundScoreChange flowNode;

			internal TeamEntity <RegisterPorts>b__0()
			{
				return flowNode.Team;
			}

			internal int <RegisterPorts>b__1()
			{
				return flowNode.oldSource;
			}

			internal int <RegisterPorts>b__2()
			{
				return flowNode.newSource;
			}

			internal int <RegisterPorts>b__3()
			{
				return flowNode.addSource;
			}

			internal int <RegisterPorts>b__4()
			{
				return flowNode.enemySource;
			}
		}

		public override void OnPostGraphStarted(TG_RoundScoreChange flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00b5;
			IL_00b5:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 3:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0097;
				case 1:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 3;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					if (entity != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((310354318));
			goto IL_00b5;
		}

		public override void OnGraphStoped(TG_RoundScoreChange flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0077;
				case 2:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_0077;
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(flowNode.OnFireEvent)));
						return;
					}
					IL_0077:
					if (entity != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1927804217), (1477679542))));
			goto IL_0020;
		}

		public override void RegisterPorts(TG_RoundScoreChange flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 5;
			goto IL_0008;
			IL_0008:
			TG_RoundScoreChange tG_RoundScoreChange2 = default;
			FlowOutput flowOutput = default;
			TG_RoundScoreChange tG_RoundScoreChange = default;
			ValueInput<ETriggerTarget> valueInput = default;
			<>c__DisplayClass2_0 obj = default;
			while (true)
			{
				TG_RoundScoreChange tG_RoundScoreChange4;
				FlowOutput flowOutput2;
				TG_RoundScoreChange tG_RoundScoreChange3;
				ValueInput<ETriggerTarget> valueInput2;
				switch (num)
				{
				case 1:
					tG_RoundScoreChange4 = tG_RoundScoreChange2;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (581612961 ^ 0x35E0A26F));
					goto IL_0102;
				case 4:
					tG_RoundScoreChange3 = tG_RoundScoreChange;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (292909544));
					goto IL_011e;
				case 5:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNodeBase;
					tG_RoundScoreChange4 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_RoundScoreChange2 = tG_RoundScoreChange4;
						num = 1;
						continue;
					}
					goto IL_0102;
				case 0:
					tG_RoundScoreChange2.exec = flowOutput;
					tG_RoundScoreChange3 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<ETriggerTarget>((string)("事件对象"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tG_RoundScoreChange = tG_RoundScoreChange3;
						num = 4;
						continue;
					}
					goto IL_011e;
				case 3:
					{
						tG_RoundScoreChange.target = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("Team"), (ValueHandler<TeamEntity>)(new ValueHandler<TeamEntity>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("OldSource"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("NewSource"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__2)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("AddSource"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__3)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("EnemySource"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__4)), (string)(""));
						return;
					}
					IL_0102:
					flowOutput = flowOutput2;
					tG_RoundScoreChange2 = tG_RoundScoreChange4;
					num = 0;
					continue;
					IL_011e:
					valueInput = valueInput2;
					tG_RoundScoreChange = tG_RoundScoreChange3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((36068911));
			goto IL_0067;
		}
	}
}

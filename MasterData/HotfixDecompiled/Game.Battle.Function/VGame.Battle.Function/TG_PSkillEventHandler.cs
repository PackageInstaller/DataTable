namespace VGame.Battle.Function
{
	public class TG_PSkillEventHandler : AFlowNodeHandler<TG_PSkillEvent>, IGenericEvtScriptHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TG_PSkillEvent flowNode;

			internal IUniAgent <RegisterPorts>b__0()
			{
				return flowNode.EventOwner;
			}

			internal int <RegisterPorts>b__1()
			{
				return flowNode.SkillId;
			}

			internal int <RegisterPorts>b__2()
			{
				return flowNode.SkillLevel;
			}

			internal EPSkillSlotType <RegisterPorts>b__3()
			{
				return flowNode.SlotType;
			}
		}

		public override void OnPostGraphStarted(TG_PSkillEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0075;
			IL_0075:
			num = 3;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					entity = buffGraph.buff.ownerSkill;
					goto IL_007d;
				case 0:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PSkillEvent>)(new Action<Evt_PSkillEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 3:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 2;
							continue;
						}
						goto IL_007d;
					}
					IL_007d:
					if (entity != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((206206678));
			goto IL_0075;
		}

		public override void OnGraphStoped(TG_PSkillEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0061;
			IL_0061:
			num = 3;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PSkillEvent>)(new Action<Evt_PSkillEvent>(flowNode.OnFireEvent)));
					return;
				case 1:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0031;
				case 3:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 1;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					if (entity != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((465274772));
			goto IL_0061;
		}

		public override void RegisterPorts(TG_PSkillEvent flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_014c;
			IL_014c:
			num = 5;
			goto IL_000b;
			IL_000b:
			TG_PSkillEvent tG_PSkillEvent5 = default;
			ValueInput<bool> valueInput3 = default;
			TG_PSkillEvent tG_PSkillEvent4 = default;
			ValueInput<List<EPSkillEventTag>> valueInput2 = default;
			<>c__DisplayClass2_0 obj = default;
			FlowOutput flowOutput = default;
			TG_PSkillEvent tG_PSkillEvent = default;
			while (true)
			{
				TG_PSkillEvent tG_PSkillEvent6;
				ValueInput<bool> valueInput4;
				TG_PSkillEvent tG_PSkillEvent2;
				FlowOutput flowOutput2;
				TG_PSkillEvent tG_PSkillEvent3;
				ValueInput<List<EPSkillEventTag>> valueInput;
				switch (num)
				{
				case 7:
					tG_PSkillEvent6 = tG_PSkillEvent5;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (479779306));
					goto IL_0180;
				case 1:
					tG_PSkillEvent4.tags = valueInput2;
					tG_PSkillEvent6 = obj.flowNode;
					valueInput4 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("后排可触发"), (string)("bTriggerInBackUp"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						tG_PSkillEvent5 = tG_PSkillEvent6;
						num = 7;
						continue;
					}
					goto IL_0180;
				case 0:
					tG_PSkillEvent5.bTriggerInBackUp = valueInput3;
					tG_PSkillEvent2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_PSkillEvent = tG_PSkillEvent2;
						num = 2;
						continue;
					}
					goto IL_019e;
				case 5:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNodeBase;
					tG_PSkillEvent3 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<List<EPSkillEventTag>>((string)("触发事件Tag"), (string)("tags"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tG_PSkillEvent4 = tG_PSkillEvent3;
						num = 6;
						continue;
					}
					goto IL_0164;
				case 6:
					tG_PSkillEvent3 = tG_PSkillEvent4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (433860539));
					goto IL_0164;
				case 2:
					tG_PSkillEvent2 = tG_PSkillEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (419560357));
					goto IL_019e;
				case 3:
					{
						tG_PSkillEvent.exec = flowOutput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("EventOwner"), (ValueHandler<IUniAgent>)(new ValueHandler<IUniAgent>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("SkillId"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("SkillLevel"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__2)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("SlotType"), (ValueHandler<EPSkillSlotType>)(new ValueHandler<EPSkillSlotType>(obj.<RegisterPorts>b__3)), (string)(""));
						return;
					}
					IL_0180:
					valueInput3 = valueInput4;
					tG_PSkillEvent5 = tG_PSkillEvent6;
					num = 0;
					continue;
					IL_0164:
					valueInput2 = valueInput;
					tG_PSkillEvent4 = tG_PSkillEvent3;
					num = 1;
					continue;
					IL_019e:
					flowOutput = flowOutput2;
					tG_PSkillEvent = tG_PSkillEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((452474931));
			goto IL_014c;
		}
	}
}

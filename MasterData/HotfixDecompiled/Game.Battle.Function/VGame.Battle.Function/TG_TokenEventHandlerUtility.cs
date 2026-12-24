namespace VGame.Battle.Function
{
	internal static class TG_TokenEventHandlerUtility
	{
		private const int MaxFireDepth = 1;

		public static EventDispatcherComponent GetDispatcher(EventNode flowNode, Entity target)
		{
			int num = ((target == null) ? 5 : 2);
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00b5;
				default:
					return ((Entity)(target)).GetComponent<EventDispatcherComponent>();
				case 1:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00b5;
				case 4:
					return ((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>();
				case 5:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 3;
					}
					else
					{
						buffGraph = obj3;
						num = 1;
					}
					break;
				}
				case 6:
					passiveSkillInstance = (PassiveSkillInstance)obj;
					num = ((passiveSkillInstance != null) ? 4 : 0);
					break;
				case 0:
					{
						return ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
					}
					IL_00b5:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		public static void RegisterBasePorts(EventNode flowNode, out ValueInput<Entity> target, out ValueInput<FP> triggerTimeInterval, out ValueInput<int> totalTimes, out FlowOutput exec)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				target = ((FlowNode)(flowNode)).AddValueInput<Entity>((string)("目标"), (string)("target"));
				triggerTimeInterval = ((ValueInput<FP>)(((FlowNode)(flowNode)).AddValueInput<FP>((string)("触发事件时间间隔(秒)"), (string)("triggerTimeInterval")))).SetDefaultAndSerializedValue(((ExprUtility.Multiply((-1691519837), (0)))));
				totalTimes = ((ValueInput<int>)(((FlowNode)(flowNode)).AddValueInput<int>((string)("触发次数"), (string)("times")))).SetDefaultAndSerializedValue((-1));
				exec = ((FlowNode)(flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
				return;
			}
			TraceRt.E0((530119746));
			goto IL_002f;
		}

		public static void Fire(ValueInput<int> totalTimes, ref int triggeredTimes, ValueInput<FP> triggerTimeInterval, ref FP triggeredTimestamp, ref int fireDepth, FlowOutput exec)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0166;
			IL_0166:
			num = 7;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 7:
					if (fireDepth >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					if ((((ValueInput<FP>)(triggerTimeInterval)).value) > ((0)))
					{
						num = 1;
						continue;
					}
					goto IL_0134;
				case 6:
					triggeredTimestamp = ET.Game.FixedTime;
					goto IL_0134;
				case 1:
					if (((ET.Game.FixedTime) - (triggeredTimestamp)) < (((ValueInput<FP>)(triggerTimeInterval)).value))
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					if (((ValueInput<int>)(totalTimes)).value != -1)
					{
						num = 2;
						continue;
					}
					goto IL_0183;
				case 2:
					if (triggeredTimes >= ((ValueInput<int>)(totalTimes)).value)
					{
						return;
					}
					num = 8;
					continue;
				case 8:
					triggeredTimes += 1;
					goto IL_0183;
				case 3:
					{
						fireDepth = ExprUtility.Add((fireDepth), (1));
						try
						{
							switch (0)
							{
							}
							((FlowOutput)(exec)).Call((default));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								fireDepth -= 1;
								break;
							}
						}
					}
					IL_0183:
					num = 4;
					continue;
					IL_0134:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1981515869), (1628362327))));
			goto IL_0166;
		}
	}
}

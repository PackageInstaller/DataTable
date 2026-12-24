namespace VGame.UniScript.Impl
{
	public class TS_SilenceEffectHandler : AFlowNodeHandler<TS_SilenceEffect>
	{
		public override void RegisterPorts(TS_SilenceEffect flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 5;
			goto IL_0008;
			IL_0008:
			TS_SilenceEffect tS_SilenceEffect2 = default;
			ValueInput<bool> valueInput = default;
			TS_SilenceEffect tS_SilenceEffect = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_SilenceEffect tS_SilenceEffect4;
				ValueInput<bool> valueInput2;
				TS_SilenceEffect tS_SilenceEffect3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					tS_SilenceEffect4 = tS_SilenceEffect2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (429744142));
					goto IL_00d7;
				case 5:
					tS_SilenceEffect4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("开闭沉默"), (string)("isEnable"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_SilenceEffect2 = tS_SilenceEffect4;
						num = 1;
						continue;
					}
					goto IL_00d7;
				case 3:
					tS_SilenceEffect3 = tS_SilenceEffect;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (150489157));
					goto IL_00f2;
				case 0:
					tS_SilenceEffect2.isEnable = valueInput;
					tS_SilenceEffect3 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SilenceEffect = tS_SilenceEffect3;
						num = 3;
						continue;
					}
					goto IL_00f2;
				case 4:
					{
						tS_SilenceEffect.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00f2:
					flowOutput = flowOutput2;
					tS_SilenceEffect = tS_SilenceEffect3;
					num = 4;
					continue;
					IL_00d7:
					valueInput = valueInput2;
					tS_SilenceEffect2 = tS_SilenceEffect4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((498521234));
			goto IL_0050;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 2;
			goto IL_0008;
			IL_0008:
			TS_SilenceEffect tS_SilenceEffect = default;
			Unit unit = default;
			object obj5 = default;
			Graph graph2 = default;
			object obj8 = default;
			object obj10 = default;
			object obj13 = default;
			object obj15 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				object obj7;
				object obj9;
				object obj11;
				switch (num)
				{
				case 2:
					tS_SilenceEffect = ((Flow*)((nint)(&flow)))->node as TS_SilenceEffect;
					unit = ((ATargetScriptBase)(tS_SilenceEffect)).Owner<Unit>();
					num = ((unit != null) ? 3 : 8);
					continue;
				case 4:
					obj4 = obj5;
					obj6 = graph2.name;
					goto IL_0134;
				case 9:
					obj7 = obj8;
					obj9 = obj10;
					obj11 = null;
					goto IL_0161;
				case 0:
				{
					object obj12 = obj13;
					object obj14 = obj15;
					if (tS_SilenceEffect == null)
					{
						obj10 = obj14;
						obj8 = obj12;
						num = 9;
					}
					else
					{
						obj10 = obj14;
						obj8 = obj12;
						num = 6;
					}
					continue;
				}
				case 8:
				{
					Graph graph = ((Node)(((Flow*)((nint)(&flow)))->node)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj5 = "TS_SilenceEffect: Owner<Unit>() is null. Graph: {0}, Node: {1}";
						num = 5;
					}
					else
					{
						graph2 = graph;
						obj5 = "TS_SilenceEffect: Owner<Unit>() is null. Graph: {0}, Node: {1}";
						num = 4;
					}
					continue;
				}
				case 6:
					obj7 = obj8;
					obj9 = obj10;
					obj11 = ((Node)(tS_SilenceEffect)).name;
					goto IL_0161;
				case 5:
					obj4 = obj5;
					obj6 = null;
					goto IL_0134;
				case 7:
					Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3))));
					return;
				case 3:
					{
						((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).bSilenced = ((((ValueInput<bool>)(tS_SilenceEffect.isEnable)).value ? ((byte)1) : ((byte)0))) != 0;
						((FlowOutput)(tS_SilenceEffect.output)).Call((flow));
						return;
					}
					IL_0161:
					obj3 = obj11;
					obj2 = obj9;
					obj = obj7;
					num = 7;
					continue;
					IL_0134:
					obj15 = obj6;
					obj13 = obj4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((301559543));
			goto IL_008f;
		}
	}
}

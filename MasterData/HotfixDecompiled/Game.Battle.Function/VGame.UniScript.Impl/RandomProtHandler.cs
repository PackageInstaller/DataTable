namespace VGame.UniScript.Impl
{
	public class RandomProtHandler : AFlowNodeHandler<RandomProt>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public RandomProt node;

			public List<FlowOutput> outs;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 12;
					goto IL_0008;
				}
				goto IL_0077;
				IL_0077:
				num = 11;
				goto IL_0008;
				IL_0008:
				RandomProt randomProt = default;
				int num2 = default;
				RandomProt randomProt3 = default;
				int num4 = default;
				int num6 = default;
				RandomProt randomProt5 = default;
				VGame.Battle.Model.BuffGraph buffGraph = default;
				object obj = default;
				while (true)
				{
					RandomProt randomProt2;
					int num3;
					RandomProt randomProt4;
					int num5;
					RandomProt randomProt6;
					int num7;
					switch (num)
					{
					case 1:
						randomProt.current = num2;
						goto IL_02ee;
					case 0:
						randomProt3.current = num4;
						goto IL_00b0;
					case 7:
						if (!node.bOnlyView)
						{
							num = 9;
							continue;
						}
						goto IL_00b0;
					case 2:
						randomProt2 = randomProt3;
						num3 = TraceRt.WI((num4), (381182271));
						goto IL_034d;
					case 11:
						num = ((!node.bOnlyView) ? 10 : 3);
						continue;
					case 3:
					{
						randomProt4 = node;
						TSRandom tSRandom2 = ((EngineRuntime)(((Graph)(((Node)(node)).graph)).engine)).random;
						int num9 = 0;
						int portCount2 = node._portCount;
						TraceRt.Rand((456287284));
						num5 = ((TSRandom)(tSRandom2)).Range((num9), (portCount2));
						if (TraceRt.On)
						{
							num6 = num5;
							randomProt5 = randomProt4;
							num = 4;
							continue;
						}
						goto IL_0322;
					}
					case 10:
					{
						randomProt6 = node;
						TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(node)).graph)).engine)).random;
						int num8 = 0;
						int portCount = node._portCount;
						TraceRt.Rand((487801816));
						num7 = ((TSRandom)(tSRandom)).Range((num8), (portCount));
						if (TraceRt.On)
						{
							num2 = num7;
							randomProt = randomProt6;
							num = 14;
							continue;
						}
						goto IL_0306;
					}
					case 6:
						randomProt5.current = num6;
						goto IL_02ee;
					case 14:
						randomProt6 = randomProt;
						num7 = TraceRt.WI((num2), (370911282));
						goto IL_0306;
					case 4:
						randomProt4 = randomProt5;
						num5 = TraceRt.WI((num6), (ExprUtility.Multiply((-40024471), (-942391066))));
						goto IL_0322;
					case 9:
						randomProt2 = node;
						num3 = BattleTestSession.Branch((Entity)(buffGraph.buff.owner), (string)("graph.branch"), (buffGraph.buff.buffConfigId), (buffGraph.buff.level), (string)(BattleTestSession.RandomSite((Node)(node))), (ExprUtility.Multiply((-1691519837), (0))), (node._portCount), (node.current));
						if (TraceRt.On)
						{
							num4 = num3;
							randomProt3 = randomProt2;
							num = 2;
							continue;
						}
						goto IL_034d;
					case 8:
						if (obj != null)
						{
							num = 7;
							continue;
						}
						goto IL_00b0;
					case 13:
						buffGraph = ((Node)(node)).rootGraph as VGame.Battle.Model.BuffGraph;
						obj = buffGraph?.buff;
						num = 8;
						continue;
					case 5:
						{
							((FlowOutput)(outs[node.current])).Call((f));
							return;
						}
						IL_00b0:
						num = 5;
						continue;
						IL_034d:
						num4 = num3;
						randomProt3 = randomProt2;
						num = 0;
						continue;
						IL_02ee:
						num = 13;
						continue;
						IL_0306:
						num2 = num7;
						randomProt = randomProt6;
						num = 1;
						continue;
						IL_0322:
						num6 = num5;
						randomProt5 = randomProt4;
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((258380466));
				goto IL_0077;
			}

			internal int <RegisterPorts>b__1()
			{
				return node.current;
			}
		}

		public override void RegisterPorts(RandomProt node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00a6;
			IL_00a6:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<FlowOutput> list2 = default;
			FlowOutput flowOutput2 = default;
			int num2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				List<FlowOutput> list;
				FlowOutput flowOutput;
				switch (num)
				{
				case 0:
					list2.Add(flowOutput2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004d;
				case 5:
					num = ((num2 >= obj.node._portCount) ? 2 : 1);
					continue;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.outs = new List<FlowOutput>();
					num2 = 0;
					goto IL_004d;
				case 6:
					list = list2;
					flowOutput = flowOutput2;
					TraceRt.WS((397395625));
					goto IL_012e;
				case 1:
					list = obj.outs;
					flowOutput = ((FlowNode)(obj.node)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list2 = list;
						num = 6;
						continue;
					}
					goto IL_012e;
				case 2:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.node)).AddValueOutput((string)("Current"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_004d:
					num = 5;
					continue;
					IL_012e:
					flowOutput2 = flowOutput;
					list2 = list;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-924183679), (-1265215058))));
			goto IL_00a6;
		}
	}
}

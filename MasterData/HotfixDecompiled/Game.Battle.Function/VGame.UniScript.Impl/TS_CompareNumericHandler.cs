namespace VGame.UniScript.Impl
{
	public class TS_CompareNumericHandler : AFlowNodeHandler<TS_CompareNumeric>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_CompareNumeric flowNode;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return TS_CompareNumericHandler.Evaluate((TS_CompareNumeric)(flowNode));
				}
				TraceRt.E0((294436511));
				goto IL_0021;
			}
		}

		public override void RegisterPorts(TS_CompareNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_00be;
			IL_00be:
			num = 4;
			goto IL_000b;
			IL_000b:
			TS_CompareNumeric tS_CompareNumeric = default;
			FlowOutput flowOutput = default;
			TS_CompareNumeric tS_CompareNumeric14 = default;
			ValueInput<ETSNumericCompareOp> valueInput8 = default;
			TS_CompareNumeric tS_CompareNumeric7 = default;
			ValueInput<int> valueInput4 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueOutput<bool> valueOutput = default;
			TS_CompareNumeric tS_CompareNumeric10 = default;
			TS_CompareNumeric tS_CompareNumeric5 = default;
			ValueInput<ENumericId> valueInput2 = default;
			TS_CompareNumeric tS_CompareNumeric6 = default;
			ValueInput<int> valueInput3 = default;
			TS_CompareNumeric tS_CompareNumeric3 = default;
			FlowOutput flowOutput3 = default;
			while (true)
			{
				TS_CompareNumeric tS_CompareNumeric9;
				FlowOutput flowOutput4;
				TS_CompareNumeric tS_CompareNumeric13;
				ValueInput<ETSNumericCompareOp> valueInput7;
				TS_CompareNumeric tS_CompareNumeric12;
				ValueInput<int> valueInput6;
				TS_CompareNumeric tS_CompareNumeric11;
				ValueOutput<bool> valueOutput2;
				TS_CompareNumeric tS_CompareNumeric8;
				ValueInput<int> valueInput5;
				TS_CompareNumeric tS_CompareNumeric2;
				FlowOutput flowOutput2;
				TS_CompareNumeric tS_CompareNumeric4;
				ValueInput<ENumericId> valueInput;
				switch (num)
				{
				case 6:
					tS_CompareNumeric9 = tS_CompareNumeric;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (532848402));
					goto IL_043f;
				case 3:
					tS_CompareNumeric13 = tS_CompareNumeric14;
					valueInput7 = valueInput8;
					TraceRt.WO((valueInput7), (ExprUtility.Xor((1349820563), (1311696835))));
					goto IL_03e5;
				case 15:
					tS_CompareNumeric12 = tS_CompareNumeric7;
					valueInput6 = valueInput4;
					TraceRt.WO((valueInput6), (355762687));
					goto IL_03a9;
				case 13:
					tS_CompareNumeric14.compareOp = valueInput8;
					tS_CompareNumeric11 = obj.flowNode;
					valueOutput2 = ((FlowNode)(obj.flowNode)).AddValueOutput((string)("结果"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput2;
						tS_CompareNumeric10 = tS_CompareNumeric11;
						num = 17;
						continue;
					}
					goto IL_0403;
				case 17:
					tS_CompareNumeric11 = tS_CompareNumeric10;
					valueOutput2 = valueOutput;
					TraceRt.WO((valueOutput2), (373033695));
					goto IL_0403;
				case 16:
					tS_CompareNumeric13 = obj.flowNode;
					valueInput7 = ((ValueInput<ETSNumericCompareOp>)(((FlowNode)(obj.flowNode)).AddValueInput<ETSNumericCompareOp>((string)("比较模式"), (string)("op")))).SetDefaultAndSerializedValue((ETSNumericCompareOp)(ExprUtility.Multiply((-1691519837), (0))));
					if (TraceRt.On)
					{
						valueInput8 = valueInput7;
						tS_CompareNumeric14 = tS_CompareNumeric13;
						num = 3;
						continue;
					}
					goto IL_03e5;
				case 7:
					tS_CompareNumeric5.numericId = valueInput2;
					if (obj.flowNode.byCharacter)
					{
						num = 9;
						continue;
					}
					goto IL_0342;
				case 9:
					tS_CompareNumeric12 = obj.flowNode;
					valueInput6 = ((ValueInput<int>)(((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("我方号位(1开始)"), (string)("selfIdx")))).SetDefaultAndSerializedValue((ExprUtility.Xor((-2097817526), (-2097817525))));
					if (TraceRt.On)
					{
						valueInput4 = valueInput6;
						tS_CompareNumeric7 = tS_CompareNumeric12;
						num = 15;
						continue;
					}
					goto IL_03a9;
				case 0:
					tS_CompareNumeric8 = tS_CompareNumeric6;
					valueInput5 = valueInput3;
					TraceRt.WO((valueInput5), (526060793));
					goto IL_03c7;
				case 1:
					tS_CompareNumeric3.outTrue = flowOutput3;
					tS_CompareNumeric9 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						tS_CompareNumeric = tS_CompareNumeric9;
						num = 6;
						continue;
					}
					goto IL_043f;
				case 2:
					tS_CompareNumeric10.result = valueOutput;
					tS_CompareNumeric2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						tS_CompareNumeric3 = tS_CompareNumeric2;
						num = 8;
						continue;
					}
					goto IL_0421;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_CompareNumeric4 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<ENumericId>((string)("数值类型"), (string)("nid"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_CompareNumeric5 = tS_CompareNumeric4;
						num = 10;
						continue;
					}
					goto IL_038d;
				case 5:
					tS_CompareNumeric7.selfIdx = valueInput4;
					tS_CompareNumeric8 = obj.flowNode;
					valueInput5 = ((ValueInput<int>)(((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("敌方号位(1开始)"), (string)("enemyIdx")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput3 = valueInput5;
						tS_CompareNumeric6 = tS_CompareNumeric8;
						num = 0;
						continue;
					}
					goto IL_03c7;
				case 11:
					tS_CompareNumeric6.enemyIdx = valueInput3;
					goto IL_0342;
				case 10:
					tS_CompareNumeric4 = tS_CompareNumeric5;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (340561491));
					goto IL_038d;
				case 8:
					tS_CompareNumeric2 = tS_CompareNumeric3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (268931882));
					goto IL_0421;
				case 14:
					{
						tS_CompareNumeric.outFalse = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_043f:
					flowOutput = flowOutput4;
					tS_CompareNumeric = tS_CompareNumeric9;
					num = 14;
					continue;
					IL_0403:
					valueOutput = valueOutput2;
					tS_CompareNumeric10 = tS_CompareNumeric11;
					num = 2;
					continue;
					IL_038d:
					valueInput2 = valueInput;
					tS_CompareNumeric5 = tS_CompareNumeric4;
					num = 7;
					continue;
					IL_0421:
					flowOutput3 = flowOutput2;
					tS_CompareNumeric3 = tS_CompareNumeric2;
					num = 1;
					continue;
					IL_03a9:
					valueInput4 = valueInput6;
					tS_CompareNumeric7 = tS_CompareNumeric12;
					num = 5;
					continue;
					IL_03c7:
					valueInput3 = valueInput5;
					tS_CompareNumeric6 = tS_CompareNumeric8;
					num = 11;
					continue;
					IL_03e5:
					valueInput8 = valueInput7;
					tS_CompareNumeric14 = tS_CompareNumeric13;
					num = 13;
					continue;
					IL_0342:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((527278126));
			goto IL_00be;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			TS_CompareNumeric tS_CompareNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					tS_CompareNumeric = ((Flow*)((nint)(&flow)))->node as TS_CompareNumeric;
					num = ((!TS_CompareNumericHandler.Evaluate((TS_CompareNumeric)(tS_CompareNumeric))) ? 1 : 2);
					continue;
				case 2:
					((FlowOutput)(tS_CompareNumeric.outTrue)).Call((flow));
					return;
				case 1:
					((FlowOutput)(tS_CompareNumeric.outFalse)).Call((flow));
					return;
				}
				break;
			}
			TraceRt.E0((350157833));
			goto IL_0020;
		}

		private static bool Evaluate(TS_CompareNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_022f;
			IL_022f:
			num = 19;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity5 = default;
			Entity entity = default;
			Entity entity3 = default;
			Entity entity2 = default;
			object obj = default;
			object obj18 = default;
			object obj20 = default;
			object obj9 = default;
			object obj7 = default;
			TeamEntity teamEntity4 = default;
			int num2 = default;
			int num3 = default;
			object obj3 = default;
			TeamEntity teamEntity3 = default;
			NumericComponent numericComponent = default;
			NumericComponent numericComponent2 = default;
			object obj14 = default;
			object obj15 = default;
			object obj16 = default;
			Graph graph2 = default;
			TeamEntity teamEntity2 = default;
			object obj4 = default;
			while (true)
			{
				TeamEntity teamEntity6;
				object obj13;
				object obj11;
				object obj12;
				object obj2;
				object obj6;
				object obj8;
				object obj10;
				switch (num)
				{
				case 4:
					teamEntity6 = teamEntity5;
					obj13 = null;
					goto IL_040a;
				case 5:
					entity = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					entity2 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_02ab;
				case 12:
					obj11 = obj;
					obj12 = null;
					goto IL_03ac;
				case 10:
				{
					object obj17 = obj18;
					object obj19 = obj20;
					if (flowNode == null)
					{
						obj9 = obj19;
						obj7 = obj17;
						num = 9;
					}
					else
					{
						obj9 = obj19;
						obj7 = obj17;
						num = 2;
					}
					continue;
				}
				case 18:
				{
					teamEntity4 = ((Entity)(entity3)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					TeamEntity obj5 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
					num2 = Math.Max(0, ((ValueInput<int>)(flowNode.selfIdx)).value - (1));
					num3 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Subtract((((ValueInput<int>)(flowNode.enemyIdx)).value), (1)));
					if (teamEntity4 == null)
					{
						teamEntity5 = obj5;
						num = 4;
					}
					else
					{
						teamEntity5 = obj5;
						num = 7;
					}
					continue;
				}
				case 0:
					entity2 = (Entity)obj3;
					goto IL_02ab;
				case 11:
					obj2 = null;
					goto IL_0436;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					obj2 = ((TeamEntity)(teamEntity3)).GetMemberByIdx((num3));
					goto IL_0436;
				case 9:
					obj6 = obj7;
					obj8 = obj9;
					obj10 = null;
					goto IL_03dc;
				case 14:
					numericComponent = ((Entity)(entity)).GetComponent<NumericComponent>();
					numericComponent2 = ((Entity)(entity2)).GetComponent<NumericComponent>();
					num = ((numericComponent == null || numericComponent2 == null) ? 16 : 20);
					continue;
				case 17:
					num = (flowNode.byCharacter ? 18 : 5);
					continue;
				case 16:
					return (byte)(0) != 0;
				case 13:
					Log.Info((string)(ZString.Format((string)(obj14), (string)(obj15), (string)(obj16))));
					return (byte)(0) != 0;
				case 7:
					teamEntity6 = teamEntity5;
					obj13 = ((TeamEntity)(teamEntity4)).GetMemberByIdx((num2));
					goto IL_040a;
				case 6:
					obj11 = obj;
					obj12 = graph2.name;
					goto IL_03ac;
				case 2:
					obj6 = obj7;
					obj8 = obj9;
					obj10 = ((Node)(flowNode)).name;
					goto IL_03dc;
				case 19:
					entity3 = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
					num = ((entity3 != null) ? 17 : 8);
					continue;
				case 3:
				{
					TeamEntity teamEntity = teamEntity2;
					entity = (Entity)obj4;
					if (teamEntity == null)
					{
						teamEntity3 = teamEntity;
						num = 11;
					}
					else
					{
						teamEntity3 = teamEntity;
						num = 21;
					}
					continue;
				}
				case 8:
				{
					Graph graph = ((Node)(flowNode)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj = "TS_CompareNumeric: Owner<Entity>() is null. Graph: {0}, Node: {1}";
						num = 12;
					}
					else
					{
						graph2 = graph;
						obj = "TS_CompareNumeric: Owner<Entity>() is null. Graph: {0}, Node: {1}";
						num = 6;
					}
					continue;
				}
				case 20:
					{
						FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((ValueInput<ENumericId>)(flowNode.numericId)).value));
						FP fP2 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)((int)((ValueInput<ENumericId>)(flowNode.numericId)).value));
						return TS_CompareNumericHandler.Compare((fP), (fP2), (ETSNumericCompareOp)((int)((ValueInput<ETSNumericCompareOp>)(flowNode.compareOp)).value));
					}
					IL_0436:
					obj3 = obj2;
					num = 0;
					continue;
					IL_02ab:
					num = ((entity == null || entity2 == null) ? 15 : 14);
					continue;
					IL_03ac:
					obj20 = obj12;
					obj18 = obj11;
					num = 10;
					continue;
					IL_040a:
					obj4 = obj13;
					teamEntity2 = teamEntity6;
					num = 3;
					continue;
					IL_03dc:
					obj16 = obj10;
					obj15 = obj8;
					obj14 = obj6;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((362039766));
			goto IL_022f;
		}

		private static bool Compare(FP a, FP b, ETSNumericCompareOp op)
		{
			return (op switch
			{
				ETSNumericCompareOp.Greater => 5, 
				ETSNumericCompareOp.GreaterEqual => 3, 
				ETSNumericCompareOp.LessEqual => 6, 
				ETSNumericCompareOp.Less => 4, 
				ETSNumericCompareOp.NotEqual => 1, 
				ETSNumericCompareOp.Equal => 2, 
				_ => 0, 
			}) switch
			{
				2 => (a) == (b), 
				4 => (a) < (b), 
				1 => (a) != (b), 
				3 => (a) >= (b), 
				6 => (a) <= (b), 
				0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => (a) > (b), 
			};
		}
	}
}

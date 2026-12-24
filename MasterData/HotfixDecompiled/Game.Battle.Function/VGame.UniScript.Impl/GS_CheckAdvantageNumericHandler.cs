namespace VGame.UniScript.Impl
{
	public class GS_CheckAdvantageNumericHandler : AFlowNodeHandler<GS_CheckAdvantageNumeric>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_CheckAdvantageNumericHandler <>4__this;

			public GS_CheckAdvantageNumeric self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0041;
				IL_0041:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GS_CheckAdvantageNumericHandler)(<>4__this)).Exec((flow), (GS_CheckAdvantageNumeric)(self));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((-45680796), (-73263633))));
				goto IL_0041;
			}
		}

		private static readonly ENumericId[] fourNumericIds;

		public override void RegisterPorts(GS_CheckAdvantageNumeric self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_0117;
			IL_0117:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric7 = default;
			ValueInput<bool> valueInput4 = default;
			<>c__DisplayClass1_0 obj = default;
			ValueInput<int> valueInput = default;
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric2 = default;
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric5 = default;
			ValueInput<bool> valueInput2 = default;
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric11 = default;
			ValueInput<ENumericId> valueInput7 = default;
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric4 = default;
			FlowOutput flowOutput3 = default;
			FlowOutput flowOutput = default;
			GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric = default;
			while (true)
			{
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric8;
				ValueInput<int> valueInput5;
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric6;
				ValueInput<bool> valueInput3;
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric12;
				ValueInput<bool> valueInput8;
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric10;
				ValueInput<ENumericId> valueInput6;
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric9;
				FlowOutput flowOutput4;
				GS_CheckAdvantageNumeric gS_CheckAdvantageNumeric3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 7:
					gS_CheckAdvantageNumeric7.isEnemy = valueInput4;
					gS_CheckAdvantageNumeric8 = obj.self;
					valueInput5 = ((ValueInput<int>)(((FlowNode)(obj.self)).AddValueInput<int>((string)("号位(1开始)"), (string)("指定队伍中的第几号位，取不到走False")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_CheckAdvantageNumeric2 = gS_CheckAdvantageNumeric8;
						num = 12;
						continue;
					}
					goto IL_0316;
				case 2:
					gS_CheckAdvantageNumeric5.isLowest = valueInput2;
					gS_CheckAdvantageNumeric6 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("是否敌方"), (string)("true取敌方、false取我方"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_CheckAdvantageNumeric7 = gS_CheckAdvantageNumeric6;
						num = 6;
						continue;
					}
					goto IL_02f8;
				case 5:
					gS_CheckAdvantageNumeric12 = gS_CheckAdvantageNumeric5;
					valueInput8 = valueInput2;
					TraceRt.WO((valueInput8), (179120469));
					goto IL_02da;
				case 6:
					gS_CheckAdvantageNumeric6 = gS_CheckAdvantageNumeric7;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (219571444));
					goto IL_02f8;
				case 9:
					gS_CheckAdvantageNumeric11.numericId = valueInput7;
					gS_CheckAdvantageNumeric12 = obj.self;
					valueInput8 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("是否取最低"), (string)("true判最低、false判最高"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput8;
						gS_CheckAdvantageNumeric5 = gS_CheckAdvantageNumeric12;
						num = 5;
						continue;
					}
					goto IL_02da;
				case 1:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_CheckAdvantageNumeric10 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<ENumericId>((string)("属性"), (string)("参与判定的属性（Real 破/防/专/闪 四选一）"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_CheckAdvantageNumeric11 = gS_CheckAdvantageNumeric10;
						num = 3;
						continue;
					}
					goto IL_02be;
				case 3:
					gS_CheckAdvantageNumeric10 = gS_CheckAdvantageNumeric11;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (125594864));
					goto IL_02be;
				case 4:
					gS_CheckAdvantageNumeric4.outputTrue = flowOutput3;
					gS_CheckAdvantageNumeric9 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						gS_CheckAdvantageNumeric = gS_CheckAdvantageNumeric9;
						num = 0;
						continue;
					}
					goto IL_0352;
				case 0:
					gS_CheckAdvantageNumeric9 = gS_CheckAdvantageNumeric;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (310482681));
					goto IL_0352;
				case 10:
					gS_CheckAdvantageNumeric3 = gS_CheckAdvantageNumeric4;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (78708311));
					goto IL_0334;
				case 12:
					gS_CheckAdvantageNumeric8 = gS_CheckAdvantageNumeric2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (ExprUtility.Multiply((-1126890735), (-537180226))));
					goto IL_0316;
				case 8:
					gS_CheckAdvantageNumeric2.slotIdx = valueInput;
					gS_CheckAdvantageNumeric3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_CheckAdvantageNumeric4 = gS_CheckAdvantageNumeric3;
						num = 10;
						continue;
					}
					goto IL_0334;
				case 13:
					{
						gS_CheckAdvantageNumeric.outputFalse = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0334:
					flowOutput3 = flowOutput2;
					gS_CheckAdvantageNumeric4 = gS_CheckAdvantageNumeric3;
					num = 4;
					continue;
					IL_0316:
					valueInput = valueInput5;
					gS_CheckAdvantageNumeric2 = gS_CheckAdvantageNumeric8;
					num = 8;
					continue;
					IL_0352:
					flowOutput = flowOutput4;
					gS_CheckAdvantageNumeric = gS_CheckAdvantageNumeric9;
					num = 13;
					continue;
					IL_02f8:
					valueInput4 = valueInput3;
					gS_CheckAdvantageNumeric7 = gS_CheckAdvantageNumeric6;
					num = 7;
					continue;
					IL_02be:
					valueInput7 = valueInput6;
					gS_CheckAdvantageNumeric11 = gS_CheckAdvantageNumeric10;
					num = 9;
					continue;
					IL_02da:
					valueInput2 = valueInput8;
					gS_CheckAdvantageNumeric5 = gS_CheckAdvantageNumeric12;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1389740057), (-1757462186))));
			goto IL_0117;
		}

		private void Exec(Flow flow, GS_CheckAdvantageNumeric self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000c;
			}
			goto IL_02e0;
			IL_02e0:
			num = 19;
			goto IL_000c;
			IL_000c:
			object obj2 = default;
			int num3 = default;
			int num6 = default;
			FP fP2 = default;
			FP fP = default;
			ENumericId eNumericId = default;
			ENumericId eNumericId3 = default;
			Unit unit = default;
			object obj7 = default;
			object obj6 = default;
			int num7 = default;
			object obj5 = default;
			int num4 = default;
			TeamEntity teamEntity = default;
			int num5 = default;
			ENumericId eNumericId2 = default;
			Graph graph = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				object obj;
				int num2;
				object obj3;
				bool flag;
				object obj4;
				switch (num)
				{
				case 6:
					obj = obj2;
					num2 = num3;
					obj3 = null;
					goto IL_03fe;
				case 14:
					if (num6 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02d4;
				case 3:
					fP2 = fP;
					eNumericId = eNumericId3;
					goto IL_02d4;
				case 15:
					flag = (fP) > (fP2);
					goto IL_043a;
				case 0:
					unit = (Unit)obj7;
					num = ((unit != null) ? 1 : 5);
					continue;
				case 12:
					Log.Info((string)(ZString.Format((string)(obj6), (ENumericId)(num7), (string)(obj5))));
					((FlowOutput)(self.outputFalse)).Call((flow));
					return;
				case 20:
					((FlowOutput)(self.outputFalse)).Call((flow));
					return;
				case 18:
					num = ((eNumericId == ((ValueInput<ENumericId>)(self.numericId)).value) ? 7 : 8);
					continue;
				case 10:
					flag = (fP) < (fP2);
					goto IL_043a;
				case 23:
				{
					TeamEntity obj8 = ((Entity)(((Node)(self)).GraphAgent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((((ValueInput<bool>)(self.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					num4 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Subtract((((ValueInput<int>)(self.slotIdx)).value), (1)));
					if (obj8 == null)
					{
						teamEntity = obj8;
						num = 2;
					}
					else
					{
						teamEntity = obj8;
						num = 13;
					}
					continue;
				}
				case 7:
					((FlowOutput)(self.outputTrue)).Call((flow));
					return;
				case 2:
					obj4 = null;
					goto IL_042c;
				case 4:
					num5 += 1;
					goto IL_0355;
				case 11:
				{
					ENumericId eNumericId4 = eNumericId2;
					Graph graph2 = ((Node)(self)).graph;
					if (graph2 == null)
					{
						graph = graph2;
						num3 = (int)eNumericId4;
						obj2 = "[GS_CheckAdvantageNumeric] 只支持破/防/专/闪四项Real值，传入非法id={0}，走False。Graph={1}";
						num = 6;
					}
					else
					{
						graph = graph2;
						num3 = (int)eNumericId4;
						obj2 = "[GS_CheckAdvantageNumeric] 只支持破/防/专/闪四项Real值，传入非法id={0}，走False。Graph={1}";
						num = 21;
					}
					continue;
				}
				case 5:
					((FlowOutput)(self.outputFalse)).Call((flow));
					return;
				case 9:
					eNumericId3 = fourNumericIds[num5];
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId3));
					num = ((!((ValueInput<bool>)(self.isLowest)).value) ? 15 : 10);
					continue;
				case 1:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent == null) ? 20 : 22);
					continue;
				case 22:
					eNumericId = fourNumericIds[ExprUtility.Multiply((-1691519837), (0))];
					fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId));
					num5 = 1;
					goto IL_0355;
				case 19:
					eNumericId2 = ((ValueInput<ENumericId>)(self.numericId)).value;
					num = ((Array.IndexOf(fourNumericIds, eNumericId2) >= 0) ? 23 : 11);
					continue;
				case 16:
					num = ((num5 < fourNumericIds.Length) ? 9 : 18);
					continue;
				case 13:
					obj4 = ((TeamEntity)(teamEntity)).GetMemberByIdx((num4));
					goto IL_042c;
				case 21:
					obj = obj2;
					num2 = num3;
					obj3 = graph.name;
					goto IL_03fe;
				case 8:
					{
						((FlowOutput)(self.outputFalse)).Call((flow));
						return;
					}
					IL_03fe:
					obj5 = obj3;
					num7 = num2;
					obj6 = obj;
					num = 12;
					continue;
					IL_02d4:
					num = 4;
					continue;
					IL_0355:
					num = 16;
					continue;
					IL_042c:
					obj7 = obj4;
					num = 0;
					continue;
					IL_043a:
					num6 = (flag ? 1 : 0);
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((135174022));
			goto IL_02e0;
		}

		static GS_CheckAdvantageNumericHandler()
		{
			ENumericId[] arr = new ENumericId[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.247CC386BDCC7EE6FEC513CF8CD9AF8B4F6BB7248CF33EC58C032D01266216CE), 16, 183, 1305185345);
			fourNumericIds = arr;
		}
	}
}

namespace VGame.UniScript.Impl
{
	public class TS_RandomClearCharacterTokenHandler : AFlowNodeHandler<TS_RandomClearCharacterToken>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_RandomClearCharacterToken self;

			internal ETokenType <RegisterPorts>b__0()
			{
				return self.selectedType;
			}

			internal int <RegisterPorts>b__1()
			{
				return self.clearedCount;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public BuffViewComponent buffView;

			internal bool <Exec>b__0(ETokenType t)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((BuffViewComponent)(buffView)).GetCharacterTokenHold((ETokenType)((int)t)) > 0;
				}
				TraceRt.E0((136407062));
				goto IL_0040;
			}
		}

		public override void RegisterPorts(TS_RandomClearCharacterToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00bc;
			IL_00bc:
			num = 4;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken2 = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken4;
				ValueInput<int> valueInput2;
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					tS_RandomClearCharacterToken4 = obj.self;
					valueInput2 = ((ValueInput<int>)(((FlowNode)(obj.self)).AddValueInput<int>((string)("消除数量"), (string)("clearNum")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_RandomClearCharacterToken2 = tS_RandomClearCharacterToken4;
						num = 0;
						continue;
					}
					goto IL_0180;
				case 0:
					tS_RandomClearCharacterToken4 = tS_RandomClearCharacterToken2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (0x1FD8B789 ^ 208545023));
					goto IL_0180;
				case 2:
					tS_RandomClearCharacterToken3 = tS_RandomClearCharacterToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (953415912 ^ 0x2545CF87));
					goto IL_019c;
				case 3:
					tS_RandomClearCharacterToken2.clearNum = valueInput;
					((FlowNode)(obj.self)).AddValueOutput((string)("选中Token类型"), (ValueHandler<ETokenType>)(new ValueHandler<ETokenType>(obj.<RegisterPorts>b__0)), (string)(""));
					((FlowNode)(obj.self)).AddValueOutput((string)("消除数量"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
					tS_RandomClearCharacterToken3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_RandomClearCharacterToken = tS_RandomClearCharacterToken3;
						num = 2;
						continue;
					}
					goto IL_019c;
				case 5:
					{
						tS_RandomClearCharacterToken.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0180:
					valueInput = valueInput2;
					tS_RandomClearCharacterToken2 = tS_RandomClearCharacterToken4;
					num = 3;
					continue;
					IL_019c:
					flowOutput = flowOutput2;
					tS_RandomClearCharacterToken = tS_RandomClearCharacterToken3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((18829598));
			goto IL_00bc;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0009;
			}
			goto IL_02b9;
			IL_02b9:
			num = 16;
			goto IL_0009;
			IL_0009:
			<>c__DisplayClass1_0 obj3 = default;
			object buffView = default;
			<>c__DisplayClass1_0 obj = default;
			<>c__DisplayClass1_0 obj7 = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken7 = default;
			int num7 = default;
			Unit unit = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken3 = default;
			int num3 = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken6 = default;
			int num6 = default;
			List<ETokenType> list = default;
			TS_RandomClearCharacterToken tS_RandomClearCharacterToken5 = default;
			int num5 = default;
			CCharacterStyle cCharacterStyle = default;
			List<ETokenType> list3 = default;
			object obj5 = default;
			while (true)
			{
				<>c__DisplayClass1_0 obj4;
				object obj2;
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken8;
				int num8;
				object obj8;
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken9;
				int num9;
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken2;
				int num2;
				TS_RandomClearCharacterToken tS_RandomClearCharacterToken4;
				int num4;
				switch (num)
				{
				case 1:
					obj3.buffView = (BuffViewComponent)buffView;
					if (obj.buffView != null)
					{
						num = 18;
						continue;
					}
					goto IL_02c5;
				case 19:
					obj4 = obj7;
					obj2 = null;
					goto IL_03c4;
				case 12:
					tS_RandomClearCharacterToken8 = tS_RandomClearCharacterToken7;
					num8 = TraceRt.WI((num7), (ExprUtility.Add((-1087524102), (1543263255))));
					goto IL_0398;
				case 21:
					obj8 = null;
					goto IL_040c;
				case 17:
				{
					tS_RandomClearCharacterToken7.clearedCount = num7;
					unit = ((ATargetScriptBase)(tS_RandomClearCharacterToken)).Owner<Unit>();
					<>c__DisplayClass1_0 obj6 = obj;
					if (unit == null)
					{
						obj7 = obj6;
						num = 19;
					}
					else
					{
						obj7 = obj6;
						num = 2;
					}
					continue;
				}
				case 4:
					tS_RandomClearCharacterToken3.selectedType = (ETokenType)num3;
					tS_RandomClearCharacterToken8 = tS_RandomClearCharacterToken;
					num8 = 0;
					if (TraceRt.On)
					{
						num7 = num8;
						tS_RandomClearCharacterToken7 = tS_RandomClearCharacterToken8;
						num = 12;
						continue;
					}
					goto IL_0398;
				case 15:
					tS_RandomClearCharacterToken9 = tS_RandomClearCharacterToken6;
					num9 = TraceRt.WI((num6), (2514236));
					goto IL_044a;
				case 13:
					if (list.Count > 0)
					{
						num = 11;
						continue;
					}
					goto IL_02c5;
				case 3:
					tS_RandomClearCharacterToken5.selectedType = (ETokenType)num5;
					tS_RandomClearCharacterToken9 = tS_RandomClearCharacterToken;
					num9 = ((BuffViewComponent)(obj.buffView)).ForceClearCharacterToken((ETokenType)((int)tS_RandomClearCharacterToken.selectedType), (((ValueInput<int>)(tS_RandomClearCharacterToken.clearNum)).value));
					if (TraceRt.On)
					{
						num6 = num9;
						tS_RandomClearCharacterToken6 = tS_RandomClearCharacterToken9;
						num = 15;
						continue;
					}
					goto IL_044a;
				case 18:
				{
					CCharacterStyle cCharacterStyle2 = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((Unit)(unit)).ConfigId), (((Unit)(unit)).Style));
					if (cCharacterStyle2 == null)
					{
						cCharacterStyle = cCharacterStyle2;
						num = 21;
					}
					else
					{
						cCharacterStyle = cCharacterStyle2;
						num = 6;
					}
					continue;
				}
				case 7:
					tS_RandomClearCharacterToken2 = tS_RandomClearCharacterToken3;
					num2 = TraceRt.WI((num3), (386734506));
					goto IL_0378;
				case 6:
				{
					List<ETokenType> list4 = ((CCharacterStyle)(cCharacterStyle)).StyleToken;
					if (list4 == null)
					{
						list3 = list4;
						num = 20;
					}
					else
					{
						list3 = list4;
						num = 14;
					}
					continue;
				}
				case 14:
					obj8 = ((IEnumerable<ETokenType>)(((IEnumerable<ETokenType>)(((IEnumerable<ETokenType>)(list3)).Distinct())).Where((Func<ETokenType, bool>)(new Func<ETokenType, bool>(obj.<Exec>b__0))))).ToList();
					goto IL_040c;
				case 11:
				{
					tS_RandomClearCharacterToken4 = tS_RandomClearCharacterToken;
					List<ETokenType> list2 = list;
					TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(tS_RandomClearCharacterToken)).rootGraph)).engine)).random;
					int count = list.Count;
					TraceRt.Rand((ExprUtility.Add((2134691730), (-1880060841))));
					num4 = (int)list2[((TSRandom)(tSRandom)).Choose((count))];
					if (TraceRt.On)
					{
						num5 = num4;
						tS_RandomClearCharacterToken5 = tS_RandomClearCharacterToken4;
						num = 10;
						continue;
					}
					goto IL_042a;
				}
				case 2:
					obj4 = obj7;
					obj2 = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					goto IL_03c4;
				case 20:
					obj8 = null;
					goto IL_040c;
				case 0:
					list = (List<ETokenType>)obj5;
					if (list != null)
					{
						num = 13;
						continue;
					}
					goto IL_02c5;
				case 5:
					tS_RandomClearCharacterToken6.clearedCount = num6;
					goto IL_02c5;
				case 10:
					tS_RandomClearCharacterToken4 = tS_RandomClearCharacterToken5;
					num4 = TraceRt.WI((num5), (1049075916 ^ 0x323A5A7F));
					goto IL_042a;
				case 16:
					obj = new <>c__DisplayClass1_0();
					tS_RandomClearCharacterToken = ((Flow*)((nint)(&f)))->node as TS_RandomClearCharacterToken;
					tS_RandomClearCharacterToken2 = tS_RandomClearCharacterToken;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						tS_RandomClearCharacterToken3 = tS_RandomClearCharacterToken2;
						num = 7;
						continue;
					}
					goto IL_0378;
				case 9:
					{
						((FlowOutput)(tS_RandomClearCharacterToken.output)).Call((f));
						return;
					}
					IL_03c4:
					buffView = obj2;
					obj3 = obj4;
					num = 1;
					continue;
					IL_042a:
					num5 = num4;
					tS_RandomClearCharacterToken5 = tS_RandomClearCharacterToken4;
					num = 3;
					continue;
					IL_02c5:
					num = 9;
					continue;
					IL_0378:
					num3 = num2;
					tS_RandomClearCharacterToken3 = tS_RandomClearCharacterToken2;
					num = 4;
					continue;
					IL_040c:
					obj5 = obj8;
					num = 0;
					continue;
					IL_0398:
					num7 = num8;
					tS_RandomClearCharacterToken7 = tS_RandomClearCharacterToken8;
					num = 17;
					continue;
					IL_044a:
					num6 = num9;
					tS_RandomClearCharacterToken6 = tS_RandomClearCharacterToken9;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((723848938), (888425035))));
			goto IL_02b9;
		}
	}
}

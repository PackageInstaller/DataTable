namespace VGame.UniScript.Impl
{
	public class TS_HealHpHandler : AFlowNodeHandler<TS_HealHp>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__0_0;

			internal unsafe void <RegisterPorts>b__0_0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 1;
				goto IL_0008;
				IL_0008:
				TS_HealHp tS_HealHp = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						tS_HealHp = ((Flow*)((nint)(&f)))->node as TS_HealHp;
						if (tS_HealHp != null)
						{
							goto IL_004d;
						}
						return;
					case 0:
						((Entity)(((ATargetScriptBase)(tS_HealHp)).Owner<Entity>())).HealHp((((ValueInput<FP>)(tS_HealHp.value)).value), (EValueAddType)((int)((ValueInput<EValueAddType>)(tS_HealHp.addType)).value), (((Node)(tS_HealHp)).graph));
						((FlowOutput)(tS_HealHp.output)).Call((f));
						return;
					}
					break;
					IL_004d:
					num = 0;
				}
				TraceRt.E0((89698925));
				goto IL_003b;
			}
		}

		public unsafe override void RegisterPorts(TS_HealHp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_00fd;
			IL_00fd:
			num = 1;
			goto IL_0008;
			IL_0008:
			TS_HealHp tS_HealHp7 = default;
			FlowOutput flowOutput = default;
			FlowHandler flowHandler = default;
			object obj = default;
			TS_HealHp tS_HealHp = default;
			TS_HealHp tS_HealHp4 = default;
			ValueInput<FP> valueInput3 = default;
			TS_HealHp tS_HealHp3 = default;
			ValueInput<EValueAddType> valueInput2 = default;
			while (true)
			{
				TS_HealHp tS_HealHp6;
				object obj2;
				FlowHandler flowHandler2;
				TS_HealHp tS_HealHp5;
				ValueInput<FP> valueInput4;
				TS_HealHp tS_HealHp8;
				FlowOutput flowOutput2;
				TS_HealHp tS_HealHp2;
				ValueInput<EValueAddType> valueInput;
				switch (num)
				{
				case 5:
					tS_HealHp7.output = flowOutput;
					tS_HealHp6 = self;
					obj2 = "In";
					flowHandler2 = <>c.<>9__0_0;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						tS_HealHp = tS_HealHp6;
						num = 8;
						continue;
					}
					goto IL_01d5;
				case 6:
					tS_HealHp5 = tS_HealHp4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (114091604));
					goto IL_0198;
				case 2:
					tS_HealHp4.value = valueInput3;
					tS_HealHp8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_HealHp7 = tS_HealHp8;
						num = 3;
						continue;
					}
					goto IL_01b5;
				case 3:
					tS_HealHp8 = tS_HealHp7;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (0x40465A6C ^ 1225322047));
					goto IL_01b5;
				case 4:
					tS_HealHp2 = tS_HealHp3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (427893701));
					goto IL_017d;
				case 7:
					tS_HealHp3.addType = valueInput2;
					tS_HealHp5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<FP>((string)("回复数值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						tS_HealHp4 = tS_HealHp5;
						num = 6;
						continue;
					}
					goto IL_0198;
				case 8:
					tS_HealHp6 = tS_HealHp;
					obj2 = obj;
					flowHandler2 = (<>c.<>9__0_0 = (Flow f) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 2;
							goto IL_0008;
						}
						goto IL_003b;
						IL_003b:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						TS_HealHp tS_HealHp9 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								tS_HealHp9 = ((Flow*)((nint)(&f)))->node as TS_HealHp;
								if (tS_HealHp9 != null)
								{
									goto IL_004d;
								}
								return;
							case 0:
								((Entity)(((ATargetScriptBase)(tS_HealHp9)).Owner<Entity>())).HealHp((((ValueInput<FP>)(tS_HealHp9.value)).value), (EValueAddType)((int)((ValueInput<EValueAddType>)(tS_HealHp9.addType)).value), (((Node)(tS_HealHp9)).graph));
								((FlowOutput)(tS_HealHp9.output)).Call((f));
								return;
							}
							break;
							IL_004d:
							num2 = 0;
						}
						TraceRt.E0((89698925));
						goto IL_003b;
					});
					goto IL_01d5;
				case 1:
					tS_HealHp2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<EValueAddType>((string)("回复类型"), (string)("addType"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_HealHp3 = tS_HealHp2;
						num = 4;
						continue;
					}
					goto IL_017d;
				case 0:
					{
						((FlowNode)(tS_HealHp)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
						return;
					}
					IL_0198:
					valueInput3 = valueInput4;
					tS_HealHp4 = tS_HealHp5;
					num = 2;
					continue;
					IL_017d:
					valueInput2 = valueInput;
					tS_HealHp3 = tS_HealHp2;
					num = 7;
					continue;
					IL_01d5:
					flowHandler = flowHandler2;
					obj = obj2;
					tS_HealHp = tS_HealHp6;
					num = 0;
					continue;
					IL_01b5:
					flowOutput = flowOutput2;
					tS_HealHp7 = tS_HealHp8;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((0x7DBE2D29 ^ 2058634303));
			goto IL_00fd;
		}
	}
}

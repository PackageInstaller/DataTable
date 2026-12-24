namespace VGame.UniScript.Impl
{
	public class GS_SkillThrowCheckHandler : AFlowNodeHandler<GS_SkillThrowCheck>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_SkillThrowCheck flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 13;
					goto IL_000b;
				}
				goto IL_014f;
				IL_014f:
				num = 3;
				goto IL_000b;
				IL_000b:
				Unit unit2 = default;
				TeamEntity teamEntity2 = default;
				TeamEntity teamEntity = default;
				Unit unit = default;
				object obj4 = default;
				object obj = default;
				while (true)
				{
					object obj3;
					object obj2;
					switch (num)
					{
					case 10:
					{
						TeamEntity obj6 = ((Entity)(unit2)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0) as TeamEntity;
						if (obj6 == null)
						{
							teamEntity2 = obj6;
							num = 4;
						}
						else
						{
							teamEntity2 = obj6;
							num = 2;
						}
						continue;
					}
					case 8:
						obj3 = null;
						goto IL_0276;
					case 2:
						obj2 = ((TeamEntity)(teamEntity2)).GetCurMainMember();
						goto IL_024f;
					case 7:
						num = ((!((ValueInput<bool>)(flowNode.checkEnemy)).value) ? 5 : 10);
						continue;
					case 3:
						unit2 = ((Node)(flowNode)).GraphAgent<Unit>();
						num = ((unit2 == null) ? 14 : 7);
						continue;
					case 5:
					{
						TeamEntity obj5 = ((Entity)(unit2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
						if (obj5 == null)
						{
							teamEntity = obj5;
							num = 8;
						}
						else
						{
							teamEntity = obj5;
							num = 12;
						}
						continue;
					}
					case 1:
						unit = (Unit)obj4;
						goto IL_0144;
					case 15:
						unit = (Unit)obj;
						goto IL_0144;
					case 0:
						((FlowOutput)(flowNode.outCanThrow)).Call((f));
						return;
					case 6:
						((FlowOutput)(flowNode.outCannotThrow)).Call((f));
						return;
					case 4:
						obj2 = null;
						goto IL_024f;
					case 14:
						((FlowOutput)(flowNode.outCanThrow)).Call((f));
						return;
					case 12:
						obj3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
						goto IL_0276;
					case 11:
						num = ((((Unit)(unit)).ConfigId != ExprUtility.Multiply((1294144595), (-1569982829))) ? 9 : 6);
						continue;
					case 9:
						{
							((FlowOutput)(flowNode.outCanThrow)).Call((f));
							return;
						}
						IL_024f:
						obj = obj2;
						num = 15;
						continue;
						IL_0144:
						num = ((unit == null) ? 0 : 11);
						continue;
						IL_0276:
						obj4 = obj3;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((218264846));
				goto IL_014f;
			}
		}

		private const int SpecialCharacterId = 90009001;

		public override void RegisterPorts(GS_SkillThrowCheck flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0079;
			IL_0079:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_SkillThrowCheck gS_SkillThrowCheck6 = default;
			FlowOutput flowOutput4 = default;
			GS_SkillThrowCheck gS_SkillThrowCheck = default;
			FlowOutput flowOutput = default;
			<>c__DisplayClass1_0 obj = default;
			GS_SkillThrowCheck gS_SkillThrowCheck3 = default;
			ValueInput<bool> valueInput2 = default;
			while (true)
			{
				GS_SkillThrowCheck gS_SkillThrowCheck5;
				FlowOutput flowOutput3;
				GS_SkillThrowCheck gS_SkillThrowCheck4;
				FlowOutput flowOutput2;
				GS_SkillThrowCheck gS_SkillThrowCheck2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 3:
					gS_SkillThrowCheck5 = gS_SkillThrowCheck6;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (17847773));
					goto IL_0180;
				case 5:
					gS_SkillThrowCheck4 = gS_SkillThrowCheck;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (16204265));
					goto IL_019e;
				case 2:
					gS_SkillThrowCheck6.outCanThrow = flowOutput4;
					gS_SkillThrowCheck4 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("不可被投技"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillThrowCheck = gS_SkillThrowCheck4;
						num = 5;
						continue;
					}
					goto IL_019e;
				case 1:
					gS_SkillThrowCheck3.checkEnemy = valueInput2;
					gS_SkillThrowCheck5 = obj.flowNode;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("可被投技"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_SkillThrowCheck6 = gS_SkillThrowCheck5;
						num = 3;
						continue;
					}
					goto IL_0180;
				case 0:
					gS_SkillThrowCheck2 = gS_SkillThrowCheck3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (240614594));
					goto IL_0164;
				case 7:
					obj = new <>c__DisplayClass1_0();
					obj.flowNode = flowNode;
					gS_SkillThrowCheck2 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("检测敌方"), (string)("检测敌方"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SkillThrowCheck3 = gS_SkillThrowCheck2;
						num = 0;
						continue;
					}
					goto IL_0164;
				case 4:
					{
						gS_SkillThrowCheck.outCannotThrow = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_019e:
					flowOutput = flowOutput2;
					gS_SkillThrowCheck = gS_SkillThrowCheck4;
					num = 4;
					continue;
					IL_0164:
					valueInput2 = valueInput;
					gS_SkillThrowCheck3 = gS_SkillThrowCheck2;
					num = 1;
					continue;
					IL_0180:
					flowOutput4 = flowOutput3;
					gS_SkillThrowCheck6 = gS_SkillThrowCheck5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((446782822));
			goto IL_0079;
		}
	}
}

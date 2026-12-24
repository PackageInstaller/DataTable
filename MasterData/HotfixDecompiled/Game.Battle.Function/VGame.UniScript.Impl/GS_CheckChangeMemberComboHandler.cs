namespace VGame.UniScript.Impl
{
	public class GS_CheckChangeMemberComboHandler : AFlowNodeHandler<GS_CheckChangeMemberCombo>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_CheckChangeMemberCombo self;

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
					return GS_CheckChangeMemberComboHandler.GetResult((GS_CheckChangeMemberCombo)(self));
				}
				TraceRt.E0((57897087));
				goto IL_0021;
			}
		}

		public override void RegisterPorts(GS_CheckChangeMemberCombo self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<List<int>> valueInput = default;
			GS_CheckChangeMemberCombo gS_CheckChangeMemberCombo = default;
			while (true)
			{
				GS_CheckChangeMemberCombo gS_CheckChangeMemberCombo2;
				ValueInput<List<int>> valueInput2;
				switch (num)
				{
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_CheckChangeMemberCombo2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<List<int>>((string)("ChrList"), (string)("ChrList"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_CheckChangeMemberCombo = gS_CheckChangeMemberCombo2;
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 2:
					gS_CheckChangeMemberCombo2 = gS_CheckChangeMemberCombo;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (347374456));
					goto IL_00ab;
				case 3:
					{
						gS_CheckChangeMemberCombo.chrList = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Result"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00ab:
					valueInput = valueInput2;
					gS_CheckChangeMemberCombo = gS_CheckChangeMemberCombo2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((367549484));
			goto IL_0023;
		}

		private static bool GetResult(GS_CheckChangeMemberCombo self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0107;
			IL_0107:
			num = 5;
			goto IL_000c;
			IL_000c:
			Entity entity2 = default;
			Unit unit3 = default;
			List<int> list = default;
			Unit unit4 = default;
			TeamEntity teamEntity = default;
			int item = default;
			int num5 = default;
			int item2 = default;
			Unit unit6 = default;
			int num4 = default;
			Unit unit = default;
			object obj2 = default;
			while (true)
			{
				Unit unit2;
				int num3;
				object obj;
				int num2;
				switch (num)
				{
				case 10:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 16;
					}
					else
					{
						entity2 = entity;
						num = 11;
					}
					continue;
				}
				case 1:
					unit2 = unit3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_025a;
				case 11:
					obj = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0230;
				case 5:
					list = ((ValueInput<List<int>>)(self.chrList)).value;
					num = ((list == null) ? 8 : 10);
					continue;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 15:
				{
					unit4 = ((TeamEntity)(teamEntity)).changeSkillOldMember;
					Unit unit7 = ((TeamEntity)(teamEntity)).changeSkillNewMember;
					if (unit4 == null)
					{
						unit3 = unit7;
						num = 1;
					}
					else
					{
						unit3 = unit7;
						num = 6;
					}
					continue;
				}
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0286;
				case 4:
					item = num5;
					num = ((!list.Contains(item2)) ? 14 : 3);
					continue;
				case 7:
				{
					Unit unit5 = unit6;
					item2 = num4;
					if (unit5 == null)
					{
						unit = unit5;
						num = 2;
					}
					else
					{
						unit = unit5;
						num = 13;
					}
					continue;
				}
				case 6:
					unit2 = unit3;
					num3 = ((Unit)(unit4)).ConfigId;
					goto IL_025a;
				case 0:
					teamEntity = obj2 as TeamEntity;
					num = ((teamEntity == null) ? 12 : 15);
					continue;
				case 3:
					return list.Contains(item);
				case 13:
					num2 = ((Unit)(unit)).ConfigId;
					goto IL_0286;
				case 16:
					obj = null;
					goto IL_0230;
				case 14:
					{
						return (byte)(0) != 0;
					}
					IL_025a:
					num4 = num3;
					unit6 = unit2;
					num = 7;
					continue;
					IL_0286:
					num5 = num2;
					num = 4;
					continue;
					IL_0230:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((0x7FCD375F ^ 2046774627));
			goto IL_0107;
		}
	}
}

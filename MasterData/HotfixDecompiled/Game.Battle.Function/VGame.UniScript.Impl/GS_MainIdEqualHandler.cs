namespace VGame.UniScript.Impl
{
	public class GS_MainIdEqualHandler : AFlowNodeHandler<GS_MainIdEqual>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_MainIdEqual self;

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
					return GS_MainIdEqualHandler.GetResult((GS_MainIdEqual)(self));
				}
				TraceRt.E0((415541299));
				goto IL_0021;
			}
		}

		public override void RegisterPorts(GS_MainIdEqual self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00d6;
			IL_00d6:
			num = 6;
			goto IL_0008;
			IL_0008:
			GS_MainIdEqual gS_MainIdEqual2 = default;
			FlowOutput flowOutput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput = default;
			GS_MainIdEqual gS_MainIdEqual4 = default;
			GS_MainIdEqual gS_MainIdEqual = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_MainIdEqual gS_MainIdEqual6;
				FlowOutput flowOutput4;
				GS_MainIdEqual gS_MainIdEqual5;
				ValueInput<int> valueInput2;
				GS_MainIdEqual gS_MainIdEqual3;
				FlowOutput flowOutput3;
				switch (num)
				{
				case 3:
					gS_MainIdEqual6 = gS_MainIdEqual2;
					flowOutput4 = flowOutput2;
					TraceRt.WO((flowOutput4), (18311421));
					goto IL_0180;
				case 6:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_MainIdEqual5 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("Id"), (string)("Id"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_MainIdEqual4 = gS_MainIdEqual5;
						num = 0;
						continue;
					}
					goto IL_0164;
				case 1:
					gS_MainIdEqual4.id = valueInput;
					gS_MainIdEqual6 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						gS_MainIdEqual2 = gS_MainIdEqual6;
						num = 3;
						continue;
					}
					goto IL_0180;
				case 4:
					gS_MainIdEqual3 = gS_MainIdEqual;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (519625745));
					goto IL_019e;
				case 0:
					gS_MainIdEqual5 = gS_MainIdEqual4;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (321428293));
					goto IL_0164;
				case 7:
					gS_MainIdEqual2.outTrue = flowOutput2;
					gS_MainIdEqual3 = obj.self;
					flowOutput3 = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						gS_MainIdEqual = gS_MainIdEqual3;
						num = 4;
						continue;
					}
					goto IL_019e;
				case 2:
					{
						gS_MainIdEqual.outFalse = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Value"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0164:
					valueInput = valueInput2;
					gS_MainIdEqual4 = gS_MainIdEqual5;
					num = 1;
					continue;
					IL_019e:
					flowOutput = flowOutput3;
					gS_MainIdEqual = gS_MainIdEqual3;
					num = 2;
					continue;
					IL_0180:
					flowOutput2 = flowOutput4;
					gS_MainIdEqual2 = gS_MainIdEqual6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((383048894));
			goto IL_00d6;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_MainIdEqual gS_MainIdEqual = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FlowOutput)(gS_MainIdEqual.outTrue)).Call((f));
					return;
				case 1:
					gS_MainIdEqual = ((Flow*)((nint)(&f)))->node as GS_MainIdEqual;
					num = ((!GS_MainIdEqualHandler.GetResult((GS_MainIdEqual)(gS_MainIdEqual))) ? 3 : 0);
					continue;
				case 3:
					((FlowOutput)(gS_MainIdEqual.outFalse)).Call((f));
					return;
				}
				break;
			}
			TraceRt.E0((528399058));
			goto IL_005c;
		}

		private static bool GetResult(GS_MainIdEqual self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00e6;
			IL_00e6:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			object obj2 = default;
			Entity entity = default;
			while (true)
			{
				object obj5;
				object obj;
				switch (num)
				{
				case 4:
				{
					TeamEntity obj3 = obj4 as TeamEntity;
					if (obj3 == null)
					{
						teamEntity = obj3;
						num = 2;
					}
					else
					{
						teamEntity = obj3;
						num = 8;
					}
					continue;
				}
				case 9:
					unit = (Unit)obj2;
					num = ((unit != null) ? 3 : 6);
					continue;
				case 3:
					return ((Unit)(unit)).ConfigId == ((ValueInput<int>)(self.id)).value;
				case 2:
					obj5 = null;
					goto IL_0152;
				case 5:
					obj = null;
					goto IL_012c;
				case 8:
					obj5 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_0152;
				case 1:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 5;
					}
					else
					{
						entity = entity2;
						num = 7;
					}
					continue;
				}
				case 7:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_012c;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_012c:
					obj4 = obj;
					num = 4;
					continue;
					IL_0152:
					obj2 = obj5;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1520962807), (-805768250))));
			goto IL_00e6;
		}
	}
}

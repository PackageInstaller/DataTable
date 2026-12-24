namespace VGame.UniScript.Impl
{
	public class GS_RecoverManaHandler : AFlowNodeHandler<GS_RecoverMana>
	{
		public override void RegisterPorts(GS_RecoverMana self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_006e;
			IL_006e:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_RecoverMana gS_RecoverMana9 = default;
			ValueInput<bool> valueInput7 = default;
			GS_RecoverMana gS_RecoverMana = default;
			FlowOutput flowOutput = default;
			GS_RecoverMana gS_RecoverMana2 = default;
			ValueInput<Entity> valueInput = default;
			GS_RecoverMana gS_RecoverMana7 = default;
			ValueInput<bool> valueInput6 = default;
			GS_RecoverMana gS_RecoverMana4 = default;
			ValueInput<FP> valueInput3 = default;
			while (true)
			{
				GS_RecoverMana gS_RecoverMana10;
				ValueInput<bool> valueInput8;
				GS_RecoverMana gS_RecoverMana8;
				FlowOutput flowOutput2;
				GS_RecoverMana gS_RecoverMana5;
				ValueInput<Entity> valueInput4;
				GS_RecoverMana gS_RecoverMana3;
				ValueInput<FP> valueInput2;
				GS_RecoverMana gS_RecoverMana6;
				ValueInput<bool> valueInput5;
				switch (num)
				{
				case 5:
					gS_RecoverMana10 = gS_RecoverMana9;
					valueInput8 = valueInput7;
					TraceRt.WO((valueInput8), (ExprUtility.Multiply((-1888044799), (-120172754))));
					goto IL_0249;
				case 9:
					gS_RecoverMana8 = gS_RecoverMana;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Add((691837348), (-369221593))));
					goto IL_0267;
				case 1:
					gS_RecoverMana5 = gS_RecoverMana2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (406466449));
					goto IL_01f3;
				case 4:
					gS_RecoverMana7.slot2 = valueInput6;
					gS_RecoverMana10 = self;
					valueInput8 = ((FlowNode)(self)).AddValueInput<bool>((string)("3号位"), (string)("3号位"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput8;
						gS_RecoverMana9 = gS_RecoverMana10;
						num = 5;
						continue;
					}
					goto IL_0249;
				case 3:
					gS_RecoverMana5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<Entity>((string)("回复目标"), (string)("回复目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_RecoverMana2 = gS_RecoverMana5;
						num = 1;
						continue;
					}
					goto IL_01f3;
				case 0:
					gS_RecoverMana9.slot3 = valueInput7;
					gS_RecoverMana8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_RecoverMana = gS_RecoverMana8;
						num = 9;
						continue;
					}
					goto IL_0267;
				case 2:
					gS_RecoverMana3 = gS_RecoverMana4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (234756444));
					goto IL_020e;
				case 8:
					gS_RecoverMana4.recoverValue = valueInput3;
					gS_RecoverMana6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<bool>((string)("2号位"), (string)("2号位"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_RecoverMana7 = gS_RecoverMana6;
						num = 7;
						continue;
					}
					goto IL_022b;
				case 7:
					gS_RecoverMana6 = gS_RecoverMana7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (361978892));
					goto IL_022b;
				case 10:
					gS_RecoverMana2.recoverTarget = valueInput;
					gS_RecoverMana3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("回复数值"), (string)("回复数值"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_RecoverMana4 = gS_RecoverMana3;
						num = 2;
						continue;
					}
					goto IL_020e;
				case 11:
					{
						gS_RecoverMana.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01f3:
					valueInput = valueInput4;
					gS_RecoverMana2 = gS_RecoverMana5;
					num = 10;
					continue;
					IL_022b:
					valueInput6 = valueInput5;
					gS_RecoverMana7 = gS_RecoverMana6;
					num = 4;
					continue;
					IL_020e:
					valueInput3 = valueInput2;
					gS_RecoverMana4 = gS_RecoverMana3;
					num = 8;
					continue;
					IL_0267:
					flowOutput = flowOutput2;
					gS_RecoverMana = gS_RecoverMana8;
					num = 11;
					continue;
					IL_0249:
					valueInput7 = valueInput8;
					gS_RecoverMana9 = gS_RecoverMana10;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((300191382));
			goto IL_006e;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0063;
			IL_0063:
			num = 4;
			goto IL_000c;
			IL_000c:
			object obj6 = default;
			FP fP = default;
			GS_RecoverMana gS_RecoverMana = default;
			Entity entity5 = default;
			int num7 = default;
			Entity entity4 = default;
			int num9 = default;
			Entity entity3 = default;
			bool flag2 = default;
			int num3 = default;
			object obj4 = default;
			TeamEntity teamEntity = default;
			int num5 = default;
			object obj2 = default;
			bool flag = default;
			while (true)
			{
				int num6;
				object obj3;
				int num2;
				Entity entity;
				object obj5;
				object obj;
				switch (num)
				{
				case 3:
					GS_RecoverManaHandler.RecoverMana((Unit)(obj6), (fP), (GS_RecoverMana)(gS_RecoverMana));
					goto IL_0174;
				case 0:
					GS_RecoverManaHandler.RecoverMana((Unit)(entity5 as Unit), (fP), (GS_RecoverMana)(gS_RecoverMana));
					goto IL_0225;
				case 10:
					num6 = num7;
					obj3 = ((Entity)(entity4)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_027d;
				case 6:
				{
					int num8 = num9;
					Entity entity2 = entity3;
					if (entity2 == null)
					{
						entity4 = entity2;
						num7 = num8;
						num = 12;
					}
					else
					{
						entity4 = entity2;
						num7 = num8;
						num = 10;
					}
					continue;
				}
				case 12:
					num6 = num7;
					obj3 = null;
					goto IL_027d;
				case 4:
				{
					gS_RecoverMana = ((Flow*)((nint)(&f)))->node as GS_RecoverMana;
					entity5 = ((ValueInput<Entity>)(gS_RecoverMana.recoverTarget)).value;
					fP = ((ValueInput<FP>)(gS_RecoverMana.recoverValue)).value;
					bool flag3 = ((ValueInput<bool>)(gS_RecoverMana.slot2)).value;
					flag2 = ((ValueInput<bool>)(gS_RecoverMana.slot3)).value;
					if (entity5 != null)
					{
						num3 = (flag3 ? 1 : 0);
						num = 8;
					}
					else
					{
						num3 = (flag3 ? 1 : 0);
						num = 7;
					}
					continue;
				}
				case 13:
					GS_RecoverManaHandler.RecoverMana((Unit)(obj4), (fP), (GS_RecoverMana)(gS_RecoverMana));
					goto IL_01d4;
				case 8:
					num2 = num3;
					entity = entity5;
					goto IL_024d;
				case 2:
					obj5 = ((TeamEntity)(teamEntity)).GetMemberByIdx((2));
					goto IL_029b;
				case 1:
				{
					int num4 = num5;
					teamEntity = obj2 as TeamEntity;
					flag = (byte)((uint)num4 | (flag2 ? 1u : 0u)) != 0;
					if (num4 == 0)
					{
						goto IL_01d4;
					}
					if (teamEntity != null)
					{
						num = 11;
						continue;
					}
					obj = null;
					goto IL_028d;
				}
				case 11:
					obj = ((TeamEntity)(teamEntity)).GetMemberByIdx((1));
					goto IL_028d;
				case 7:
					num2 = num3;
					entity = ((Node)(gS_RecoverMana)).GraphAgent<Entity>();
					goto IL_024d;
				case 5:
					{
						((FlowOutput)(gS_RecoverMana.output)).Call((f));
						return;
					}
					IL_028d:
					obj4 = obj;
					num = 13;
					continue;
					IL_0174:
					if (!flag)
					{
						num = 0;
						continue;
					}
					goto IL_0225;
					IL_024d:
					entity3 = entity;
					num9 = num2;
					num = 6;
					continue;
					IL_01d4:
					if (!flag2)
					{
						goto IL_0174;
					}
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					obj5 = null;
					goto IL_029b;
					IL_0225:
					num = 5;
					continue;
					IL_029b:
					obj6 = obj5;
					num = 3;
					continue;
					IL_027d:
					obj2 = obj3;
					num5 = num6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((112080133));
			goto IL_0063;
		}

		private static void RecoverMana(Unit target, FP value, GS_RecoverMana self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (target != null)
					{
						goto IL_0036;
					}
					return;
				case 1:
					((Unit)(target)).RecoverMana((value));
					return;
				}
				break;
				IL_0036:
				num = 1;
			}
			int num2 = ExprUtility.Multiply((-1168977055), (-984663730));
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0025;
		}
	}
}

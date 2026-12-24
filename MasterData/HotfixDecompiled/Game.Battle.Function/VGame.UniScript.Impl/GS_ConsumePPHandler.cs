namespace VGame.UniScript.Impl
{
	public class GS_ConsumePPHandler : AFlowNodeHandler<GS_ConsumePP>
	{
		public override void RegisterPorts(GS_ConsumePP self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_003b;
			IL_003b:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_ConsumePP gS_ConsumePP = default;
			FlowOutput flowOutput = default;
			GS_ConsumePP gS_ConsumePP7 = default;
			ValueInput<Entity> valueInput6 = default;
			GS_ConsumePP gS_ConsumePP5 = default;
			ValueInput<FP> valueInput4 = default;
			ValueInput<bool> valueInput2 = default;
			GS_ConsumePP gS_ConsumePP3 = default;
			while (true)
			{
				GS_ConsumePP gS_ConsumePP8;
				FlowOutput flowOutput2;
				GS_ConsumePP gS_ConsumePP6;
				ValueInput<Entity> valueInput5;
				GS_ConsumePP gS_ConsumePP4;
				ValueInput<FP> valueInput3;
				GS_ConsumePP gS_ConsumePP2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 3:
					gS_ConsumePP8 = gS_ConsumePP;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (472839175));
					goto IL_01f7;
				case 5:
					gS_ConsumePP6 = gS_ConsumePP7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (ExprUtility.Multiply((1141186147), (-407565248))));
					goto IL_01a1;
				case 7:
					gS_ConsumePP4 = gS_ConsumePP5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (515311086));
					goto IL_01d9;
				case 9:
					gS_ConsumePP5.consumeValue = valueInput4;
					gS_ConsumePP8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ConsumePP = gS_ConsumePP8;
						num = 3;
						continue;
					}
					goto IL_01f7;
				case 8:
					gS_ConsumePP7.consumeTarget = valueInput6;
					gS_ConsumePP2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<bool>((string)("消耗敌人"), (string)("消耗敌人"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ConsumePP3 = gS_ConsumePP2;
						num = 0;
						continue;
					}
					goto IL_01bc;
				case 2:
					gS_ConsumePP6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<Entity>((string)("消耗目标"), (string)("消耗目标"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_ConsumePP7 = gS_ConsumePP6;
						num = 5;
						continue;
					}
					goto IL_01a1;
				case 4:
					gS_ConsumePP3.consumeEnemy = valueInput2;
					gS_ConsumePP4 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<FP>((string)("消耗数值"), (string)("消耗数值"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_ConsumePP5 = gS_ConsumePP4;
						num = 7;
						continue;
					}
					goto IL_01d9;
				case 0:
					gS_ConsumePP2 = gS_ConsumePP3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (3371594));
					goto IL_01bc;
				case 6:
					{
						gS_ConsumePP.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01a1:
					valueInput6 = valueInput5;
					gS_ConsumePP7 = gS_ConsumePP6;
					num = 8;
					continue;
					IL_01bc:
					valueInput2 = valueInput;
					gS_ConsumePP3 = gS_ConsumePP2;
					num = 4;
					continue;
					IL_01f7:
					flowOutput = flowOutput2;
					gS_ConsumePP = gS_ConsumePP8;
					num = 6;
					continue;
					IL_01d9:
					valueInput4 = valueInput3;
					gS_ConsumePP5 = gS_ConsumePP4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1763639413), (1979538455))));
			goto IL_003b;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_0157;
			IL_0157:
			num = 4;
			goto IL_0009;
			IL_0009:
			Entity entity = default;
			TeamEntity teamEntity2 = default;
			GS_ConsumePP gS_ConsumePP = default;
			bool flag = default;
			FP fP = default;
			Entity entity2 = default;
			TeamEntity teamEntity = default;
			object obj3 = default;
			Entity entity3 = default;
			while (true)
			{
				object obj;
				Entity entity4;
				object obj2;
				switch (num)
				{
				case 5:
					obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity2 = (TeamEntity)obj;
						num = 3;
						continue;
					}
					goto IL_0212;
				case 4:
				{
					gS_ConsumePP = ((Flow*)((nint)(&f)))->node as GS_ConsumePP;
					Entity entity5 = ((ValueInput<Entity>)(gS_ConsumePP.consumeTarget)).value;
					flag = ((ValueInput<bool>)(gS_ConsumePP.consumeEnemy)).value;
					fP = ((ValueInput<FP>)(gS_ConsumePP.consumeValue)).value;
					if (entity5 != null)
					{
						entity4 = entity5;
						goto IL_01e8;
					}
					num = 2;
					continue;
				}
				case 7:
					obj2 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_01f6;
				case 8:
				{
					Unit unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					((TeamEntity)(teamEntity)).DefaultUsePP((Unit)(unit), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (fP));
					goto IL_0191;
				}
				case 0:
					entity = (Entity)obj3;
					goto IL_014e;
				case 2:
					entity4 = ((Node)(gS_ConsumePP)).GraphAgent<Entity>();
					goto IL_01e8;
				case 6:
					entity2 = entity3;
					if (flag)
					{
						if (entity2 != null)
						{
							num = 7;
							continue;
						}
						obj2 = null;
						goto IL_01f6;
					}
					entity = entity2;
					goto IL_014e;
				case 9:
					teamEntity = teamEntity2;
					if (teamEntity != null)
					{
						num = 8;
						continue;
					}
					goto IL_0191;
				case 3:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					goto IL_0212;
				case 1:
					{
						((FlowOutput)(gS_ConsumePP.output)).Call((f));
						return;
					}
					IL_01f6:
					obj3 = obj2;
					num = 0;
					continue;
					IL_01e8:
					entity3 = entity4;
					num = 6;
					continue;
					IL_014e:
					if (entity != null)
					{
						num = 5;
						continue;
					}
					goto IL_0191;
					IL_0212:
					teamEntity2 = (TeamEntity)obj;
					num = 9;
					continue;
					IL_0191:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((536126304));
			goto IL_0157;
		}
	}
}

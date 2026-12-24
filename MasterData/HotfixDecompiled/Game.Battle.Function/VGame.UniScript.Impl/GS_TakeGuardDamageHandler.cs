namespace VGame.UniScript.Impl
{
	public class GS_TakeGuardDamageHandler : AFlowNodeHandler<GS_TakeGuardDamage>
	{
		public override void RegisterPorts(GS_TakeGuardDamage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00b3;
			IL_00b3:
			num = 5;
			goto IL_000b;
			IL_000b:
			ValueInput<Entity> valueInput3 = default;
			GS_TakeGuardDamage gS_TakeGuardDamage5 = default;
			ValueInput<FP> valueInput = default;
			GS_TakeGuardDamage gS_TakeGuardDamage3 = default;
			FlowOutput flowOutput = default;
			GS_TakeGuardDamage gS_TakeGuardDamage = default;
			while (true)
			{
				GS_TakeGuardDamage gS_TakeGuardDamage4;
				ValueInput<Entity> valueInput2;
				GS_TakeGuardDamage gS_TakeGuardDamage6;
				ValueInput<FP> valueInput4;
				GS_TakeGuardDamage gS_TakeGuardDamage2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 5:
					gS_TakeGuardDamage4 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<Entity>((string)("目标"), (string)("目标"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_TakeGuardDamage5 = gS_TakeGuardDamage4;
						num = 0;
						continue;
					}
					goto IL_0140;
				case 1:
					gS_TakeGuardDamage5.target = valueInput3;
					gS_TakeGuardDamage6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<FP>((string)("伤害值"), (string)("伤害值"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_TakeGuardDamage3 = gS_TakeGuardDamage6;
						num = 4;
						continue;
					}
					goto IL_015b;
				case 0:
					gS_TakeGuardDamage4 = gS_TakeGuardDamage5;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (8475273));
					goto IL_0140;
				case 4:
					gS_TakeGuardDamage6 = gS_TakeGuardDamage3;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (189738417));
					goto IL_015b;
				case 2:
					gS_TakeGuardDamage3.damageValue = valueInput;
					gS_TakeGuardDamage2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_TakeGuardDamage = gS_TakeGuardDamage2;
						num = 6;
						continue;
					}
					goto IL_0178;
				case 6:
					gS_TakeGuardDamage2 = gS_TakeGuardDamage;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((261540277), (327903279))));
					goto IL_0178;
				case 3:
					{
						gS_TakeGuardDamage.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0178:
					flowOutput = flowOutput2;
					gS_TakeGuardDamage = gS_TakeGuardDamage2;
					num = 3;
					continue;
					IL_0140:
					valueInput3 = valueInput2;
					gS_TakeGuardDamage5 = gS_TakeGuardDamage4;
					num = 1;
					continue;
					IL_015b:
					valueInput = valueInput4;
					gS_TakeGuardDamage3 = gS_TakeGuardDamage6;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((241430542));
			goto IL_00b3;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00a0;
			IL_00a0:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_TakeGuardDamage gS_TakeGuardDamage = default;
			FP fP = default;
			Entity entity = default;
			while (true)
			{
				Entity entity2;
				switch (num)
				{
				case 0:
				{
					gS_TakeGuardDamage = ((Flow*)((nint)(&f)))->node as GS_TakeGuardDamage;
					Entity entity3 = ((ValueInput<Entity>)(gS_TakeGuardDamage.target)).value;
					fP = ((ValueInput<FP>)(gS_TakeGuardDamage.damageValue)).value;
					if (entity3 == null)
					{
						num = 2;
						continue;
					}
					entity2 = entity3;
					goto IL_00ab;
				}
				case 2:
					entity2 = ((Node)(gS_TakeGuardDamage)).GraphAgent<Entity>();
					goto IL_00ab;
				case 1:
					{
						DamageSystem.TakeGuardDamage((Entity)(entity), (fP), (((Node)(gS_TakeGuardDamage)).rootGraph));
						((FlowOutput)(gS_TakeGuardDamage.output)).Call((f));
						return;
					}
					IL_00ab:
					entity = entity2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((321889683));
			goto IL_00a0;
		}
	}
}

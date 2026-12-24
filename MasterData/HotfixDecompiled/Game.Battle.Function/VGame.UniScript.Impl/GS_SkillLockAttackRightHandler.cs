namespace VGame.UniScript.Impl
{
	public class GS_SkillLockAttackRightHandler : AFlowNodeHandler<GS_SkillLockAttackRight>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillLockAttackRight flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000b;
				}
				goto IL_00a9;
				IL_00a9:
				num = 9;
				goto IL_000b;
				IL_000b:
				Unit unit2 = default;
				Unit unit5 = default;
				FP fP = default;
				FP fP3 = default;
				Unit unit3 = default;
				NumericComponent numericComponent = default;
				while (true)
				{
					Unit unit;
					FP fP2;
					switch (num)
					{
					case 1:
					{
						Unit unit6 = ((Node)(flowNode)).GraphAgent<Unit>();
						if (!((ValueInput<bool>)(flowNode.continuousAttack)).value)
						{
							unit2 = unit6;
							num = 3;
						}
						else
						{
							unit2 = unit6;
							num = 7;
						}
						continue;
					}
					case 0:
					{
						Unit unit4 = unit5;
						fP = fP3;
						if (unit4 == null)
						{
							unit3 = unit4;
							num = 5;
						}
						else
						{
							unit3 = unit4;
							num = 10;
						}
						continue;
					}
					case 2:
					case 5:
						num = 8;
						continue;
					case 3:
						unit = unit2;
						fP2 = FP.Zero;
						goto IL_0146;
					case 9:
						if (((ValueInput<IUniAgent>)(flowNode.lockTarget)).value == null)
						{
							num = 1;
							continue;
						}
						goto case 2;
					case 10:
					{
						NumericComponent numericComponent2 = ((Entity)(unit3)).GetComponent<NumericComponent>();
						if (numericComponent2 == null)
						{
							numericComponent = numericComponent2;
							num = 2;
						}
						else
						{
							numericComponent = numericComponent2;
							num = 6;
						}
						continue;
					}
					case 7:
						unit = unit2;
						fP2 = FP.One;
						goto IL_0146;
					case 6:
						((NumericComponent)(numericComponent)).Set((ENumericId)(177), (fP));
						goto case 2;
					case 8:
						{
							((FlowOutput)(flowNode.outFlow)).Call((f));
							return;
						}
						IL_0146:
						fP3 = fP2;
						unit5 = unit;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((445191066));
				goto IL_00a9;
			}
		}

		public override void RegisterPorts(GS_SkillLockAttackRight flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00ed;
			IL_00ed:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_SkillLockAttackRight gS_SkillLockAttackRight4 = default;
			ValueInput<IUniAgent> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput = default;
			GS_SkillLockAttackRight gS_SkillLockAttackRight2 = default;
			GS_SkillLockAttackRight gS_SkillLockAttackRight = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_SkillLockAttackRight gS_SkillLockAttackRight5;
				ValueInput<bool> valueInput3;
				GS_SkillLockAttackRight gS_SkillLockAttackRight6;
				ValueInput<IUniAgent> valueInput4;
				GS_SkillLockAttackRight gS_SkillLockAttackRight3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 7:
					gS_SkillLockAttackRight4.lockTarget = valueInput2;
					gS_SkillLockAttackRight5 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("持续攻击"), (string)("持续攻击"));
					if (TraceRt.On)
					{
						valueInput = valueInput3;
						gS_SkillLockAttackRight2 = gS_SkillLockAttackRight5;
						num = 6;
						continue;
					}
					goto IL_0195;
				case 6:
					gS_SkillLockAttackRight5 = gS_SkillLockAttackRight2;
					valueInput3 = valueInput;
					TraceRt.WO((valueInput3), (258687253));
					goto IL_0195;
				case 0:
					gS_SkillLockAttackRight6 = gS_SkillLockAttackRight4;
					valueInput4 = valueInput2;
					TraceRt.WO((valueInput4), (220868183));
					goto IL_0179;
				case 2:
					gS_SkillLockAttackRight3 = gS_SkillLockAttackRight;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((-523221688), (-201290105))));
					goto IL_01b3;
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillLockAttackRight6 = obj.flowNode;
					valueInput4 = ((FlowNode)(obj.flowNode)).AddValueInput<IUniAgent>((string)("锁定目标"), (string)("锁定目标"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput4;
						gS_SkillLockAttackRight4 = gS_SkillLockAttackRight6;
						num = 0;
						continue;
					}
					goto IL_0179;
				case 4:
					gS_SkillLockAttackRight2.continuousAttack = valueInput;
					gS_SkillLockAttackRight3 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillLockAttackRight = gS_SkillLockAttackRight3;
						num = 2;
						continue;
					}
					goto IL_01b3;
				case 3:
					{
						gS_SkillLockAttackRight.outFlow = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0195:
					valueInput = valueInput3;
					gS_SkillLockAttackRight2 = gS_SkillLockAttackRight5;
					num = 4;
					continue;
					IL_01b3:
					flowOutput = flowOutput2;
					gS_SkillLockAttackRight = gS_SkillLockAttackRight3;
					num = 3;
					continue;
					IL_0179:
					valueInput2 = valueInput4;
					gS_SkillLockAttackRight4 = gS_SkillLockAttackRight6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1621025765), (1784018760))));
			goto IL_00ed;
		}
	}
}

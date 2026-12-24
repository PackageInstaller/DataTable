namespace VGame.UniScript.Impl
{
	public class GS_SelectDodgeHandler : AFlowNodeHandler<GS_SelectDodge>
	{
		public override void RegisterPorts(GS_SelectDodge flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				ValueInput<List<EDodgeType>> list = ((FlowNode)(flowNode)).AddValueInput<List<EDodgeType>>((string)("list"), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("item"), (ValueHandler<EDodgeType>)((ValueHandler<EDodgeType>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 4;
						goto IL_000c;
					}
					goto IL_008c;
					IL_008c:
					num2 = 2;
					goto IL_000c;
					IL_000c:
					BattleScriptComponent battleScriptComponent = default;
					Unit unit = default;
					List<EDodgeType> list2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							int num3 = ((BattleScriptComponent)(battleScriptComponent)).SelectDodge((Unit)(unit), (IList<EDodgeType>)(list2));
							return list2[num3];
						}
						case 3:
						{
							int num3 = 0;
							unit = ((Node)(flowNode)).GraphAgent<Unit>();
							battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
							num2 = ((!((BattleScriptComponent)(battleScriptComponent)).bFake) ? 1 : 0);
							continue;
						}
						case 2:
							list2 = ((ValueInput<List<EDodgeType>>)(list)).value;
							if (list2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_011e;
						case 5:
							if (list2.Count != 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_011e;
						case 6:
							return (EDodgeType)ExprUtility.Xor((-2097817526), (-2097817525));
						case 0:
							{
								return ((BattleScriptComponent)(battleScriptComponent)).SelectDodge_Fake((Unit)(unit), (IList<EDodgeType>)(list2));
							}
							IL_011e:
							num2 = 6;
							continue;
						}
						break;
					}
					TraceRt.E0((40750389));
					goto IL_008c;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((420778806));
			goto IL_0029;
		}
	}
}

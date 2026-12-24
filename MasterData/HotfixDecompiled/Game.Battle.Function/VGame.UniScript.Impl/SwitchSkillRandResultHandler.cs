namespace VGame.UniScript.Impl
{
	public class SwitchSkillRandResultHandler : AFlowNodeHandler<SwitchSkillRandResult>
	{
		public unsafe override void RegisterPorts(SwitchSkillRandResult node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FlowOutput[] cases = new FlowOutput[2];
				cases[0] = ((FlowNode)(node)).AddFlowOutput((string)("Success"), (string)(""));
				cases[1] = ((FlowNode)(node)).AddFlowOutput((string)("Fail"), (string)(""));
				ValueInput<FP> randNumPort = ((FlowNode)(node)).AddValueInput<FP>((string)("RandNum"), (string)(""));
				ValueInput<int> idxPort = ((FlowNode)(node)).AddValueInput<int>((string)("Idx"), (string)(""));
				((FlowNode)(node)).AddValueOutput((string)("Result"), (ValueHandler<bool>)((ValueHandler<bool>)(() => node.result)), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 4;
						goto IL_000b;
					}
					goto IL_017c;
					IL_017c:
					num2 = 2;
					goto IL_000b;
					IL_000b:
					SwitchSkillRandResult switchSkillRandResult2 = default;
					int num4 = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					Entity entity = default;
					bool flag = default;
					while (true)
					{
						SwitchSkillRandResult switchSkillRandResult;
						int num3;
						switch (num2)
						{
						case 0:
							switchSkillRandResult = switchSkillRandResult2;
							num3 = TraceRt.WI((num4), (114693438));
							goto IL_01ad;
						case 2:
							buffGraph = ((Node)(((Flow*)((nint)(&f)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
							entity = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetOwner();
							if (entity != null)
							{
								num2 = 5;
								continue;
							}
							return;
						case 3:
							((FlowOutput)(cases[1])).Call((f));
							return;
						case 6:
							switchSkillRandResult2.result = (byte)num4 != 0;
							num2 = ((!flag) ? 3 : 1);
							continue;
						case 5:
							flag = NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (((ValueInput<int>)(idxPort)).value), (((ValueInput<FP>)(randNumPort)).value), (Entity)(entity), (string)(BattleTestSession.RandomSite((Node)(node))));
							switchSkillRandResult = node;
							num3 = (flag ? 1 : 0);
							if (TraceRt.On)
							{
								num4 = num3;
								switchSkillRandResult2 = switchSkillRandResult;
								num2 = 0;
								continue;
							}
							goto IL_01ad;
						case 1:
							{
								((FlowOutput)(cases[ExprUtility.Multiply((-1691519837), (0))])).Call((f));
								return;
							}
							IL_01ad:
							num4 = num3;
							switchSkillRandResult2 = switchSkillRandResult;
							num2 = 6;
							continue;
						}
						break;
					}
					TraceRt.E0((1518619151 ^ 0x4D5F3883));
					goto IL_017c;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((34149540));
			goto IL_003a;
		}

		private object AddValueInput<T>(string idx)
		{
			throw new NotImplementedException();
		}
	}
}

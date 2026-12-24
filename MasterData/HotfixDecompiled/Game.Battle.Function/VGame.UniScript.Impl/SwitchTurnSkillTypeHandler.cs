namespace VGame.UniScript.Impl
{
	public class SwitchTurnSkillTypeHandler : AFlowNodeHandler<SwitchTurnSkillType>
	{
		public unsafe override void RegisterPorts(SwitchTurnSkillType node)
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
			{
				FlowOutput ChangeCase = ((FlowNode)(node)).AddFlowOutput((string)("Change"), (string)(""));
				FlowOutput SupportCase = ((FlowNode)(node)).AddFlowOutput((string)("Support"), (string)(""));
				FlowOutput DefaultCase = ((FlowNode)(node)).AddFlowOutput((string)("Default"), (string)(""));
				FlowOutput PerformCase = ((FlowNode)(node)).AddFlowOutput((string)("Perform（包括连携、更替）"), (string)("Perform"));
				ValueInput<Unit> owner = ((FlowNode)(node)).AddValueInput<Unit>((string)("TurnOwner"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 5;
						goto IL_000c;
					}
					goto IL_0050;
					IL_0050:
					num2 = 6;
					goto IL_000c;
					IL_000c:
					BattleScriptComponent battleScriptComponent = default;
					BattleTurnInfo battleTurnInfo = default;
					FlowOutput flowOutput2 = default;
					bool flag = default;
					bool flag2 = default;
					while (true)
					{
						FlowOutput flowOutput;
						switch (num2)
						{
						case 4:
							((FlowOutput)(PerformCase)).Call((f));
							return;
						case 6:
							battleScriptComponent = ((Entity)(((Entity)(((Node)(node)).GraphAgent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
							battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetLastAttakStartTurnInfo((Unit)(((ValueInput<Unit>)(owner)).value));
							if (battleTurnInfo != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01fc;
						case 1:
							((FlowOutput)(DefaultCase)).Call((f));
							return;
						case 0:
							num2 = ((battleTurnInfo.performAtkInfo == null) ? 4 : 2);
							continue;
						case 9:
							num2 = ((!((BattleTurnInfo)(battleTurnInfo)).bPerform) ? 3 : 11);
							continue;
						case 7:
							if (((Port)(flowOutput2)).isConnected)
							{
								num2 = (flag ? 10 : 13);
								continue;
							}
							goto IL_00e9;
						case 2:
							if (((((BattleScriptComponent)(battleScriptComponent)).HasChangeSkill((CPerformAction)(battleTurnInfo.performAtkInfo), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2))) ? 1 : 0) == 0) | flag2)
							{
								goto IL_00e9;
							}
							if (!flag)
							{
								num2 = 8;
								continue;
							}
							flowOutput = SupportCase;
							goto IL_024e;
						case 11:
							((FlowOutput)(PerformCase)).Call((f));
							return;
						case 12:
							if (((BattleTurnInfo)(battleTurnInfo)).bPerform)
							{
								num2 = 0;
								continue;
							}
							goto IL_01fc;
						case 3:
							((FlowOutput)(DefaultCase)).Call((f));
							return;
						case 8:
							flowOutput = ChangeCase;
							goto IL_024e;
						case 10:
							((FlowOutput)(SupportCase)).Call((f));
							return;
						case 13:
							{
								((FlowOutput)(ChangeCase)).Call((f));
								return;
							}
							IL_01fc:
							num2 = 1;
							continue;
							IL_024e:
							flowOutput2 = flowOutput;
							num2 = 7;
							continue;
							IL_00e9:
							num2 = 9;
							continue;
						}
						break;
					}
					TraceRt.E0((525991659));
					goto IL_0050;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((200504990));
			goto IL_0021;
		}
	}
}

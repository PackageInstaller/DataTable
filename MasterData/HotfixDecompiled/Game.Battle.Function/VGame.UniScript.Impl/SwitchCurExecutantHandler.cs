namespace VGame.UniScript.Impl
{
	public class SwitchCurExecutantHandler : AFlowNodeHandler<SwitchCurExecutant>
	{
		public override void RegisterPorts(SwitchCurExecutant node)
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
				FlowOutput selfOutput = ((FlowNode)(node)).AddFlowOutput((string)("Self"), (string)(""));
				FlowOutput enemyOutput = ((FlowNode)(node)).AddFlowOutput((string)("Enemy"), (string)(""));
				FlowOutput nanOutput = ((FlowNode)(node)).AddFlowOutput((string)("Nan"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 6;
						goto IL_000b;
					}
					goto IL_0103;
					IL_0103:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					int num3 = default;
					BattleScriptComponent battleScriptComponent = default;
					Unit unit = default;
					Unit unit2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 8:
							num2 = ((num3 == ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdxFromEntity((Entity)(unit))) ? 9 : 7);
							continue;
						case 7:
							((FlowOutput)(enemyOutput)).Call((f));
							return;
						case 0:
							obj = ((Node)(node)).GraphAgent<Unit>();
							if (obj == null)
							{
								unit2 = (Unit)obj;
								num2 = 1;
								continue;
							}
							goto IL_0193;
						case 1:
							obj = ((Entity)(((Node)(node)).GraphAgent<TeamEntity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0) as Unit;
							goto IL_0193;
						case 2:
							battleScriptComponent = ((Entity)(unit)).GetBattleScriptComponent();
							if (battleScriptComponent != null)
							{
								num2 = 3;
								continue;
							}
							return;
						case 3:
							num3 = ((BattleScriptComponent)(battleScriptComponent)).GetCurExecutant();
							num2 = ((num3 == -1) ? 5 : 8);
							continue;
						case 9:
							((FlowOutput)(selfOutput)).Call((f));
							return;
						case 5:
							((FlowOutput)(nanOutput)).Call((f));
							return;
						case 4:
							{
								unit = unit2;
								if (unit != null)
								{
									num2 = 2;
									continue;
								}
								return;
							}
							IL_0193:
							unit2 = (Unit)obj;
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((426443133));
					goto IL_0103;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((347144645 ^ 0xC017C97));
			goto IL_0021;
		}
	}
}

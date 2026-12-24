namespace VGame.Battle.Function
{
	[VKeyProcess(103)]
	public class SetTacticToStageHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num = 5;
			BattlePlayerComponent battlePlayerComp = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num2 = cmd.args[3];
					goto IL_0108;
				default:
					battlePlayerComp = ctx.battlePlayerComp;
					if (cmd.args.Length <= 3)
					{
						num2 = -1;
						goto IL_0108;
					}
					num = 3;
					break;
				case 4:
					num3 = num4;
					if (num3 != -1)
					{
						num = 2;
						break;
					}
					goto IL_002a;
				case 2:
					if (num3 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex)
					{
						num = 6;
						break;
					}
					goto IL_002a;
				case 6:
					Log.Info((string)(ZString.Format((string)("PVP_SET_TACTIC_TO_STAGE: TacticChangeIndex不匹配, request={0}, current={1}"), (num3), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					return;
				case 1:
					if (!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_SET_TACTIC_TO_STAGE"), (((byte)(1))) != 0) || team == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					{
						((TeamEntity)(team)).SetPSkillOnStage((cmd.args[ExprUtility.Multiply((-1691519837), (0))]), (EPSkillSlotType)(cmd.args[ExprUtility.Xor((-2097817526), (-2097817525))]), (cmd.args[2]));
						return;
					}
					IL_002a:
					num = 1;
					break;
					IL_0108:
					num4 = num2;
					num = 4;
					break;
				}
			}
		}
	}
}

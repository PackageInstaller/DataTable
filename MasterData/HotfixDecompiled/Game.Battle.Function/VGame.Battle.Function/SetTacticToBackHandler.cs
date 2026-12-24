namespace VGame.Battle.Function
{
	[VKeyProcess(104)]
	public class SetTacticToBackHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num = 4;
			int num3 = default;
			BattlePlayerComponent battlePlayerComp = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (num3 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex)
					{
						num = 3;
						break;
					}
					goto IL_0103;
				default:
					battlePlayerComp = ctx.battlePlayerComp;
					if (cmd.args.Length <= 2)
					{
						num2 = -1;
						goto IL_011a;
					}
					num = 1;
					break;
				case 2:
					num3 = num4;
					if (num3 != -1)
					{
						num = 6;
						break;
					}
					goto IL_0103;
				case 3:
					Log.Info((string)(ZString.Format((string)("PVP_SET_TACTIC_TO_BACK: TacticChangeIndex不匹配, request={0}, current={1}"), (num3), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					return;
				case 0:
					if (!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_SET_TACTIC_TO_BACK"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) || team == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num2 = cmd.args[2];
					goto IL_011a;
				case 5:
					{
						((TeamEntity)(team)).SetPSkillToBackUpEnd((EPSkillSlotType)(cmd.args[0]), (cmd.args[1]));
						return;
					}
					IL_011a:
					num4 = num2;
					num = 2;
					break;
					IL_0103:
					num = 0;
					break;
				}
			}
		}
	}
}

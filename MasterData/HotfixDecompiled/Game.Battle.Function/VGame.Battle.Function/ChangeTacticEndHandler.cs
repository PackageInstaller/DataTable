namespace VGame.Battle.Function
{
	[VKeyProcess(101)]
	public class ChangeTacticEndHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0038;
			IL_0038:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			BattlePlayerComponent battlePlayerComp = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_CHANGE_TACTIC_END"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					Log.Info((string)(ZString.Format((string)("PVP_CHANGE_TACTIC_END: TacticChangeIndex不匹配, request={0}, current={1}"), (num2), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					return;
				case 3:
					battlePlayerComp = ctx.battlePlayerComp;
					num2 = cmd.args[1];
					num = ((num2 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex) ? 1 : 0);
					continue;
				case 2:
					CommandHelper.FinishTacticChange((VKeyProcessorContext)(ctx), (cmd.playerId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((206311685));
			goto IL_0038;
		}
	}
}

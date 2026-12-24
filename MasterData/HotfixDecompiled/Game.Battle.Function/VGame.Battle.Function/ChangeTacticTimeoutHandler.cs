namespace VGame.Battle.Function
{
	[VKeyProcess(106)]
	public class ChangeTacticTimeoutHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_CHANGE_TACTIC_TIMEOUT"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						goto IL_0045;
					}
					return;
				case 2:
					CommandHelper.FinishTacticChange((VKeyProcessorContext)(ctx), (cmd.playerId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				break;
				IL_0045:
				num = 2;
			}
			TraceRt.E0((183766831));
			goto IL_004d;
		}
	}
}

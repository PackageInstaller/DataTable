namespace VGame.Battle.Function
{
	[VKeyProcess(105)]
	public class CallRoundPauseHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num = 0;
			BattlePlayerComponent battlePlayerComp = default;
			BattleScriptComponent battleScriptComponent = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = cmd.args[1];
					goto IL_00ef;
				default:
					battlePlayerComp = ctx.battlePlayerComp;
					battleScriptComponent = ((Entity)(((Entity)(battlePlayerComp)).DomainScene())).GetComponent<BattleScriptComponent>();
					if (cmd.args.Length > (1))
					{
						num = 4;
						break;
					}
					num4 = -1;
					goto IL_00ef;
				case 5:
					if (num2 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex)
					{
						num = 3;
						break;
					}
					goto IL_004d;
				case 3:
					Log.Info((string)(ZString.Format((string)("PVP_CALL_ROUND_PAUSE: TacticChangeIndex不匹配, request={0}, current={1}"), (num2), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					return;
				case 1:
					num2 = num3;
					if (num2 != -1)
					{
						num = 5;
						break;
					}
					goto IL_004d;
				case 2:
					{
						((BattleScriptComponent)(battleScriptComponent)).SetRoundPause((cmd.args[0]));
						return;
					}
					IL_00ef:
					num3 = num4;
					num = 1;
					break;
					IL_004d:
					num = 2;
					break;
				}
			}
		}
	}
}

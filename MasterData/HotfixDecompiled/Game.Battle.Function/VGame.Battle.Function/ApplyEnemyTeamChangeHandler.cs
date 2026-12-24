namespace VGame.Battle.Function
{
	[VKeyProcess(1003)]
	public class ApplyEnemyTeamChangeHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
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
				TacticStartHandler.ApplyEnemyTeamLineup((BattleScriptComponent)(ctx.battleScriptComp));
				return;
			}
			TraceRt.E0((531296561));
			goto IL_003a;
		}
	}
}

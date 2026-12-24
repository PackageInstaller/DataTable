namespace VGame.Battle.Function
{
	public sealed class BattleLockstepAdapter : IBattleLockstepAdapter
	{
		private readonly BattlePlayerComponent _player;

		public bool IsFinished => ((((BattlePlayerComponent)(_player)).winGroup < 0) ? 1 : 0) == 0;

		public int WinnerRoleId => ((BattlePlayerComponent)(_player)).winGroup;

		public BattleLockstepAdapter(BattlePlayerComponent player)
		{
			_player = player;
		}

		public void ApplyFrame(SyncFrame frame)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattlePlayerComponent)(_player)).ExecFrameCmd((SyncFrame)(frame));
				return;
			}
			TraceRt.E0((135033));
			goto IL_0020;
		}

		public void Step()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattlePlayerComponent)(_player)).TickEngine();
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-793819683), (1896280575))));
			goto IL_0018;
		}
	}
}

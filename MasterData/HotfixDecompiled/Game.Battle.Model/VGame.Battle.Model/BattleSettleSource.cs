namespace VGame.Battle.Model
{
	public sealed class BattleSettleSource
	{
		public int WinnerTeamId;

		public bool Fail;

		public int BattleTimeMs;

		public BattleReport Report;

		public readonly List<BattleSettleTeam> Teams = new List<BattleSettleTeam>(2);

		public BattleSettleTeam TeamOf(int teamId)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((Teams[num2].TeamId == teamId) ? 1 : 2);
					break;
				case 2:
					num2 += 1;
					goto IL_0093;
				case 1:
					return Teams[num2];
				case 3:
					if (num2 < Teams.Count)
					{
						num = 4;
						break;
					}
					return null;
				default:
					{
						num2 = 0;
						goto IL_0093;
					}
					IL_0093:
					num = 3;
					break;
				}
			}
		}
	}
}

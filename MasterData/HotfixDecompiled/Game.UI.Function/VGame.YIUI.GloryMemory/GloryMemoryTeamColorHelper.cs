namespace VGame.YIUI.GloryMemory
{
	public static class GloryMemoryTeamColorHelper
	{
		public static int GetColorState(int teamId)
		{
			int num = 4;
			cfg.TeamName.TeamID teamID = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return 10;
				case 7:
					num = ((teamID == (cfg.TeamName.TeamID)999) ? 6 : 0);
					continue;
				case 1:
					return 0;
				case 5:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 6:
					return ExprUtility.Multiply((-1698596379), (-1555418321));
				case 2:
					return 4;
				case 0:
					Log.LogWarning((string)("[GloryMemory][UI] 未知的队伍颜色映射，回退第一档: teamId={0}"), (teamId));
					return 0;
				}
				teamID = (cfg.TeamName.TeamID)teamId;
				switch (ExprUtility.Subtract(((int)teamID), (1)))
				{
				case 5:
					return 5;
				case 6:
					return 6;
				case 10:
					num = 3;
					break;
				case 2:
					return 2;
				case 7:
					return 7;
				case 3:
					return 3;
				case 1:
					num = 5;
					break;
				case 8:
					return 8;
				case 9:
					return 9;
				default:
					num = 7;
					break;
				case 0:
					num = 1;
					break;
				case 4:
					num = 2;
					break;
				}
			}
		}
	}
}

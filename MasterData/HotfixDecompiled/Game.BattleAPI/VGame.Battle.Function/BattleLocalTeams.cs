namespace VGame.Battle.Function
{
	internal static class BattleLocalTeams
	{
		public static TeamEntity Mine(TeamComponent teams)
		{
			if (teams != null)
			{
				return 0 switch
				{
					_ => ((TeamComponent)(teams)).GetLocalMyTeam(), 
				};
			}
			return null;
		}

		public static TeamEntity Opponent(TeamComponent teams)
		{
			if (teams != null)
			{
				return 0 switch
				{
					_ => ((TeamComponent)(teams)).GetLocalOpponentTeam(), 
				};
			}
			return null;
		}
	}
}

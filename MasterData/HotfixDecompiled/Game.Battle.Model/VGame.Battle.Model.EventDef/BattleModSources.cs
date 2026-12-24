namespace VGame.Battle.Model.EventDef
{
	public struct BattleModSources
	{
		public const int Capacity = 8;

		public int Count;

		private BattleModSource s0;

		private BattleModSource s1;

		private BattleModSource s2;

		private BattleModSource s3;

		private BattleModSource s4;

		private BattleModSource s5;

		private BattleModSource s6;

		private BattleModSource s7;

		public BattleModSource this[int index] => (index switch
		{
			4 => 5, 
			2 => 7, 
			6 => 6, 
			3 => 3, 
			7 => 4, 
			1 => 8, 
			0 => 0, 
			5 => 2, 
			_ => 1, 
		}) switch
		{
			3 => s3, 
			5 => s4, 
			2 => s5, 
			7 => s2, 
			8 => s1, 
			4 => s7, 
			6 => s6, 
			1 => default, 
			_ => s0, 
		};

		public bool Add(int skillId, int level)
		{
			int num = 1;
			BattleModSource battleModSource = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					s4 = battleModSource;
					goto IL_00a2;
				default:
					num = ((Count < 8) ? 7 : 9);
					break;
				case 5:
					s5 = battleModSource;
					goto IL_00a2;
				case 9:
					return (byte)(0) != 0;
				case 6:
					s7 = battleModSource;
					goto IL_00a2;
				case 2:
					s0 = battleModSource;
					goto IL_00a2;
				case 7:
					battleModSource = new BattleModSource
					{
						SkillId = skillId,
						Level = level
					};
					num = Count switch
					{
						1 => 10, 
						0 => 2, 
						6 => 4, 
						3 => 3, 
						5 => 5, 
						4 => 11, 
						2 => 0, 
						_ => 6, 
					};
					break;
				case 3:
					s3 = battleModSource;
					goto IL_00a2;
				case 0:
					s2 = battleModSource;
					goto IL_00a2;
				case 4:
					s6 = battleModSource;
					goto IL_00a2;
				case 10:
					s1 = battleModSource;
					goto IL_00a2;
				case 8:
					{
						Count += 1;
						return (byte)(1) != 0;
					}
					IL_00a2:
					num = 8;
					break;
				}
			}
		}
	}
}

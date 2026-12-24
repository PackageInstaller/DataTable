namespace VGame.Battle.Model
{
	public class BattleCharacterConf
	{
		public CharacterBuildData Info;

		public int ChessID;

		public int TeamCode;

		public List<BattleElementConf> SkillList = new List<BattleElementConf>();

		public List<(cfg.numeric.ENumericId, FP, cfg.numeric.ENumericPart, bool)> NumericChanges = new List<(cfg.numeric.ENumericId, FP, cfg.numeric.ENumericPart, bool)>();

		public int ID => Info.VTypeID;

		public void TryAddSkill(BattleElementConf newSkill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_011d;
			IL_011d:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			List<BattleElementConf> list2 = default;
			int num3 = default;
			BattleElementConf battleElementConf2 = default;
			BattleElementConf battleElementConf = default;
			List<BattleElementConf> list = default;
			while (true)
			{
				List<BattleElementConf> list4;
				int num4;
				BattleElementConf battleElementConf4;
				List<BattleElementConf> list3;
				BattleElementConf battleElementConf3;
				switch (num)
				{
				case 6:
					num = ((num2 < SkillList.Count) ? 7 : 11);
					continue;
				case 1:
					list4 = list2;
					num4 = num3;
					battleElementConf4 = battleElementConf2;
					TraceRt.WS((312765971));
					goto IL_01c1;
				case 11:
					list3 = SkillList;
					battleElementConf3 = newSkill;
					if (TraceRt.On)
					{
						battleElementConf = battleElementConf3;
						list = list3;
						num = 4;
						continue;
					}
					goto IL_01df;
				case 7:
					num = ((SkillList[num2].skill.skillID == newSkill.skill.skillID) ? 8 : 5);
					continue;
				case 9:
					list4 = SkillList;
					num4 = num2;
					battleElementConf4 = newSkill;
					if (TraceRt.On)
					{
						battleElementConf2 = battleElementConf4;
						num3 = num4;
						list2 = list4;
						num = 1;
						continue;
					}
					goto IL_01c1;
				case 3:
					num2 = 0;
					goto IL_00f7;
				case 5:
					num2 += 1;
					goto IL_00f7;
				case 4:
					list3 = list;
					battleElementConf3 = battleElementConf;
					TraceRt.WS((1408018));
					goto IL_01df;
				case 2:
					list2[num3] = battleElementConf2;
					return;
				case 8:
					if (SkillList[num2].skill.level >= newSkill.skill.level)
					{
						return;
					}
					num = 9;
					continue;
				case 0:
					{
						list.Add(battleElementConf);
						return;
					}
					IL_00f7:
					num = 6;
					continue;
					IL_01df:
					battleElementConf = battleElementConf3;
					list = list3;
					num = 0;
					continue;
					IL_01c1:
					battleElementConf2 = battleElementConf4;
					num3 = num4;
					list2 = list4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1372699216), (-842395097))));
			goto IL_011d;
		}
	}
}

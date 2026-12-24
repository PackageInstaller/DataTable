namespace VGame.Battle.Model
{
	public sealed class BattleResContext
	{
		public bool DeferSkillAnims;

		public bool EffectPreloadDisabled;

		public bool PreBattleBonus;

		public readonly List<int> BonusSceneSkills = new List<int>();

		public readonly Dictionary<int, List<int>> OtherSkills = new Dictionary<int, List<int>>();

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_00f5;
			IL_00f5:
			num = 7;
			goto IL_000b;
			IL_000b:
			Dictionary<int, List<int>> dictionary = default;
			List<int> list2 = default;
			BattleResContext battleResContext = default;
			int num2 = default;
			BattleResContext battleResContext3 = default;
			int num4 = default;
			BattleResContext battleResContext6 = default;
			int num7 = default;
			while (true)
			{
				Dictionary<int, List<int>> dictionary2;
				BattleResContext battleResContext4;
				int num5;
				List<int> list;
				BattleResContext battleResContext2;
				int num3;
				BattleResContext battleResContext5;
				int num6;
				switch (num)
				{
				case 8:
					dictionary2 = dictionary;
					TraceRt.WS((417891269));
					goto IL_0209;
				case 4:
					list2.Clear();
					dictionary2 = OtherSkills;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 8;
						continue;
					}
					goto IL_0209;
				case 0:
					battleResContext4 = battleResContext;
					num5 = TraceRt.WI((num2), (131767661));
					goto IL_01b6;
				case 1:
					battleResContext3.PreBattleBonus = (byte)num4 != 0;
					list = BonusSceneSkills;
					if (TraceRt.On)
					{
						list2 = list;
						num = 6;
						continue;
					}
					goto IL_01ef;
				case 2:
					battleResContext6.DeferSkillAnims = (byte)num7 != 0;
					battleResContext4 = this;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						battleResContext = battleResContext4;
						num = 0;
						continue;
					}
					goto IL_01b6;
				case 9:
					battleResContext2 = battleResContext3;
					num3 = TraceRt.WI((num4), (296962134));
					goto IL_01d3;
				case 7:
					battleResContext5 = this;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						battleResContext6 = battleResContext5;
						num = 5;
						continue;
					}
					goto IL_019b;
				case 6:
					list = list2;
					TraceRt.WS((0x44758ABA ^ 1176257131));
					goto IL_01ef;
				case 5:
					battleResContext5 = battleResContext6;
					num6 = TraceRt.WI((num7), (511822416));
					goto IL_019b;
				case 3:
					battleResContext.EffectPreloadDisabled = (byte)num2 != 0;
					battleResContext2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						battleResContext3 = battleResContext2;
						num = 9;
						continue;
					}
					goto IL_01d3;
				case 10:
					{
						dictionary.Clear();
						return;
					}
					IL_01b6:
					num2 = num5;
					battleResContext = battleResContext4;
					num = 3;
					continue;
					IL_019b:
					num7 = num6;
					battleResContext6 = battleResContext5;
					num = 2;
					continue;
					IL_01d3:
					num4 = num3;
					battleResContext3 = battleResContext2;
					num = 1;
					continue;
					IL_0209:
					dictionary = dictionary2;
					num = 10;
					continue;
					IL_01ef:
					list2 = list;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1571657037), (1444972503))));
			goto IL_00f5;
		}
	}
}

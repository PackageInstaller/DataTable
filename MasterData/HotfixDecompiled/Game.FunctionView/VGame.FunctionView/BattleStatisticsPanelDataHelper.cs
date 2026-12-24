namespace VGame.FunctionView
{
	public class BattleStatisticsPanelDataHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CharacterSettleData> <>9__0_0;

			internal int <GetBattleStatisticsPanelData>b__0_0(CharacterSettleData x, CharacterSettleData y)
			{
				return BattleSettlementScoreHelper.CompareScoreDescending((x.score), (y.score));
			}
		}

		public static BattleStatisticsPanelData GetBattleStatisticsPanelData(BattleSettleData settleData)
		{
			int num = 0;
			List<CharacterSettleData> list4 = default;
			int num2 = default;
			List<CharacterSkillCountInfo> list = default;
			Comparison<CharacterSettleData> comparison2 = default;
			List<CharacterSettleData> list3 = default;
			while (true)
			{
				List<CharacterSettleData> list2;
				Comparison<CharacterSettleData> comparison;
				switch (num)
				{
				case 2:
				{
					CharacterSettleData characterSettleData = list4[num2];
					VGame.ModelView.CharacterInfo characterInfo = new VGame.ModelView.CharacterInfo
					{
						CharacterId = characterSettleData.vTypeID,
						TeamNum = num2 + (1)
					};
					CharacterSkillCountInfo item = new CharacterSkillCountInfo
					{
						CharacterInfo = characterInfo,
						SkillCountInfos = characterSettleData.SkillInfos,
						BuffTokenCountInfos = characterSettleData.BuffInfos
					};
					list.Add(item);
					num2 += 1;
					goto IL_002b;
				}
				case 3:
					num = ((num2 >= list4.Count) ? 1 : 2);
					break;
				default:
					list4 = new List<CharacterSettleData>(settleData.Characters);
					list2 = list4;
					comparison = <>c.<>9__0_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						list3 = list2;
						num = 4;
						break;
					}
					goto IL_0134;
				case 5:
					list3.Sort(comparison2);
					list = new List<CharacterSkillCountInfo>();
					num2 = 0;
					goto IL_002b;
				case 4:
					list2 = list3;
					comparison = (<>c.<>9__0_0 = (CharacterSettleData x, CharacterSettleData y) => BattleSettlementScoreHelper.CompareScoreDescending((x.score), (y.score)));
					goto IL_0134;
				case 1:
					{
						return new BattleStatisticsPanelData
						{
							CharacterSkillCounts = list
						};
					}
					IL_002b:
					num = 3;
					break;
					IL_0134:
					comparison2 = comparison;
					list3 = list2;
					num = 5;
					break;
				}
			}
		}
	}
}

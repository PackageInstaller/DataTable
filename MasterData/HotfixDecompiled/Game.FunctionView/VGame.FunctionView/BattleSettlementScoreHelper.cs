namespace VGame.FunctionView
{
	public static class BattleSettlementScoreHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<BattleSettlementScore> <>9__0_0;

			internal int <GetBattleSettlementScoreData>b__0_0(BattleSettlementScore x, BattleSettlementScore y)
			{
				return BattleSettlementScoreHelper.CompareScoreDescending((x.score), (y.score));
			}
		}

		public static BattleSettlementScoreData GetBattleSettlementScoreData(BattleSettleData settleData)
		{
			int num = 0;
			int num2 = default;
			List<CharacterSettleData> characters = default;
			BattleSettlementScoreData battleSettlementScoreData = default;
			Comparison<BattleSettlementScore> comparison = default;
			List<BattleSettlementScore> list = default;
			while (true)
			{
				List<BattleSettlementScore> list2;
				Comparison<BattleSettlementScore> comparison2;
				switch (num)
				{
				case 1:
					num = ((num2 >= characters.Count) ? 3 : 4);
					break;
				case 3:
					list2 = battleSettlementScoreData.dataList;
					comparison2 = <>c.<>9__0_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 5;
						break;
					}
					goto IL_0186;
				case 5:
					list2 = list;
					comparison2 = (<>c.<>9__0_0 = (BattleSettlementScore x, BattleSettlementScore y) => BattleSettlementScoreHelper.CompareScoreDescending((x.score), (y.score)));
					goto IL_0186;
				case 4:
				{
					CharacterSettleData characterSettleData = characters[num2];
					BattleSettlementScore item = new BattleSettlementScore
					{
						characterId = characterSettleData.vTypeID,
						outputDamage = characterSettleData.outputDamage,
						explosivePointCount = characterSettleData.explosivePointCount,
						TotalTreatment = characterSettleData.TotalTreatment,
						takeDamage = characterSettleData.takeDamage,
						killCount = characterSettleData.killCount,
						score = characterSettleData.score,
						isMvp = characterSettleData.isMvp
					};
					battleSettlementScoreData.dataList.Add(item);
					num2 += 1;
					goto IL_0081;
				}
				default:
				{
					bool isWin = ((BattleSettleData)(settleData)).IsWin;
					battleSettlementScoreData = new BattleSettlementScoreData
					{
						isWin = isWin,
						dataList = new List<BattleSettlementScore>()
					};
					characters = settleData.Characters;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0081;
				}
				case 2:
					{
						list.Sort(comparison);
						return battleSettlementScoreData;
					}
					IL_0081:
					num = 1;
					break;
					IL_0186:
					comparison = comparison2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public static int CompareScoreDescending(long xScore, long yScore)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					float num2 = -1114971619;
					num = ((!((float)Math.Abs(ExprUtility.Subtract((xScore), (yScore))) < num2)) ? 2 : 3);
					break;
				}
				case 2:
					if (xScore > yScore)
					{
						return -1;
					}
					num = 1;
					break;
				case 3:
					return 0;
				case 1:
					return 1;
				}
			}
		}
	}
}

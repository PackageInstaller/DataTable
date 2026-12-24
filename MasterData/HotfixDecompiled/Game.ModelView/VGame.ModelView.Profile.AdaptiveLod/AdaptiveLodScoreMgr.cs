namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class AdaptiveLodScoreMgr : SingletonMono<AdaptiveLodScoreMgr>
	{
		private readonly Dictionary<VisImpactLv, int> VisImpackLvDict = new Dictionary<VisImpactLv, int>();

		private readonly Dictionary<TriggerConditionType, int> PerformanceDict = new Dictionary<TriggerConditionType, int>();

		public void Init(VisImpactLvScoreData[] visImpactLvDatas, PerformanceScoreData[] performanceScoreDatas)
		{
			int num = 4;
			PerformanceScoreData performanceScoreData = default;
			PerformanceScoreData[] array2 = default;
			int num2 = default;
			VisImpactLvScoreData visImpactLvScoreData = default;
			VisImpactLvScoreData[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					performanceScoreData = array2[num2];
					if (performanceScoreData != null)
					{
						num = 10;
						break;
					}
					goto IL_0188;
				case 8:
					VisImpackLvDict.TryAdd(visImpactLvScoreData.visImpactLv, visImpactLvScoreData.score);
					goto IL_0170;
				default:
					((AdaptiveLodScoreMgr)(this)).ClearScores();
					if (visImpactLvDatas != null && performanceScoreDatas != null)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					if (num2 >= array2.Length)
					{
						return;
					}
					num = 0;
					break;
				case 9:
					array2 = performanceScoreDatas;
					num2 = 0;
					goto IL_004d;
				case 2:
					num = ((num2 >= array.Length) ? 9 : 7);
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004d;
				case 7:
					visImpactLvScoreData = array[num2];
					if (visImpactLvScoreData != null)
					{
						num = 8;
						break;
					}
					goto IL_0170;
				case 10:
					PerformanceDict.TryAdd(performanceScoreData.performance, performanceScoreData.score);
					goto IL_0188;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0083;
				case 6:
					{
						array = visImpactLvDatas;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0083;
					}
					IL_0083:
					num = 2;
					break;
					IL_0188:
					num = 3;
					break;
					IL_004d:
					num = 5;
					break;
					IL_0170:
					num = 1;
					break;
				}
			}
		}

		public void Destroy()
		{
			((AdaptiveLodScoreMgr)(this)).ClearScores();
		}

		private void ClearScores()
		{
			VisImpackLvDict.Clear();
			PerformanceDict.Clear();
		}

		public int GetScoreDefault(VisImpactLv visImpactLv)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return VisImpackLvDict[visImpactLv];
				default:
					num = ((!VisImpackLvDict.ContainsKey(visImpactLv)) ? 1 : 0);
					break;
				case 1:
					Log.LogError((string)("GetScore By VisImpackLv Failed: {0}"), (VisImpactLv)((int)visImpactLv));
					return -1;
				}
			}
		}

		public int GetScoreDefault(TriggerConditionType performance)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return PerformanceDict[performance];
				default:
					num = ((!PerformanceDict.ContainsKey(performance)) ? 2 : 0);
					break;
				case 2:
					Log.LogError((string)("GetScore By performance Failed: {0}"), (TriggerConditionType)((int)performance));
					return -1;
				}
			}
		}
	}
}

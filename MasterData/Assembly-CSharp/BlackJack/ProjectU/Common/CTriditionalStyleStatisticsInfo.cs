namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleStatisticsInfo
{
	public int TotalWave;

	public int ExploreLevel;

	public int WeaponBufNum;

	public int SecretItemBufNum;

	public int HighLevelBufNum;

	public int TotalScore;

	public CTriditionalStyleStatisticsInfo _0024veb()
	{
		return new CTriditionalStyleStatisticsInfo
		{
			TotalWave = TotalWave,
			ExploreLevel = ExploreLevel,
			WeaponBufNum = WeaponBufNum,
			SecretItemBufNum = SecretItemBufNum,
			HighLevelBufNum = HighLevelBufNum,
			TotalScore = TotalScore
		};
	}

	public override string ToString()
	{
		return $"TotalWave:{TotalWave} ExploreLevel:{ExploreLevel} TotalScore:{TotalScore} WeaponBufNum:{WeaponBufNum} SecretItemBufNum:{SecretItemBufNum} HighLevelBufNum:{HighLevelBufNum}";
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CTriditionalStyleStatisticsInfo cTriditionalStyleStatisticsInfo))
		{
			return false;
		}
		if (TotalWave == cTriditionalStyleStatisticsInfo.TotalWave && ExploreLevel == cTriditionalStyleStatisticsInfo.ExploreLevel && WeaponBufNum == cTriditionalStyleStatisticsInfo.WeaponBufNum && SecretItemBufNum == cTriditionalStyleStatisticsInfo.SecretItemBufNum && HighLevelBufNum == cTriditionalStyleStatisticsInfo.HighLevelBufNum)
		{
			return TotalScore == cTriditionalStyleStatisticsInfo.TotalScore;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}

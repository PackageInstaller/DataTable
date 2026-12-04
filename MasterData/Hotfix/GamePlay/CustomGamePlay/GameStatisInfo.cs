namespace CustomGamePlay;

public struct GameStatisInfo
{
	public BATTLE_STATISTIC_TYPE StatisticType;

	public int CurrentValue;

	public GameStatisInfo()
	{
		StatisticType = (BATTLE_STATISTIC_TYPE)0;
		CurrentValue = 0;
	}

	public GameStatisInfo(BATTLE_STATISTIC_TYPE Itype, int value)
	{
		StatisticType = Itype;
		CurrentValue = value;
	}
}

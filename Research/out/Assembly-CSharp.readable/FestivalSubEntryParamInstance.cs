using System;
using BlackJack.ConfigData;

public class FestivalSubEntryParamInstance : IFestivalSubEntryParam, IEquatable<IFestivalSubEntryParam>
{
	private GameFunctionType m_gameFuncType;

	private OperationalActivityType m_operateType;

	private int m_version;

	public static FestivalSubEntryParamInstance WordsAuspiciousV1 = new FestivalSubEntryParamInstance(GameFunctionType.GameFunctionType_WordsAuspicious, OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, 1);

	public static FestivalSubEntryParamInstance ShiTang = new FestivalSubEntryParamInstance(GameFunctionType.GameFunctionType_None, OperationalActivityType.OperationalActivityType_SpringFestivalShiTang);

	public GameFunctionType FuncType => m_gameFuncType;

	public OperationalActivityType ActivityType => m_operateType;

	public int Version => m_version;

	public FestivalSubEntryParamInstance(GameFunctionType p1, OperationalActivityType p2, int p3 = 0)
	{
		m_gameFuncType = p1;
		m_operateType = p2;
		m_version = p3;
	}

	public bool Equals(IFestivalSubEntryParam p1)
	{
		if (m_gameFuncType == p1.FuncType && m_operateType == p1.ActivityType)
		{
			return m_version == p1.Version;
		}
		return false;
	}
}

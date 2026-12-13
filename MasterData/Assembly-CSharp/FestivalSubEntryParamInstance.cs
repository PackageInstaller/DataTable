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

	public FestivalSubEntryParamInstance(GameFunctionType _1, OperationalActivityType _1, int _1 = 0)
	{
		m_gameFuncType = _1;
		m_operateType = _1;
		m_version = _1;
	}

	public bool Equals(IFestivalSubEntryParam _1)
	{
		if (m_gameFuncType == _1.FuncType && m_operateType == _1.ActivityType)
		{
			return m_version == _1.Version;
		}
		return false;
	}
}

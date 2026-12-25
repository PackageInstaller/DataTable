using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class SouShenSimpleCardInfo
{
	protected ConfigDataSouShenCardInfo m_cardConf;

	protected SouShenSimpleCardInfo(ConfigDataSouShenCardInfo p1)
	{
		m_cardConf = p1;
	}

	public SouShenCardType _0024mMb()
	{
		return m_cardConf.CardType;
	}

	public int _0024MMb()
	{
		return m_cardConf.ID;
	}

	public virtual int _0024ajd()
	{
		return (int)Math.Floor((double)_0024nMb() / 100.0);
	}

	protected int _0024nMb()
	{
		return m_cardConf.InitCost;
	}

	public abstract int _0024Ajd();
}

using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class SouShenSimpleCardInfo
{
	protected ConfigDataSouShenCardInfo m_cardConf;

	protected SouShenSimpleCardInfo(ConfigDataSouShenCardInfo _1)
	{
		m_cardConf = _1;
	}

	public SouShenCardType _0024Cmb()
	{
		return m_cardConf.CardType;
	}

	public int _0024dmb()
	{
		return m_cardConf.ID;
	}

	public virtual int _0024wdd()
	{
		return (int)Math.Floor((double)_0024Dmb() / 100.0);
	}

	protected int _0024Dmb()
	{
		return m_cardConf.InitCost;
	}

	public abstract int _0024Wdd();
}

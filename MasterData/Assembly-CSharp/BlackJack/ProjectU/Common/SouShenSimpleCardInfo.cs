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

	public SouShenCardType _0024gmb()
	{
		return m_cardConf.CardType;
	}

	public int _0024Gmb()
	{
		return m_cardConf.ID;
	}

	public virtual int _0024yHd()
	{
		return (int)Math.Floor((double)_0024hmb() / 100.0);
	}

	protected int _0024hmb()
	{
		return m_cardConf.InitCost;
	}

	public abstract int _0024YHd();
}

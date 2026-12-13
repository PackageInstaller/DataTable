using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class SouShenBufActiveCondBase : IComparable<SouShenBufActiveCondBase>
{
	protected readonly ConfigDataSouShenActiveCondInfo m_conf;

	protected SouShenBufActiveCondBase(ConfigDataSouShenActiveCondInfo _1)
	{
		m_conf = _1;
	}

	public int CompareTo(SouShenBufActiveCondBase _1)
	{
		return _0024EJA() - _1._0024EJA();
	}

	public abstract bool _0024RQC(SouShenBufBase _1);

	public SouShenActiveCondType _0024EJA()
	{
		return m_conf.ActiveCondType;
	}

	public int _0024fJA()
	{
		return m_conf.ID;
	}
}

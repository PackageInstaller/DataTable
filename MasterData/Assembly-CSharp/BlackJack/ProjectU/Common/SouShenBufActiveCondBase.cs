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
		return _0024jJA() - _1._0024jJA();
	}

	public abstract bool _0024uvC(SouShenBufBase _1);

	public SouShenActiveCondType _0024jJA()
	{
		return m_conf.ActiveCondType;
	}

	public int _0024JJA()
	{
		return m_conf.ID;
	}
}

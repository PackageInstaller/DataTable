using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class SouShenBufActiveCondBase : IComparable<SouShenBufActiveCondBase>
{
	protected readonly ConfigDataSouShenActiveCondInfo m_conf;

	protected SouShenBufActiveCondBase(ConfigDataSouShenActiveCondInfo p1)
	{
		m_conf = p1;
	}

	public int CompareTo(SouShenBufActiveCondBase p1)
	{
		return _0024zJA() - p1._0024zJA();
	}

	public abstract bool _0024UwC(SouShenBufBase p1);

	public SouShenActiveCondType _0024zJA()
	{
		return m_conf.ActiveCondType;
	}

	public int _0024ZJA()
	{
		return m_conf.ID;
	}
}

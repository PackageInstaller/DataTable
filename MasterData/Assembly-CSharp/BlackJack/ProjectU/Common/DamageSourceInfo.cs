namespace BlackJack.ProjectU.Common;

public class DamageSourceInfo
{
	public DamageSourceType m_srcType;

	public int m_srcParam1;

	public static readonly DamageSourceInfo None = new DamageSourceInfo(DamageSourceType.None);

	public override string ToString()
	{
		return $"SrcType:{m_srcType} SrcParam1:{m_srcParam1}";
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is DamageSourceInfo damageSourceInfo))
		{
			return false;
		}
		if (m_srcType != damageSourceInfo.m_srcType)
		{
			return false;
		}
		if (m_srcParam1 != damageSourceInfo.m_srcParam1)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public DamageSourceInfo()
	{
	}

	public DamageSourceInfo(DamageSourceInfo _1)
	{
		if (_1 != null)
		{
			m_srcType = _1.m_srcType;
			m_srcParam1 = _1.m_srcParam1;
		}
	}

	public DamageSourceInfo(DamageSourceType _1, int _1 = 0)
	{
		m_srcType = _1;
		m_srcParam1 = _1;
	}

	public DamageSourceInfo _0024VEb()
	{
		return new DamageSourceInfo(m_srcType, m_srcParam1);
	}
}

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

	public override bool Equals(object p1)
	{
		if (!(p1 is DamageSourceInfo damageSourceInfo))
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

	public DamageSourceInfo(DamageSourceInfo p1)
	{
		if (p1 != null)
		{
			m_srcType = p1.m_srcType;
			m_srcParam1 = p1.m_srcParam1;
		}
	}

	public DamageSourceInfo(DamageSourceType p1, int p2 = 0)
	{
		m_srcType = p1;
		m_srcParam1 = p2;
	}

	public DamageSourceInfo _0024dFb()
	{
		return new DamageSourceInfo(m_srcType, m_srcParam1);
	}
}

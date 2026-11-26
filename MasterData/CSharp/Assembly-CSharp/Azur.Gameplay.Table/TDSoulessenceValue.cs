using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public struct TDSoulessenceValue
{
	private Dictionary<int, float> m_BaseAttributeCache;

	public int rowOffset;

	public int id => TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetInstance().GetInt(rowOffset, 0);

	public string baseAttribute => TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString baseAttributeVStr => TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetInstance().GetVString(rowOffset, 1);

	public Dictionary<int, float> GetBaseAttribute()
	{
		if (m_BaseAttributeCache != null)
		{
			return m_BaseAttributeCache;
		}
		m_BaseAttributeCache = new Dictionary<int, float>();
		baseAttribute.ToDict(ref m_BaseAttributeCache);
		return m_BaseAttributeCache;
	}

	public void Reset()
	{
	}

	public static bool operator ==(TDSoulessenceValue left, TDSoulessenceValue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoulessenceValue left, TDSoulessenceValue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoulessenceValue? left, TDSoulessenceValue? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDSoulessenceValue? left, TDSoulessenceValue? right)
	{
		return !(left == right);
	}
}

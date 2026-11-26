using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGuideClickPath
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>.GetInstance().GetInt(rowOffset, 0);

	public string path => TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString pathVStr => TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>.GetInstance().GetVString(rowOffset, 1);

	public string subpath => TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString subpathVStr => TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDGuideClickPath left, TDGuideClickPath right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideClickPath left, TDGuideClickPath right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideClickPath? left, TDGuideClickPath? right)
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

	public static bool operator !=(TDGuideClickPath? left, TDGuideClickPath? right)
	{
		return !(left == right);
	}
}

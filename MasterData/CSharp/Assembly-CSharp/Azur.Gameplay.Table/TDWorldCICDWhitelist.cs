using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldCICDWhitelist
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldCICDWhitelistTable, TDWorldCICDWhitelist, int>.GetInstance().GetInt(rowOffset, 0);

	public string desc => TDBaseTable<TDWorldCICDWhitelistTable, TDWorldCICDWhitelist, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString descVStr => TDBaseTable<TDWorldCICDWhitelistTable, TDWorldCICDWhitelist, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDWorldCICDWhitelist left, TDWorldCICDWhitelist right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCICDWhitelist left, TDWorldCICDWhitelist right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCICDWhitelist? left, TDWorldCICDWhitelist? right)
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

	public static bool operator !=(TDWorldCICDWhitelist? left, TDWorldCICDWhitelist? right)
	{
		return !(left == right);
	}
}

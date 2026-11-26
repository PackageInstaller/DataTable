using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGameSvr
{
	public int rowOffset;

	public string title => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString titleVStr => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 1);

	public string value => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 2).value;

	public VString valueVStr => TDBaseTable<TDGameSvrTable, TDGameSvr, VString>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDGameSvr left, TDGameSvr right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameSvr left, TDGameSvr right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameSvr? left, TDGameSvr? right)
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

	public static bool operator !=(TDGameSvr? left, TDGameSvr? right)
	{
		return !(left == right);
	}
}

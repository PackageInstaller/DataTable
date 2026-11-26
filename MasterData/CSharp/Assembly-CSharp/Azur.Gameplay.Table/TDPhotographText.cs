using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPhotographText
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotographTextTable, TDPhotographText, int>.GetInstance().GetInt(rowOffset, 0);

	public string textColor => TDBaseTable<TDPhotographTextTable, TDPhotographText, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString textColorVStr => TDBaseTable<TDPhotographTextTable, TDPhotographText, int>.GetInstance().GetVString(rowOffset, 1);

	public string text => TDBaseTable<TDPhotographTextTable, TDPhotographText, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString textVStr => TDBaseTable<TDPhotographTextTable, TDPhotographText, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDPhotographText left, TDPhotographText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotographText left, TDPhotographText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotographText? left, TDPhotographText? right)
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

	public static bool operator !=(TDPhotographText? left, TDPhotographText? right)
	{
		return !(left == right);
	}
}

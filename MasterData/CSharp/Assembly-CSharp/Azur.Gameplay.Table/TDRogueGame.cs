using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDRogueGame
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetInt(rowOffset, 0);

	public string title => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString titleVStr => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 1);

	public string type => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString typeVStr => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 2);

	public string value => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString valueVStr => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 3);

	public string _miscellaneous => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString _miscellaneousVStr => TDBaseTable<TDRogueGameTable, TDRogueGame, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDRogueGame left, TDRogueGame right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueGame left, TDRogueGame right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueGame? left, TDRogueGame? right)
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

	public static bool operator !=(TDRogueGame? left, TDRogueGame? right)
	{
		return !(left == right);
	}
}

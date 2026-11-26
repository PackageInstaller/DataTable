namespace Azur.Gameplay.Table;

public struct TDRogueActivityCarplevelweight
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 0);

	public int carplevelgather => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 1);

	public int levelnum => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 2);

	public int commoncarpweight => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 3);

	public int rarecarpweight => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 4);

	public int epiccarpweight => TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDRogueActivityCarplevelweight left, TDRogueActivityCarplevelweight right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueActivityCarplevelweight left, TDRogueActivityCarplevelweight right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueActivityCarplevelweight? left, TDRogueActivityCarplevelweight? right)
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

	public static bool operator !=(TDRogueActivityCarplevelweight? left, TDRogueActivityCarplevelweight? right)
	{
		return !(left == right);
	}
}

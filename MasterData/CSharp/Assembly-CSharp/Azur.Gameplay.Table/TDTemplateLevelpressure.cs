namespace Azur.Gameplay.Table;

public struct TDTemplateLevelpressure
{
	public int rowOffset;

	public int id => TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>.GetInstance().GetInt(rowOffset, 0);

	public float levelpressure => TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>.GetInstance().GetFloat(rowOffset, 1);

	public float break_levelpressure => TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>.GetInstance().GetFloat(rowOffset, 2);

	public static bool operator ==(TDTemplateLevelpressure left, TDTemplateLevelpressure right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTemplateLevelpressure left, TDTemplateLevelpressure right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTemplateLevelpressure? left, TDTemplateLevelpressure? right)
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

	public static bool operator !=(TDTemplateLevelpressure? left, TDTemplateLevelpressure? right)
	{
		return !(left == right);
	}
}

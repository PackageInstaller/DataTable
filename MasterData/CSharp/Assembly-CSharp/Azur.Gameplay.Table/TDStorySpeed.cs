using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDStorySpeed
{
	public int rowOffset;

	public int id => TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetInstance().GetVString(rowOffset, 1);

	public float speed => TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetInstance().GetFloat(rowOffset, 2);

	public int show => TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDStorySpeed left, TDStorySpeed right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStorySpeed left, TDStorySpeed right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStorySpeed? left, TDStorySpeed? right)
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

	public static bool operator !=(TDStorySpeed? left, TDStorySpeed? right)
	{
		return !(left == right);
	}
}

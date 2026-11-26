using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldCameraAnim
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>.GetInstance().GetInt(rowOffset, 0);

	public int animType => TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>.GetInstance().GetInt(rowOffset, 1);

	public string resource => TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString resourceVStr => TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDWorldCameraAnim left, TDWorldCameraAnim right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCameraAnim left, TDWorldCameraAnim right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCameraAnim? left, TDWorldCameraAnim? right)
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

	public static bool operator !=(TDWorldCameraAnim? left, TDWorldCameraAnim? right)
	{
		return !(left == right);
	}
}

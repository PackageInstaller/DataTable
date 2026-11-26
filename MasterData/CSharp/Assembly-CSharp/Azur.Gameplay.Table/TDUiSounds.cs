using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDUiSounds
{
	public int rowOffset;

	public string title => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString titleVStr => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 1);

	public string value => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 2).value;

	public VString valueVStr => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 2);

	public string _remark => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 3).value;

	public VString _remarkVStr => TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDUiSounds left, TDUiSounds right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiSounds left, TDUiSounds right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiSounds? left, TDUiSounds? right)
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

	public static bool operator !=(TDUiSounds? left, TDUiSounds? right)
	{
		return !(left == right);
	}
}

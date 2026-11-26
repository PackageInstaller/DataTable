using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldSound
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetInt(rowOffset, 0);

	public int layerId => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetInt(rowOffset, 1);

	public string walk => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString walkVStr => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 2);

	public string run => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString runVStr => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 3);

	public string fall => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString fallVStr => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 4);

	public string highFall => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString highFallVStr => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 5);

	public string dodge => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString dodgeVStr => TDBaseTable<TDWorldSoundTable, TDWorldSound, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDWorldSound left, TDWorldSound right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldSound left, TDWorldSound right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldSound? left, TDWorldSound? right)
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

	public static bool operator !=(TDWorldSound? left, TDWorldSound? right)
	{
		return !(left == right);
	}
}

using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSoundVfx
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>.GetInstance().GetInt(rowOffset, 0);

	public string vfxPrefab => TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString vfxPrefabVStr => TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>.GetInstance().GetVString(rowOffset, 1);

	public string sfxName => TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString sfxNameVStr => TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDSoundVfx left, TDSoundVfx right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoundVfx left, TDSoundVfx right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoundVfx? left, TDSoundVfx? right)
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

	public static bool operator !=(TDSoundVfx? left, TDSoundVfx? right)
	{
		return !(left == right);
	}
}

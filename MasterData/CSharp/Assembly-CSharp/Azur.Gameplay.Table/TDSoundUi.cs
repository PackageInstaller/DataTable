using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSoundUi
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoundUiTable, TDSoundUi, int>.GetInstance().GetInt(rowOffset, 0);

	public string uiEvent => TDBaseTable<TDSoundUiTable, TDSoundUi, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString uiEventVStr => TDBaseTable<TDSoundUiTable, TDSoundUi, int>.GetInstance().GetVString(rowOffset, 1);

	public int soundId => TDBaseTable<TDSoundUiTable, TDSoundUi, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDSoundUi left, TDSoundUi right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoundUi left, TDSoundUi right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoundUi? left, TDSoundUi? right)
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

	public static bool operator !=(TDSoundUi? left, TDSoundUi? right)
	{
		return !(left == right);
	}
}

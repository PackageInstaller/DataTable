using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDDungeonEnemy
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEnemyTable, TDDungeonEnemy, int>.GetInstance().GetInt(rowOffset, 0);

	public string avatarTexture => TDBaseTable<TDDungeonEnemyTable, TDDungeonEnemy, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString avatarTextureVStr => TDBaseTable<TDDungeonEnemyTable, TDDungeonEnemy, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDDungeonEnemy left, TDDungeonEnemy right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEnemy left, TDDungeonEnemy right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEnemy? left, TDDungeonEnemy? right)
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

	public static bool operator !=(TDDungeonEnemy? left, TDDungeonEnemy? right)
	{
		return !(left == right);
	}
}

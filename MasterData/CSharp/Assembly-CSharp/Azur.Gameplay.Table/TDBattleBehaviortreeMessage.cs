namespace Azur.Gameplay.Table;

public struct TDBattleBehaviortreeMessage
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleBehaviortreeMessageTable, TDBattleBehaviortreeMessage, int>.GetInstance().GetInt(rowOffset, 0);

	public static bool operator ==(TDBattleBehaviortreeMessage left, TDBattleBehaviortreeMessage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleBehaviortreeMessage left, TDBattleBehaviortreeMessage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleBehaviortreeMessage? left, TDBattleBehaviortreeMessage? right)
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

	public static bool operator !=(TDBattleBehaviortreeMessage? left, TDBattleBehaviortreeMessage? right)
	{
		return !(left == right);
	}
}

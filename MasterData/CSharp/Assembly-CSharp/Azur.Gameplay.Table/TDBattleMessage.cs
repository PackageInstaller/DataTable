namespace Azur.Gameplay.Table;

public struct TDBattleMessage
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 0);

	public int character => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 1);

	public int characterType => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 2);

	public int messageType => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 3);

	public int dialogueId => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 4);

	public int messageTime => TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDBattleMessage left, TDBattleMessage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleMessage left, TDBattleMessage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleMessage? left, TDBattleMessage? right)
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

	public static bool operator !=(TDBattleMessage? left, TDBattleMessage? right)
	{
		return !(left == right);
	}
}

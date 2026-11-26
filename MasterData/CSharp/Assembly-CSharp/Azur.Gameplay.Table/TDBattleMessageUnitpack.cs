using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDBattleMessageUnitpack
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 0);

	public int character => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 1);

	public int characterType => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 2);

	public int triggerType => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> triggerParameter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetVString(rowOffset, 4));

	public int triggerProbability => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 5);

	public int blockTriggerDuration => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 6);

	public int messageId => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 7);

	public int messagePriority => TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDBattleMessageUnitpack left, TDBattleMessageUnitpack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleMessageUnitpack left, TDBattleMessageUnitpack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleMessageUnitpack? left, TDBattleMessageUnitpack? right)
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

	public static bool operator !=(TDBattleMessageUnitpack? left, TDBattleMessageUnitpack? right)
	{
		return !(left == right);
	}
}

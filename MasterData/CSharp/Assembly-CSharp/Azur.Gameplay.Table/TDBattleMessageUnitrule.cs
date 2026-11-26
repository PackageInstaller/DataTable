using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDBattleMessageUnitrule
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 0);

	public int ruleType => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 1);

	public int eventType => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> eventParameter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetVString(rowOffset, 3));

	public int triggerProbability => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 4);

	public int blockTriggerDuration => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 5);

	public int messageTagType => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 6);

	public List<string> messageTag => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetVString(rowOffset, 7));

	public int messageGroup => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 8);

	public List<string> messageId => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetVString(rowOffset, 9));

	public int messageType => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 10);

	public int messageTime => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 11);

	public int priority => TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> GetEventParameter()
	{
		return eventParameter;
	}

	public List<string> GetMessageID()
	{
		return messageId;
	}

	public static bool operator ==(TDBattleMessageUnitrule left, TDBattleMessageUnitrule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleMessageUnitrule left, TDBattleMessageUnitrule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleMessageUnitrule? left, TDBattleMessageUnitrule? right)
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

	public static bool operator !=(TDBattleMessageUnitrule? left, TDBattleMessageUnitrule? right)
	{
		return !(left == right);
	}
}

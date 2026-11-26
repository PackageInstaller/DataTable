using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattlePassTask
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("battle_pass_task", TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 3));

	public int param => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetInt(rowOffset, 4);

	public string condition => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString conditionVStr => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 5);

	public string exp => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString expVStr => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 6);

	public string showCondition => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString showConditionVStr => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 7);

	public string showTime => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString showTimeVStr => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 8);

	public string endTime => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString endTimeVStr => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetVString(rowOffset, 9);

	public int commonJump => TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDBattlePassTask left, TDBattlePassTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattlePassTask left, TDBattlePassTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattlePassTask? left, TDBattlePassTask? right)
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

	public static bool operator !=(TDBattlePassTask? left, TDBattlePassTask? right)
	{
		return !(left == right);
	}
}

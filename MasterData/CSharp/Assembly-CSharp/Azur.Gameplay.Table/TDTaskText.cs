using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskText
{
	public int rowOffset;

	public long id => TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetInt64(rowOffset, 0);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("task_text", TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_text", TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 2));

	public LangString sign => Singleton<TableMgr>.Instance.GetLangStr("task_text", TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 3));

	public LangString target => Singleton<TableMgr>.Instance.GetLangStr("task_text", TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 4));

	public string rewardShow => TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardShowVStr => TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetVString(rowOffset, 5);

	public int reward => TDBaseTable<TDTaskTextTable, TDTaskText, long>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDTaskText left, TDTaskText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskText left, TDTaskText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskText? left, TDTaskText? right)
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

	public static bool operator !=(TDTaskText? left, TDTaskText? right)
	{
		return !(left == right);
	}
}

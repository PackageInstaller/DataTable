using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskEvent
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskEventTable, TDTaskEvent, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_event", TDBaseTable<TDTaskEventTable, TDTaskEvent, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDTaskEvent left, TDTaskEvent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskEvent left, TDTaskEvent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskEvent? left, TDTaskEvent? right)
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

	public static bool operator !=(TDTaskEvent? left, TDTaskEvent? right)
	{
		return !(left == right);
	}
}

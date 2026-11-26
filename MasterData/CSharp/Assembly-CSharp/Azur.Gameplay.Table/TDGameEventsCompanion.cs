using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCompanion
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] bg_img => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] title_img => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetInstance().GetVString(rowOffset, 2));

	public int task_id => TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDGameEventsCompanion left, TDGameEventsCompanion right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCompanion left, TDGameEventsCompanion right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCompanion? left, TDGameEventsCompanion? right)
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

	public static bool operator !=(TDGameEventsCompanion? left, TDGameEventsCompanion? right)
	{
		return !(left == right);
	}
}

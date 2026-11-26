using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDOnlookTimeline
{
	public int rowOffset;

	public long id => TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetInstance().GetInt64(rowOffset, 0);

	public bool autoDestroy => TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetInstance().GetBool(rowOffset, 1);

	public List<string> trackMap => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetInstance().GetVString(rowOffset, 2));

	public string dynamicBindings => TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetInstance().GetVString(rowOffset, 3).value;

	public VString dynamicBindingsVStr => TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDOnlookTimeline left, TDOnlookTimeline right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOnlookTimeline left, TDOnlookTimeline right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOnlookTimeline? left, TDOnlookTimeline? right)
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

	public static bool operator !=(TDOnlookTimeline? left, TDOnlookTimeline? right)
	{
		return !(left == right);
	}
}

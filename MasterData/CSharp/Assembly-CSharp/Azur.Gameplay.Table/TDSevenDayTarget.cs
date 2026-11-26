using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSevenDayTarget
{
	public int rowOffset;

	public int id => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetVString(rowOffset, 2);

	public int param => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 3);

	public string reward => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardVStr => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetVString(rowOffset, 4);

	public int jump => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("seven_day_target", TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetVString(rowOffset, 6));

	public int sortid => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 7);

	public int isTop => TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDSevenDayTarget left, TDSevenDayTarget right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSevenDayTarget left, TDSevenDayTarget right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSevenDayTarget? left, TDSevenDayTarget? right)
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

	public static bool operator !=(TDSevenDayTarget? left, TDSevenDayTarget? right)
	{
		return !(left == right);
	}
}

using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldObjProperty
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetInt(rowOffset, 0);

	public string walkAnim => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString walkAnimVStr => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetVString(rowOffset, 1);

	public string runAnim => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString runAnimVStr => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetVString(rowOffset, 2);

	public float walkSpeed => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 3);

	public float runSpeed => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 4);

	public float patrolRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 5);

	public float patrolHeight => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 6);

	public float patrolInterval => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 7);

	public int patrolMotionType => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetInt(rowOffset, 8);

	public float patrolSpeedRatio => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 9);

	public int isAggressive => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetInt(rowOffset, 10);

	public float chaseRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 11);

	public float chaseHeight => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 12);

	public float escapeRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 13);

	public float escapeInnerRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 14);

	public float strongAlertRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 15);

	public float strongAlertHeight => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 16);

	public float strongAlertAngle => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 17);

	public float weakAlertRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 18);

	public float weakAlertHeight => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 19);

	public float weakAlertAngle => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 20);

	public float strongAlertValueEdge => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 21);

	public float weakAlertValueEdge => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 22);

	public float alertValueKeepTime => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 23);

	public float alertValueCoolTime => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 24);

	public float weakAlertValueAdd => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 25);

	public float strongAlertValueAdd => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 26);

	public float backStartAlertValueDel => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 27);

	public float commonAlertValueDel => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 28);

	public float leaveBattleTime => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 29);

	public float traceFailureRadius => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 30);

	public float visionDistance => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 31);

	public float warningDistance => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetFloat(rowOffset, 32);

	public int alertStateType => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetInt(rowOffset, 33);

	public int characterState => TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetInstance().GetInt(rowOffset, 34);

	public static bool operator ==(TDWorldObjProperty left, TDWorldObjProperty right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldObjProperty left, TDWorldObjProperty right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldObjProperty? left, TDWorldObjProperty? right)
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

	public static bool operator !=(TDWorldObjProperty? left, TDWorldObjProperty? right)
	{
		return !(left == right);
	}
}

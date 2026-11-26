using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDEffectPriority
{
	public int rowOffset;

	public int id => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetInt(rowOffset, 0);

	public string path => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString pathVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 1);

	public float pc_cost_low => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 2);

	public string pc_rank_low => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString pc_rank_lowVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 3);

	public float pc_cost_mid => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 4);

	public string pc_rank_mid => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString pc_rank_midVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 5);

	public float pc_cost_high => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 6);

	public string pc_rank_high => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString pc_rank_highVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 7);

	public float pc_cost_perfect => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 8);

	public string pc_rank_perfect => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString pc_rank_perfectVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 9);

	public float mobile_cost_low => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 10);

	public string mobile_rank_low => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString mobile_rank_lowVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 11);

	public float mobile_cost_mid => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 12);

	public string mobile_rank_mid => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString mobile_rank_midVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 13);

	public float mobile_cost_high => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetFloat(rowOffset, 14);

	public string mobile_rank_high => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString mobile_rank_highVStr => TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetVString(rowOffset, 15);

	public static bool operator ==(TDEffectPriority left, TDEffectPriority right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEffectPriority left, TDEffectPriority right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEffectPriority? left, TDEffectPriority? right)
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

	public static bool operator !=(TDEffectPriority? left, TDEffectPriority? right)
	{
		return !(left == right);
	}
}

using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPlayable
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 0);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 1));

	public int stepMax => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 2);

	public int canReset => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 3);

	public int canRestart => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> statusReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> playScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 6));

	public string stepRewards => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString stepRewardsVStr => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 7);

	public float aoiRange => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetFloat(rowOffset, 8);

	public int type => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 9);

	public float range => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetFloat(rowOffset, 10);

	public int parentID => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetInt(rowOffset, 11);

	public string cost => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString costVStr => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 12);

	public string objectAoiRanges => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString objectAoiRangesVStr => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetInstance().GetVString(rowOffset, 13);

	public int GetCanRestart()
	{
		if (canRestart == 0)
		{
			TDPlayableType data = TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetData(type);
			if (data != null)
			{
				return data.canRestart;
			}
		}
		if (canRestart >= 0)
		{
			return canRestart;
		}
		return 0;
	}

	public float GetRange()
	{
		if (range != 0f)
		{
			if (!(range < 0f))
			{
				return range;
			}
			return 0f;
		}
		return TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetData(type).range;
	}

	public List<List<int>> GetPlayableCost()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(costVStr);
	}

	public IReadOnlyDictionary<int, int> GetPlayableStepRewards()
	{
		return Singleton<TableMgr>.Instance.GetIntIntDict(stepRewardsVStr);
	}

	public List<List<float>> GetObjectAoiRanges()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(objectAoiRangesVStr);
	}

	public static bool operator ==(TDPlayable left, TDPlayable right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayable left, TDPlayable right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayable? left, TDPlayable? right)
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

	public static bool operator !=(TDPlayable? left, TDPlayable? right)
	{
		return !(left == right);
	}
}

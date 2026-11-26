using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPlayableType
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 1));

	public int isForbidFly => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 2);

	public int isForbidMount => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 3);

	public int canRestart => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 4);

	public float range => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetFloat(rowOffset, 5);

	public string bgm => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString bgmVStr => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 6);

	public List<string> endBgm => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 7));

	public string cost => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString costVStr => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetVString(rowOffset, 8);

	public int trackType => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 9);

	public int isForbidSpeedCheck => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 10);

	public int guide_interact => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 11);

	public int functionMutexId => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetInt(rowOffset, 12);

	public bool isShowOnMap => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().GetBool(rowOffset, 13);

	public List<List<int>> GetCondition()
	{
		return condition;
	}

	public List<List<int>> GetPlayableCost()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(costVStr);
	}

	public List<string> GetEndBgms()
	{
		return endBgm;
	}

	public static bool operator ==(TDPlayableType left, TDPlayableType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayableType left, TDPlayableType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayableType? left, TDPlayableType? right)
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

	public static bool operator !=(TDPlayableType? left, TDPlayableType? right)
	{
		return !(left == right);
	}
}

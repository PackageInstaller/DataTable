using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeStage
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetInt(rowOffset, 0);

	public string unlockCondition => TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString unlockConditionVStr => TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetVString(rowOffset, 1);

	public List<int> objectId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetVString(rowOffset, 2));

	public List<string> objectLayerName => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> otherResource => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().GetVString(rowOffset, 4));

	public int GetHomeStage()
	{
		return id;
	}

	public List<List<int>> GetUnlockCondition()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(unlockConditionVStr);
	}

	public static bool operator ==(TDHomeStage left, TDHomeStage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeStage left, TDHomeStage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeStage? left, TDHomeStage? right)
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

	public static bool operator !=(TDHomeStage? left, TDHomeStage? right)
	{
		return !(left == right);
	}
}

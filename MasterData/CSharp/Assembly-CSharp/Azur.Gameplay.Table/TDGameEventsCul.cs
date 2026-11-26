using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCul
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 0);

	public int trainingDayNum1 => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> trial1 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 2));

	public int trainingDayNum2 => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> trial2 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 4));

	public int trainingDayNum3 => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> trial3 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 6));

	public int actionCount => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 7);

	public int expeditionCount => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 8);

	public int defaultStamina => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 9);

	public int maxStamina => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 10);

	public int defaultMood => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 11);

	public int maxAttr => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 12);

	public int failModifier => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 13);

	public int successModifier => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 14);

	public int greatSuccessModifier => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 15);

	public int sceneID => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 16);

	public int endless => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 17);

	public int spawner => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 18);

	public int defaulthero => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 19);

	public List<int> herointerimid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 20));

	public List<int> petinterimid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 21));

	public int maxArchiveCount => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 22);

	public int taskDungeon => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 23);

	public List<List<int>> goldscoure => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetVString(rowOffset, 24));

	public int diceamount => TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetInstance().GetInt(rowOffset, 25);

	public static bool operator ==(TDGameEventsCul left, TDGameEventsCul right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCul left, TDGameEventsCul right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCul? left, TDGameEventsCul? right)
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

	public static bool operator !=(TDGameEventsCul? left, TDGameEventsCul? right)
	{
		return !(left == right);
	}
}

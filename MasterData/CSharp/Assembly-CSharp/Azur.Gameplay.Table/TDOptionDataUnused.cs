using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDOptionDataUnused
{
	public int rowOffset;

	public int id => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 0);

	public int functionId => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 1);

	public int isActive => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 2);

	public int isShow => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 3);

	public int optionclassification1 => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 4);

	public int optionclassification2 => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString optionclassification2Name => Singleton<TableMgr>.Instance.GetLangStr("optionData_unused", TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString optionName => Singleton<TableMgr>.Instance.GetLangStr("optionData_unused", TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 7));

	public int optionType => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> optionPara2 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString optionPara4 => Singleton<TableMgr>.Instance.GetLangStr("optionData_unused", TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString optionPara6 => Singleton<TableMgr>.Instance.GetLangStr("optionData_unused", TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString optionPara6mobile => Singleton<TableMgr>.Instance.GetLangStr("optionData_unused", TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> postpone => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 13));

	public string defaultPara => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString defaultParaVStr => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 14);

	public int longpress => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 15);

	public int changeImmediately => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 16);

	public int allowChange => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 17);

	public int buttonbindid => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 18);

	public List<int> clientType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetVString(rowOffset, 19));

	public int orderId => TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>.GetInstance().GetInt(rowOffset, 20);

	public static bool operator ==(TDOptionDataUnused left, TDOptionDataUnused right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOptionDataUnused left, TDOptionDataUnused right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOptionDataUnused? left, TDOptionDataUnused? right)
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

	public static bool operator !=(TDOptionDataUnused? left, TDOptionDataUnused? right)
	{
		return !(left == right);
	}
}

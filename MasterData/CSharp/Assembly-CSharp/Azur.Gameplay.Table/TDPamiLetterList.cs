using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiLetterList
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 3);

	public string condition => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString conditionVStr => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> param => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetVString(rowOffset, 5));

	public int time => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_list", TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetVString(rowOffset, 7));

	public int firstId => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 8);

	public int taskId => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 9);

	public int disappear => TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDPamiLetterList left, TDPamiLetterList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiLetterList left, TDPamiLetterList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiLetterList? left, TDPamiLetterList? right)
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

	public static bool operator !=(TDPamiLetterList? left, TDPamiLetterList? right)
	{
		return !(left == right);
	}
}

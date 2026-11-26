using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonPlayerInformation
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonPlayerInformationTable, TDCommonPlayerInformation, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_player_information", TDBaseTable<TDCommonPlayerInformationTable, TDCommonPlayerInformation, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> type => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCommonPlayerInformationTable, TDCommonPlayerInformation, int>.GetInstance().GetVString(rowOffset, 2));

	public int show => TDBaseTable<TDCommonPlayerInformationTable, TDCommonPlayerInformation, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDCommonPlayerInformation left, TDCommonPlayerInformation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonPlayerInformation left, TDCommonPlayerInformation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonPlayerInformation? left, TDCommonPlayerInformation? right)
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

	public static bool operator !=(TDCommonPlayerInformation? left, TDCommonPlayerInformation? right)
	{
		return !(left == right);
	}
}

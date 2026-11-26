using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDMallGameTable : TDBaseTable<TDMallGameTable, TDMallGame, VString>
{
	protected override string tableName => "mall_game";

	protected override string fingerprint => "898edc6ebb0644c31a8ab0de63ab1228";

	public static int GetDataByDefaultInt(string data, int defaultValue)
	{
		TDMallGame data2 = GetData(data);
		if (data2 == null)
		{
			return defaultValue;
		}
		return TDMallGameExtend.intVal(data2);
	}

	public static TDMallGame GetData(string key)
	{
		return TDBaseTable<TDMallGameTable, TDMallGame, VString>.GetInstance().BaseGetData(key.ToVString(), TableConfig.showErrorTips);
	}

	protected override TDMallGame OnGenData(TDMallGame data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "title", 0 },
			{ "type", 1 },
			{ "value", 2 }
		};
	}
}

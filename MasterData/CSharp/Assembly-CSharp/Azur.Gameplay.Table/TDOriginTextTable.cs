using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDOriginTextTable : TDBaseTable<TDOriginTextTable, TDOriginText, VString>
{
	protected override string tableName => "origin_text";

	protected override string fingerprint => "a2549ff0ff141683bda16bb8059517ce";

	public static string GetValue(string key)
	{
		return GetData(key).decoEnglish;
	}

	protected override void ClearExtend()
	{
	}

	public static TDOriginText GetData(string key)
	{
		return TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().BaseGetData(key.ToVString(), TableConfig.showErrorTips);
	}

	protected override TDOriginText OnGenData(TDOriginText data, int rowOffset)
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
			{ "decoEnglish", 2 }
		};
	}
}

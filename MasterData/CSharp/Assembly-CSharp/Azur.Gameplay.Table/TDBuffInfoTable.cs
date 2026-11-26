using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBuffInfoTable : TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>
{
	public enum EUnitIdResourceType
	{
		BuffIconS
	}

	public enum EAttrIconResourceType
	{
		BuffAttrIconS
	}

	public enum ESpecialIconResourceType
	{
		BuffIconS
	}

	protected override string tableName => "buff_info";

	protected override string fingerprint => "7fdaea35c992a10a37dd1d9a2831810c";

	protected override void ClearExtend()
	{
	}

	public bool IsContainKey(int key)
	{
		EnsureDataParsed();
		return GetRowOffset(key) != 0;
	}

	protected override TDBuffInfo OnGenData(TDBuffInfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "type", 3 },
			{ "unitId", 4 },
			{ "tips", 5 },
			{ "tipsRange", 6 },
			{ "tipsCd", 7 },
			{ "attrIcon", 8 },
			{ "SpecialIcon", 9 },
			{ "stages", 10 },
			{ "times", 11 },
			{ "displaypriority", 12 }
		};
	}
}

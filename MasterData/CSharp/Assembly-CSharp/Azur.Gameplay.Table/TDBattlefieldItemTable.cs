using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattlefieldItemTable : TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>
{
	public enum EPathResourceType
	{
		ItemAst
	}

	protected override string tableName => "battlefield_item";

	protected override string fingerprint => "8b2c0cd080c1d3b00c43b1722c06adbf";

	protected override TDBattlefieldItem OnGenData(TDBattlefieldItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "itemType", 1 },
			{ "path", 2 },
			{ "displayName", 3 },
			{ "param", 4 },
			{ "stringParam", 5 },
			{ "skillList", 6 },
			{ "skillBytesPath", 7 },
			{ "modelParam", 8 },
			{ "FxParam", 9 },
			{ "lockCheck", 10 },
			{ "aiLockCheck", 11 },
			{ "risingDamageText", 12 },
			{ "independenceRisingDamageText", 13 },
			{ "barrier", 14 },
			{ "CanBeAttacked", 15 },
			{ "collisionType", 16 },
			{ "element", 17 }
		};
	}
}

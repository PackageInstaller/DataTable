using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulAttr
{
	public int rowOffset;

	public int attrId => TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_attr", TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDGameEventsCulAttr left, TDGameEventsCulAttr right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulAttr left, TDGameEventsCulAttr right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulAttr? left, TDGameEventsCulAttr? right)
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

	public static bool operator !=(TDGameEventsCulAttr? left, TDGameEventsCulAttr? right)
	{
		return !(left == right);
	}
}

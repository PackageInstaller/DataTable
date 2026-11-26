using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeExchangeTag
{
	public int rowOffset;

	public int tagID => TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString tagName => Singleton<TableMgr>.Instance.GetLangStr("home_exchange_tag", TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString tagDesc => Singleton<TableMgr>.Instance.GetLangStr("home_exchange_tag", TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] tagIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDHomeExchangeTag left, TDHomeExchangeTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeTag left, TDHomeExchangeTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeTag? left, TDHomeExchangeTag? right)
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

	public static bool operator !=(TDHomeExchangeTag? left, TDHomeExchangeTag? right)
	{
		return !(left == right);
	}
}

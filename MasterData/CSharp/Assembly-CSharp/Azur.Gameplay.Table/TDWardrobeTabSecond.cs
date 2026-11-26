using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWardrobeTabSecond
{
	public int rowOffset;

	public int id => TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("wardrobe_tab_second", TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon2 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDWardrobeTabSecond left, TDWardrobeTabSecond right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWardrobeTabSecond left, TDWardrobeTabSecond right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWardrobeTabSecond? left, TDWardrobeTabSecond? right)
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

	public static bool operator !=(TDWardrobeTabSecond? left, TDWardrobeTabSecond? right)
	{
		return !(left == right);
	}
}

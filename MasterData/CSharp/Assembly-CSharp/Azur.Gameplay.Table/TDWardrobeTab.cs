using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWardrobeTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name2 => Singleton<TableMgr>.Instance.GetLangStr("wardrobe_tab", TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon1 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDWardrobeTab left, TDWardrobeTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWardrobeTab left, TDWardrobeTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWardrobeTab? left, TDWardrobeTab? right)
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

	public static bool operator !=(TDWardrobeTab? left, TDWardrobeTab? right)
	{
		return !(left == right);
	}
}

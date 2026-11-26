using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDQuickbarItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int isQuickBarNeedConfirm => TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString quickBarTipsText => Singleton<TableMgr>.Instance.GetLangStr("quickbar_item", TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDQuickbarItem left, TDQuickbarItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDQuickbarItem left, TDQuickbarItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDQuickbarItem? left, TDQuickbarItem? right)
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

	public static bool operator !=(TDQuickbarItem? left, TDQuickbarItem? right)
	{
		return !(left == right);
	}
}

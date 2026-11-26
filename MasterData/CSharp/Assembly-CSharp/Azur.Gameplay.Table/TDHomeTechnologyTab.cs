using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTechnologyTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeTechnologyTabTable, TDHomeTechnologyTab, int>.GetInstance().GetInt(rowOffset, 0);

	public int tabCategory => TDBaseTable<TDHomeTechnologyTabTable, TDHomeTechnologyTab, int>.GetInstance().GetInt(rowOffset, 1);

	public int tabSubclass => TDBaseTable<TDHomeTechnologyTabTable, TDHomeTechnologyTab, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString tabName => Singleton<TableMgr>.Instance.GetLangStr("home_technology_tab", TDBaseTable<TDHomeTechnologyTabTable, TDHomeTechnologyTab, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDHomeTechnologyTab left, TDHomeTechnologyTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTechnologyTab left, TDHomeTechnologyTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTechnologyTab? left, TDHomeTechnologyTab? right)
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

	public static bool operator !=(TDHomeTechnologyTab? left, TDHomeTechnologyTab? right)
	{
		return !(left == right);
	}
}

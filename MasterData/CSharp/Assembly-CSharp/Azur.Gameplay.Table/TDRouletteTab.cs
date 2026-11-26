using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRouletteTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDRouletteTabTable, TDRouletteTab, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("roulette_tab", TDBaseTable<TDRouletteTabTable, TDRouletteTab, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDRouletteTabTable, TDRouletteTab, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRouletteTabTable, TDRouletteTab, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDRouletteTab left, TDRouletteTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRouletteTab left, TDRouletteTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRouletteTab? left, TDRouletteTab? right)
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

	public static bool operator !=(TDRouletteTab? left, TDRouletteTab? right)
	{
		return !(left == right);
	}
}

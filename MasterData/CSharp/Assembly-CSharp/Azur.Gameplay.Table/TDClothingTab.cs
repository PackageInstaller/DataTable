using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDClothingTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetInt(rowOffset, 0);

	public int typeId => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("clothing_tab", TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetVString(rowOffset, 2));

	public string icon => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString iconVStr => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetVString(rowOffset, 3);

	public string iconSelected => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString iconSelectedVStr => TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDClothingTab left, TDClothingTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingTab left, TDClothingTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingTab? left, TDClothingTab? right)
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

	public static bool operator !=(TDClothingTab? left, TDClothingTab? right)
	{
		return !(left == right);
	}
}

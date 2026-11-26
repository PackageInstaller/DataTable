using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRarity
{
	public int rowOffset;

	public int id => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rarity", TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] frameIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 2));

	public string colorAst => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString colorAstVStr => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 3);

	public string colorCircle => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString colorCircleVStr => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 4);

	public string equipmentColorAst => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString equipmentColorAstVStr => TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 5);

	public LangString equipFilter => Singleton<TableMgr>.Instance.GetLangStr("rarity", TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString itemFilter => Singleton<TableMgr>.Instance.GetLangStr("rarity", TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString rarityName => Singleton<TableMgr>.Instance.GetLangStr("rarity", TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDRarity left, TDRarity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRarity left, TDRarity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRarity? left, TDRarity? right)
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

	public static bool operator !=(TDRarity? left, TDRarity? right)
	{
		return !(left == right);
	}
}

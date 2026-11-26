using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishBait
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishBaitTable, TDFishBait, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString fishRodName => Singleton<TableMgr>.Instance.GetLangStr("fish_bait", TDBaseTable<TDFishBaitTable, TDFishBait, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDFishBaitTable, TDFishBait, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] iconMain => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFishBaitTable, TDFishBait, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDFishBait left, TDFishBait right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishBait left, TDFishBait right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishBait? left, TDFishBait? right)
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

	public static bool operator !=(TDFishBait? left, TDFishBait? right)
	{
		return !(left == right);
	}
}

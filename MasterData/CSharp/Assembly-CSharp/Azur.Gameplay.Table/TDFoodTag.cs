using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFoodTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDFoodTagTable, TDFoodTag, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("food_tag", TDBaseTable<TDFoodTagTable, TDFoodTag, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFoodTag left, TDFoodTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFoodTag left, TDFoodTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFoodTag? left, TDFoodTag? right)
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

	public static bool operator !=(TDFoodTag? left, TDFoodTag? right)
	{
		return !(left == right);
	}
}

using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFoodMaterialGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public Dictionary<int, int> includeItems => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFoodMaterialGroup left, TDFoodMaterialGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFoodMaterialGroup left, TDFoodMaterialGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFoodMaterialGroup? left, TDFoodMaterialGroup? right)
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

	public static bool operator !=(TDFoodMaterialGroup? left, TDFoodMaterialGroup? right)
	{
		return !(left == right);
	}
}

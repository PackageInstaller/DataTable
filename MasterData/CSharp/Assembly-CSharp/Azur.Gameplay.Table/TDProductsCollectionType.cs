using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDProductsCollectionType
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("products_collection_type", TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetInstance().GetVString(rowOffset, 1));

	public bool isShowInOutput => TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetInstance().GetBool(rowOffset, 2);

	public LangString nameInOutput => Singleton<TableMgr>.Instance.GetLangStr("products_collection_type", TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDProductsCollectionType left, TDProductsCollectionType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProductsCollectionType left, TDProductsCollectionType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProductsCollectionType? left, TDProductsCollectionType? right)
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

	public static bool operator !=(TDProductsCollectionType? left, TDProductsCollectionType? right)
	{
		return !(left == right);
	}
}

using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMapNode
{
	public int rowOffset;

	public int id => TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("map_node", TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] iconBig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDMapNode left, TDMapNode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMapNode left, TDMapNode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMapNode? left, TDMapNode? right)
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

	public static bool operator !=(TDMapNode? left, TDMapNode? right)
	{
		return !(left == right);
	}
}

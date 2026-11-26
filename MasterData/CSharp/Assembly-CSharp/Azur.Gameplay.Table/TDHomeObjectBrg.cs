using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeObjectBrg
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetInt(rowOffset, 0);

	public string objName => TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString objNameVStr => TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 1);

	public List<int> resBrgMeshAssetHashList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<string>> resBrgMeshPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> resBrgMatAssetHashList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<string>> resBrgMatPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> GetBrgMatDataHashList()
	{
		return resBrgMatAssetHashList;
	}

	public List<int> GetBrgMeshDataHashList()
	{
		return resBrgMeshAssetHashList;
	}

	public List<List<string>> GetBrgMatDataPathList()
	{
		return resBrgMatPathList;
	}

	public List<List<string>> GetBrgMeshDataPathList()
	{
		return resBrgMeshPathList;
	}

	public static bool operator ==(TDHomeObjectBrg left, TDHomeObjectBrg right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeObjectBrg left, TDHomeObjectBrg right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeObjectBrg? left, TDHomeObjectBrg? right)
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

	public static bool operator !=(TDHomeObjectBrg? left, TDHomeObjectBrg? right)
	{
		return !(left == right);
	}
}
